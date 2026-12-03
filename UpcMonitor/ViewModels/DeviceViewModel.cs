using System;                            // Random、TimeSpan、Array、Action 等
using System.Collections.ObjectModel;   // ObservableCollection<T>：可通知 UI 的集合
using System.ComponentModel;            // INotifyPropertyChanged、PropertyChangedEventArgs
using System.Runtime.CompilerServices;  // [CallerMemberName] 特性
using Avalonia.Threading;               // DispatcherTimer：UI 线程定时器
using LiveChartsCore;                   // ISeries：图表系列接口
using LiveChartsCore.SkiaSharpView;     // LineSeries<>、PieSeries<>：折线图/饼图系列
using LiveChartsCore.SkiaSharpView.Painting; // SolidColorPaint：线条/填充画刷
using SkiaSharp;                        // SKColors：颜色常量
using UpcMonitor.Models;                // Device 模型

namespace UpcMonitor.ViewModels;

// ── ViewModel：界面背后的"数据 + 逻辑" ───────────────────────
// 实现 INotifyPropertyChanged 接口 = 向 UI 宣告："我有属性会变，变了会通知你"。
// 这是 MVVM 数据绑定的心脏：没有它，UI 只会显示初始值，永远不刷新。
public class DeviceViewModel : INotifyPropertyChanged
{
  // 接口要求的事件。声明成 PropertyChangedEventHandler?（可空），
  // 因为"没人订阅"时它就是 null。UI 绑定某属性后，框架会自动订阅这个事件。
  public event PropertyChangedEventHandler? PropertyChanged;

  // ── 私有字段 ──────────────────────────────────────────────
  // readonly Random _rnd = new();
  //   private      —— 只有本类能访问（封装：外部不许乱动）
  //   readonly     —— 初始化后不可再指向别的对象
  //   new()        —— 目标类型 new 的"目标类型推断"语法糖，等价于 new Random()（C# 9+）
  //   命名规范：私有字段用 _camelCase 前导下划线
  private readonly Random _rnd = new();

  // 当前设备（命令演示用）：
  // new Device { Id = 1, ... } —— "对象初始化器"，创建对象的同时给属性逐个赋值。
  // 注意：这是给顶部命令按钮（加热/降温/启停）操作的"演示设备"，
  // 和下面 Devices 列表里的设备是分开的两份数据。
  private readonly Device _device = new Device
  {
    Id = 1,
    Name = "A-01 注塑机",
    Temperature = 25.0,
    Pressure = 8.5,
    Status = "已停止"
  };

  // ── 带通知的属性：Temperature ─────────────────────────────
  // 展示了完整版属性的写法：get / set 都有自己的方法体。
  public double Temperature
  {
    get => _device.Temperature;   // 读取：转发给内部 Device 对象（ViewModel 包着 Model）
    set                            // 写入：`value` 是关键字，代表"外界赋进来的值"
    {
      _device.Temperature = value;
      OnPropertyChanged();                      // 通知 UI：Temperature 变了（[CallerMemberName] 自动填 "Temperature"）
      OnPropertyChanged(nameof(TemperatureText)); // 连带通知：温度变了，派生文本也要刷新
      // 命令按钮的可用条件依赖温度（<100 才能加热 / >0 才能降温），
      // 温度变了就必须让按钮重新查询 CanExecute，否则按钮禁用状态不更新。
      HeatUpCommand.RaiseCanExecuteChanged();
      CoolDownCommand.RaiseCanExecuteChanged();
    }
  }

  // ── 只读计算属性（表达式体属性）──────────────────────────
  // "=>" 开头、没有 set —— 每次访问都实时计算，数据源一变它就变。
  // $"{...:F1}" 是"字符串插值"：F1 = 保留 1 位小数的格式说明符。
  public string TemperatureText => $"{_device.Temperature:F1} ℃";

  // ── 带通知的属性：Status（同 Temperature 的简化写法）────────
  public string Status
  {
    get => _device.Status;
    set { _device.Status = value; OnPropertyChanged(); }  // 单语句也可以写进大括号，保持整齐
  }

  // ── ObservableCollection：会"自我报告变化"的集合 ──────────
  // 普通 List<T> 增删元素 UI 不会更新；ObservableCollection<T> 每次 Add/Remove
  // 都会触发 CollectionChanged 事件，绑定它的 ListBox/图表会自动刷新。
  // { get; } —— 只读属性：外部只能往集合里加东西，不能整个换掉集合。
  // = new() { ... } —— 声明时就 new 并用集合初始化器填入 4 台设备（每个也是对象初始化器）。
  public ObservableCollection<Device> Devices { get; } = new()
    {
        new Device { Id = 1, Name = "A-01 注塑机", Temperature = 182.5, Pressure = 12.3, Status = "运行中" },
        new Device { Id = 2, Name = "A-02 机械臂", Temperature = 35.0,  Pressure = 8.5,  Status = "已停止" },
        new Device { Id = 3, Name = "B-01 检测台", Temperature = 215.8, Pressure = 13.1, Status = "报警" },
        new Device { Id = 4, Name = "B-02 包装机", Temperature = 68.2,  Pressure = 9.0,  Status = "运行中" },
    };

  // ── 图表数据 ──────────────────────────────────────────────
  // 历史数据用 ObservableCollection<double>：定时器一 Add/Remove，曲线就实时动。
  public ObservableCollection<double> TemperatureHistory { get; } = new();
  public ObservableCollection<double> DetectorHistory { get; } = new();

  // ISeries[]：LiveCharts 的"系列数组"，一条曲线/一块饼 = 一个 series。
  // 坑①：必须 get;set; 且有默认值。
  //   → 为什么是 { get; set; } 而不是 { get; }？
  //     因为后面要整体重新赋值（Series = new ISeries[]{...}），只读属性不允许。
  //   → 为什么要 = Array.Empty<ISeries>() 默认值？
  //     因为绑定会在构造函数跑完前发生，若属性是 null，图表控件初始化时可能出错。
  //   → Array.Empty<T>()：返回一个长度 0 的数组（单例缓存，不分配多余内存），比 new ISeries[0] 推荐。
  public ISeries[] Series { get; set; } = Array.Empty<ISeries>();       // 坑①：必须 get;set; 且有默认值
  public ISeries[] MultiSeries { get; set; } = Array.Empty<ISeries>();  // 多条曲线共用一张图
  public ISeries[] PieSeries { get; set; } = Array.Empty<ISeries>();    // 饼图系列

  // ── 命令属性（供 XAML 的 Command="..." 绑定）──────────────
  // 只有 get（构造函数里赋值一次即可）。类型是 RelayCommand，实现见同目录 RelayCommand.cs。
  public RelayCommand HeatUpCommand { get; }
  public RelayCommand CoolDownCommand { get; }
  public RelayCommand StartCommand { get; }
  public RelayCommand StopCommand { get; }
  public RelayCommand ResetCommand { get; }

  // ── 构造函数：创建 ViewModel 时执行一次 ───────────────────
  public DeviceViewModel()
  {
    // ── Lambda 表达式：() => 语句 ──────────────────────────
    // () => Temperature += 5    没有参数的方法体，"点击时温度 +5"
    // () => Temperature < 100   返回 bool 的条件，"温度小于 100 才允许点击"
    // 这两个 lambda 在 new RelayCommand(...) 时被"装箱"成 Action / Func<bool> 委托传入。
    // 传了第二个参数 → 按钮有禁用条件；只传第一个参数 → 永远可点。
    HeatUpCommand = new RelayCommand(() => Temperature += 5, () => Temperature < 100);
    CoolDownCommand = new RelayCommand(() => Temperature -= 5, () => Temperature > 0);
    StartCommand = new RelayCommand(() => Status = "运行中");
    StopCommand = new RelayCommand(() => Status = "已停止");
    ResetCommand = new RelayCommand(() => Status = "系统就绪");

    StartChartSimulation();   // 初始化图表数据并启动模拟定时器
  }

  // ── 图表模拟：造初始数据 + 每秒刷新 ───────────────────────
  private void StartChartSimulation()
  {
    // ── for 循环 ───────────────────────────────────────────
    // for (初始化; 继续条件; 每轮后执行) { 循环体 }
    // _rnd.Next(-10, 11)：返回 [-10, 11) 即 -10~10 的随机整数（注意上界是开区间，不含 11）
    for (int i = 0; i < 20; i++)
    {
      TemperatureHistory.Add(60 + _rnd.Next(-10, 11));        // int 自动参与 double 运算（隐式转换）
      DetectorHistory.Add(95.0 + _rnd.Next(-8, 9));   // 坑②：95.0 不能写 95
      // 坑②解释：ObservableCollection<double>.Add 要求 double。
      // 写 95.0 保证表达式整体是 double 类型；若写成 95（int），在某些推断场景会类型不匹配。
    }

    // ── 数组 + 对象初始化器构建图表系列 ─────────────────────
    // new ISeries[] { new LineSeries<double>{ ... }, ... }：创建数组并直接填充元素。
    // LineSeries<double> 里的 { Name = ..., Values = ... } 都是对象初始化器给属性赋值：
    //   Name          —— 图例文字
    //   Values        —— 数据源（直接绑定 ObservableCollection，集合一变曲线就动）
    //   Fill = null   —— 不填充曲线下方区域
    //   Stroke        —— 线条样式：SolidColorPaint(颜色, 粗细)
    //   GeometrySize  —— 数据点小圆点的大小
    Series = new ISeries[]
    {
            new LineSeries<double>
            {
                Name = "温度", Values = TemperatureHistory, Fill = null,
                Stroke = new SolidColorPaint(SKColors.CornflowerBlue, 3), GeometrySize = 6
            }
    };

    // 两条曲线放同一个数组 → 同一张图两条线，右侧自动出图例
    MultiSeries = new ISeries[]
    {
            new LineSeries<double>
            {
                Name = "A-01 注塑机", Values = TemperatureHistory, Fill = null,
                Stroke = new SolidColorPaint(SKColors.CornflowerBlue, 3), GeometrySize = 4
            },
            new LineSeries<double>
            {
                Name = "B-01 检测台", Values = DetectorHistory, Fill = null,
                Stroke = new SolidColorPaint(SKColors.OrangeRed, 3), GeometrySize = 4
            }
    };

    // 饼图：每块饼一个 PieSeries<double>，Values 的元素个数决定扇形个数（这里 1 个）
    PieSeries = new ISeries[]
    {
            new PieSeries<double> { Name = "运行中", Values = new double[] { 2 }, Fill = new SolidColorPaint(SKColors.MediumSeaGreen) },
            new PieSeries<double> { Name = "报警",   Values = new double[] { 1 }, Fill = new SolidColorPaint(SKColors.IndianRed) },
            new PieSeries<double> { Name = "已停止", Values = new double[] { 1 }, Fill = new SolidColorPaint(SKColors.SlateGray) }
    };

    // ── DispatcherTimer：UI 线程上的定时器 ──────────────────
    // var timer = ... —— var 是"隐式类型"：编译器根据右边 new 的类型推断出 timer 是 DispatcherTimer。
    // new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) } —— 对象初始化器设置间隔为 1 秒。
    // 为什么用 DispatcherTimer 而不是 System.Timers.Timer？
    //   因为它在 UI 线程触发事件，可以直接改绑定集合，不会跨线程报错。
    var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

    // ── 事件订阅 += 与 Lambda ───────────────────────────────
    // timer.Tick += (sender, e) => { ... }：每秒触发一次的事件处理函数。
    // (_, _) => {...}：两个下划线参数名 = "我故意不用这两个参数"（丢弃参数，C# 9+ 语法更简洁）。
    timer.Tick += (_, _) =>
    {
      // Add 追加新数据；若超过 30 个，RemoveAt(0) 删掉最老的 → 曲线像"滚动窗口"一样向左推移
      TemperatureHistory.Add(60 + _rnd.Next(-10, 11));
      if (TemperatureHistory.Count > 30) TemperatureHistory.RemoveAt(0);   // 单语句 if 不加大括号也合法

      DetectorHistory.Add(95.0 + _rnd.Next(-8, 9));
      if (DetectorHistory.Count > 30) DetectorHistory.RemoveAt(0);
    };
    timer.Start();   // 启动定时器（Stop() 可停止）
  }

  // ── 属性变更通知的统一出口 ────────────────────────────────
  // protected —— 本类和子类可访问（将来可被继承扩展）。
  //
  // [CallerMemberName] string? name = null：
  //   这个特性让编译器"自动把调用方的成员名填进来"。
  //   例如在 Temperature 的 setter 里写 OnPropertyChanged();
  //   编译后等价于 OnPropertyChanged("Temperature") —— 免去手写字符串、防止拼错。
  //
  // 表达式体方法 => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
  //   ?.Invoke —— 若没人订阅 PropertyChanged 事件（=null）就跳过，避免空引用异常。
  //   this     —— 事件发送者就是本 ViewModel。
  //   new PropertyChangedEventArgs(name) —— 告诉 UI "是哪个属性变了"。
  protected void OnPropertyChanged([CallerMemberName] string? name = null)
      => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
