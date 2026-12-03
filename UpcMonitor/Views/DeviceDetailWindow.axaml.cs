using Avalonia.Controls;     // Window
using Avalonia.Interactivity; // RoutedEventArgs：按钮 Click 事件的参数类型
using UpcMonitor.Models;    // Device

namespace UpcMonitor.Views;

// ── 设备详情弹窗 ─────────────────────────────────────────────
public partial class DeviceDetailWindow : Window
{
  // ── 构造函数重载（Overload）────────────────────────────────
  // 同一个类里允许有多个"参数列表不同"的同名构造函数，new 的时候按实参匹配。
  // C# 要求：一旦写了任何构造函数，编译器就不再提供默认无参构造，必须自己补上。

  // 无参构造：消除 AVLN3001 警告
  //   → XAML 设计器/编译器需要一个无参构造来预览和实例化窗口。
  //   → 若只有带参构造，XAML 工具链找不到可用构造函数会报 AVLN3001。
  public DeviceDetailWindow()
  {
    InitializeComponent();
  }

  // 带参构造：把要展示的设备传进来
  //   → Device device 是"参数"：调用方 new DeviceDetailWindow(某设备) 时的实参存进这里。
  public DeviceDetailWindow(Device device)
  {
    InitializeComponent();   // 每个构造函数都要调用（初始化界面的责任不变）
    DataContext = device;    // 把 Device 设为数据上下文 →
                             // XAML 里的 {ReflectionBinding Name} 等直接读这个 Device 的属性
  }

  // ── 按钮点击事件处理（XAML：Click="Close_Click"）────────────
  // 表达式体方法：方法体只有一句 → 用 => 缩成一行。
  // Close() 是 Window 基类自带方法，关闭本窗口。
  private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
