using Avalonia;          // AvaloniaProperty、StyledProperty
using Avalonia.Controls; // UserControl

namespace UpcMonitor.Views;

// ── 自定义控件：设备卡片 ─────────────────────────────────────
// UserControl = "复合控件"：把几个基础控件（图标+名称+温度+状态标签）打包成一个可复用单元。
// 界面在 DeviceCard.axaml，逻辑在本文件。
public partial class DeviceCard : UserControl
{
  // ── 依赖属性（StyledProperty）：自定义控件的"绑定入口"──────
  // 这是 Avalonia/WPF 自定义控件最"模板化"的一段，需要记住三件套结构：
  //
  // ① public static readonly StyledProperty<T> XxxProperty = 注册表登记
  //      static    —— 属性元数据全控件共享一份（不是每个实例一份）
  //      readonly  —— 只能在类初始化时赋值
  //      命名规范：属性名 + Property 后缀（Device → DeviceProperty）
  //
  // ② AvaloniaProperty.Register<控件类型, 属性值类型>(属性名)
  //      把这个属性登记进 Avalonia 的全局属性系统——登记后才能参与 XAML 绑定、
  //      动画、样式等（普通 C# 属性做不到这些）。
  //      nameof(Device) —— 取标识符的名字字符串 "Device"（重命名重构时自动跟着改，比写 "Device" 安全）
  //
  // ③ 下面的 CLR 包装属性 Device —— 给 C# 代码用的友好访问器，内部转调 GetValue/SetValue。
  public static readonly StyledProperty<Models.Device?> DeviceProperty =
      AvaloniaProperty.Register<DeviceCard, Models.Device?>(nameof(Device));

  // 包装属性：get/set 都转发给属性系统（GetValue/SetValue 按"属性键"存取值）
  public Models.Device? Device   // Models.Device? —— 可为 null（还没赋设备时）
  {
    get => GetValue(DeviceProperty);
    set => SetValue(DeviceProperty, value);
  }

  public DeviceCard()
  {
    InitializeComponent();   // 加载 DeviceCard.axaml 里声明的控件树
  }
}

// 用法回顾（见 MonitorWindow.axaml）：
//   <views:DeviceCard Device="{ReflectionBinding}"/>
// ListBox 的 ItemTemplate 里，把当前列表项（一个 Device）绑定到 DeviceCard.Device 属性，
// 卡片内部再通过 DataContext="{Binding #root.Device}" 展开显示各项字段。
