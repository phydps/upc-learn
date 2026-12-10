# UpcMonitor 组件说明

> 设备监控中心 —— Avalonia UI 桌面应用（MVVM 架构）。
> 本文集中说明各文件的职责与关键机制，源码中不再保留注释。

## 1. 技术栈

| 项 | 内容 |
|---|---|
| 语言 / 运行时 | C# / .NET 10（`net10.0`，`WinExe`） |
| UI 框架 | Avalonia 12.2（跨平台，语法类似 WPF） |
| 图表库 | LiveChartsCore.SkiaSharpView.Avalonia 2.2 |
| 主题 | Fluent2 |
| 可空引用类型 | 已开启 |

```bash
dotnet run --project UpcMonitor
dotnet build UpcMonitor/UpcMonitor.csproj
```

## 2. 文件结构与职责

```
UpcMonitor/
├── Program.cs                     # 程序入口
├── App.axaml / App.axaml.cs       # 应用初始化，指定主窗口
├── Models/Device.cs               # Model：设备数据
├── ViewModels/DeviceViewModel.cs  # VM：设备列表、图表数据、命令、属性通知
├── ViewModels/RelayCommand.cs     # VM：方法 → ICommand 适配器
├── Converters/StatusToBrushConverter.cs  # 值转换器：状态 → 颜色
└── Views/
    ├── MonitorWindow.axaml(.cs)        # 主窗口
    ├── DeviceCard.axaml(.cs)           # 设备卡片自定义控件
    └── DeviceDetailWindow.axaml(.cs)   # 设备详情弹窗
```

### 2.1 Program.cs — 程序入口
- `[STAThread] Main`：桌面 UI 要求主线程为单线程单元（STA）。
- `BuildAvaloniaApp()` 用 `AppBuilder` 流式配置：`Configure<App>()` 指定应用类、`UsePlatformDetect()` 自动选平台后端、`With(AvaloniaNativePlatformOptions { OverlayPopups = true })` 规避 macOS 弹窗崩溃、`WithInterFont()`、`LogToTrace()`。
- `#if DEBUG` 内预留开发者工具开关。

### 2.2 App.axaml / App.axaml.cs — 应用生命周期
- `App.axaml` 只加载 `Fluent2Theme` 样式。
- `App.axaml.cs`：`Initialize()` 加载 XAML；`OnFrameworkInitializationCompleted()` 用模式匹配 `is IClassicDesktopStyleApplicationLifetime` 判断桌面模式，并把 `MainWindow` 设为 `Views.MonitorWindow`（模板残留的 `MainWindow` 已弃用）。

### 2.3 Models/Device.cs — Model 层
- 纯数据类（贫血模型）：`Id`、`Name`、`Temperature`、`Pressure`、`Status`。
- `string` 属性带默认值 `""` 以满足可空检查。

### 2.4 ViewModels/RelayCommand.cs — 命令适配器
- 实现 `ICommand`，让按钮的 `Command` 能绑定普通方法。
- 构造参数：`Action execute`（要执行的动作）、可选 `Func<bool> canExecute`（可用条件）。
- `CanExecute` 用 `_canExecute?.Invoke() ?? true`：无条件时默认可执行。
- `RaiseCanExecuteChanged()` 触发 `CanExecuteChanged`，让按钮重新刷新禁用状态。

### 2.5 ViewModels/DeviceViewModel.cs — 核心 ViewModel
- 实现 `INotifyPropertyChanged`，`OnPropertyChanged([CallerMemberName])` 自动填属性名。
- 属性：
  - `Temperature` / `Status`：包装内部 `_device`，setter 触发通知；`Temperature` 变化还联动 `TemperatureText` 与两个命令的 `RaiseCanExecuteChanged()`。
  - `TemperatureText`：只读计算属性，`F1` 保留 1 位小数。
  - `Devices`：`ObservableCollection<Device>`，4 台模拟设备，增删自动刷新界面。
  - `TemperatureHistory` / `DetectorHistory`：`ObservableCollection<double>` 历史数据。
  - `Series` / `MultiSeries` / `PieSeries`：LiveCharts 系列数组，可写且有默认值（避免绑定早于初始化时 null）。
- 命令：`HeatUpCommand`、`CoolDownCommand`（带温度区间条件）、`StartCommand`、`StopCommand`、`ResetCommand`。
- `StartChartSimulation()`：预填 20 个点；`DispatcherTimer` 每秒向历史集合追加并裁剪到 30 点，形成滚动曲线（UI 线程定时器，避免跨线程问题）。

### 2.6 Converters/StatusToBrushConverter.cs — 值转换器
- 实现 `IValueConverter`，用 switch 表达式把 `Status` 字符串映射为 `SolidColorBrush`：运行中绿、报警红、已停止灰蓝、其他浅灰。
- `ConvertBack` 本项目未用，直接抛 `NotImplementedException`。

### 2.7 Views/MonitorWindow.axaml(.cs) — 主窗口
- 布局：`Grid` 三行 —— 顶部工具栏、中间内容（左产线树 + 右曲线图/设备列表）、底部状态栏。
- `CartesianChart` 的 `Series` 绑定 `MultiSeries`。
- `ListBox` 的 `ItemsSource` 绑定 `Devices`，用 `ItemTemplate` 把每项 `Device` 塞进 `DeviceCard`；`DoubleTapped` 事件打开详情窗。
- `.axaml.cs`：构造函数中 `DataContext = new DeviceViewModel()` 完成数据接线；`DevicesList_DoubleTapped` 用 `sender is ListBox listBox && listBox.SelectedItem is Device device` 模式匹配，`Show(this)` 非模态弹出详情。

### 2.8 Views/DeviceCard.axaml(.cs) — 设备卡片
- `UserControl` 复合控件：图标 + 名称 + 温度 + 状态色块。
- 依赖属性三件套：`static readonly StyledProperty<Device?>` + `AvaloniaProperty.Register<DeviceCard, Device?>(nameof(Device))` + CLR 包装属性（`GetValue`/`SetValue`）。
- `DataContext="{ReflectionBinding #root.Device}"`：把卡片内部数据上下文指向传入的 `Device`，子控件直接绑定其属性。
- 状态色块用 `Converter={StaticResource StatusToBrush}`。

### 2.9 Views/DeviceDetailWindow.axaml(.cs) — 详情弹窗
- 构造函数重载：无参（供 XAML 设计器/编译，避免 AVLN3001）、带参（接收 `Device` 并设为 `DataContext`）。
- 用 `StringFormat` 格式化编号/温度/压力/状态；关闭按钮走 `Click` 事件（`Close_Click` → `Close()`）。

### 2.10 XAML 绑定语法速查

| 写法 | 含义 |
|---|---|
| `{ReflectionBinding 属性名}` | 去 `DataContext`（ViewModel）取同名属性 |
| `{ReflectionBinding}` | 绑定"当前数据项"本身（DataTemplate 内） |
| `{ReflectionBinding A, Converter={StaticResource B}}` | 取值后交给转换器 |
| `{ReflectionBinding Id, StringFormat=...}` | 格式化输出 |
| `Command="{ReflectionBinding XxxCommand}"` | 绑定命令 |
| `Click="Xxx_Click"` / `DoubleTapped="..."` | 绑定到后台代码事件处理 |
| `{ReflectionBinding #root.Device}` | `#控件名` 引用控件自身属性 |

## 3. 数据流

```
Device(Model) ←读写─ DeviceViewModel : INotifyPropertyChanged
                          ↑ DataContext（桥梁）
        XAML {ReflectionBinding ...} ←→ 控件显示

用户点击按钮 → RelayCommand.Execute() → 修改 ViewModel 属性
            → PropertyChanged 事件 → UI 自动刷新
```

## 4. 启动流程

```
Program.Main()
  → BuildAvaloniaApp()
  → StartWithClassicDesktopLifetime(args)
  → App.Initialize()                     加载 App.axaml 主题
  → App.OnFrameworkInitializationCompleted()
       → desktop.MainWindow = new MonitorWindow()
            → InitializeComponent()          创建控件树
            → DataContext = new DeviceViewModel()  接上数据源
```

## 5. 常见问题

1. **按钮灰了点不了**：`RelayCommand` 的 `CanExecute` 返回 false（如温度 ≥ 100 禁止加热），改温度后 `RaiseCanExecuteChanged()` 会刷新。
2. **改了属性 UI 不刷新**：忘记调 `OnPropertyChanged()`，或集合用了 `List<T>` 而非 `ObservableCollection<T>`。
3. **图表不显示**：`Series` 需 `{ get; set; }` 且有默认值，数据元素应为 `double`（如 `95.0` 而非 `95`）。
4. **`{ReflectionBinding}` vs `{Binding}`**：前者是 Avalonia 反射绑定，作用相同、写法更灵活。
