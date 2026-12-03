using Avalonia.Controls;   // Window、ListBox 等控件
using Avalonia.Input;     // TappedEventArgs：双击事件参数
using UpcMonitor.Models;  // Device

namespace UpcMonitor.Views;

// ── 主窗口（真正的程序入口界面）────────────────────────────
// partial（分部类）：XAML 部分在 MonitorWindow.axaml，逻辑部分在这里，编译时合并。
public partial class MonitorWindow : Window
{
  // ── 构造函数 ──────────────────────────────────────────────
  public MonitorWindow()
  {
    InitializeComponent();   // 必须调用：把 MonitorWindow.axaml 里声明的控件真正创建出来
                              // （此方法由 XAML 编译器自动生成，源码里看不到）

    // ── DataContext：MVVM 的"接线"动作 ─────────────────────
    // 整个窗口的"数据上下文"设为 DeviceViewModel 实例。
    // 之后 XAML 里所有 {ReflectionBinding Temperature} 这类绑定，
    // 都是去 DeviceViewModel 里找同名属性取值。
    // 一句话：DataContext 是 View 和 ViewModel 之间的桥梁。
    DataContext = new ViewModels.DeviceViewModel();
  }

  // ── 事件处理方法（XAML 里 DoubleTapped="..." 引用它）────────
  // 命名惯例：控件名_事件名。签名是事件的"标准形状"：
  //   sender —— 触发事件的控件本身（object?：任何控件都可能触发，故基类型）
  //   e      —— 事件附加信息（这里没用到）
  private void DevicesList_DoubleTapped(object? sender, TappedEventArgs e)
  {
    // ── 模式匹配 + && 组合判断 ──────────────────────────────
    // "sender is ListBox listBox"：若是 ListBox，就转型并起名 listBox（作用域限于 if 内）
    // "&& listBox.SelectedItem is Device device"：并且选中项是 Device，起名 device
    // 两个条件必须同时成立才进入 if —— && 是"短路与"：第一个失败就不会评估第二个。
    if (sender is ListBox listBox && listBox.SelectedItem is Device device)
    {
      var detail = new DeviceDetailWindow(device);  // var：编译器推断为 DeviceDetailWindow
      detail.Show(this);   // Show(owner)：以非模态方式打开子窗口；this = 当前窗口是它的"所有者"
                           // （ShowDialog(this) 则是模态：不关子窗不能操作主窗）
    }
  }
}
