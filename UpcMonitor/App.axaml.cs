using Avalonia;                          // Application、AppBuilder 等基础类型
using Avalonia.Controls.ApplicationLifetimes;  // IClassicDesktopStyleApplicationLifetime 等"应用生命周期"类型
using Avalonia.Markup.Xaml;             // AvaloniaXamlLoader：用来加载 .axaml（XAML）文件

namespace UpcMonitor;

// ── partial（分部类）────────────────────────────────────────
// App 类被拆成两个文件存放，编译时合并成一个类：
//   1) App.axaml      —— XAML 声明部分（界面/样式），由编译器生成另一半
//   2) App.axaml.cs   —— C# 逻辑部分（本文件）
// 这是 Avalonia/WPF 的固定套路：x:Class="UpcMonitor.App" 把 XAML 和这个类绑定在一起。
public partial class App : Application   // 继承 Avalonia 的 Application 基类（类似 WPF 的 Application）
{
  // ── override（方法重写）───────────────────────────────────
  // override 表示重写父类的虚方法。Initialize / OnFrameworkInitializationCompleted
  // 都是 Application 基类定义好的"生命周期钩子"，框架会在特定时机自动调用它们。
  public override void Initialize()
  {
    // 把 App.axaml 里声明的资源/样式加载进来。
    // （Initialize 阶段只加载 XAML，此时 UI 还没启动，不要在这里创建窗口）
    AvaloniaXamlLoader.Load(this);   // this 指当前 App 对象
  }

  // 框架初始化完成时回调——"该创建主窗口了"的信号就在这里
  public override void OnFrameworkInitializationCompleted()
  {
    // ── 模式匹配 is ──────────────────────────────────────────
    // ApplicationLifetime 是 object 类型，可能有多种运行模式：
    //   桌面程序 / 浏览器(WebAssembly) / 手机 等。
    // "is 类型名 变量名" 一步完成两件事：
    //   ① 判断 ApplicationLifetime 是否是 IClassicDesktopStyleApplicationLifetime（桌面模式）
    //   ② 如果是，就"转型并赋值"给新变量 desktop（作用域限于 if 块内）
    // 若类型不匹配，if 直接不进入，desktop 也不会被赋值。比先 typeof 再强制转换 (Type) 安全得多。
    if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
    {
      // desktop.MainWindow = new MainWindow();   // 模板自带的旧窗口，已弃用
      // 设置为自定义主入口：
      // new UpcMonitor.Views.MonitorWindow() —— 跨命名空间用完整路径创建主窗口对象。
      // 程序启动后显示的就是这个窗口（MonitorWindow 构造函数里会创建 ViewModel 并绑定）。
      desktop.MainWindow = new UpcMonitor.Views.MonitorWindow();
    }

    base.OnFrameworkInitializationCompleted();   // 调用父类的同名方法（保持基类默认行为，勿删）
  }
}
