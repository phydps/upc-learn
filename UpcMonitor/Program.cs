using Avalonia;   // 引入 Avalonia 命名空间：AppBuilder、AvaloniaNativePlatformOptions 等类型来自这里
using System;     // 引入 System 命名空间：[STAThread] 特性来自这里

// ── 文件命名空间 ─────────────────────────────────────────────
// 传统写法是 namespace UpcMonitor { ... } 包住整个文件；
// C# 10 起支持"文件范围命名空间"（file-scoped namespace）：
// 一行声明 + 分号，后面所有类型都自动属于该命名空间，省掉一层缩进。
namespace UpcMonitor;

class Program   // 内部类（无 public，同程序集内可见）。这是整个程序的入口类
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.

    // ── 特性（Attribute）──────────────────────────────────────
    // [STAThread] = Single-Threaded Apartment（单线程单元）。
    // Windows 桌面 UI 要求主线程是 STA（COM 线程模型），WPF/WinForms/Avalonia 都需要它。
    // 语法上：特性写在 [方括号] 里，放在被修饰成员的正上方。
    [STAThread]

    // ── 程序入口点 ───────────────────────────────────────────
    // 每个 C# 程序必须有且只有一个 Main（入口点），CLR 从这里开始执行。
    // 本例没有写 { return ...; } 方法体，而是用"表达式体方法"：
    //     public static void Main(string[] args) => 表达式;
    // 等价于：public static void Main(string[] args) { BuildAvaloniaApp().StartWithClassicDesktopLifetime(args); }
    // 当方法体只有一条语句时可用 =>，更简洁。
    //
    // BuildAvaloniaApp() 返回 AppBuilder 对象，紧接着调用 .StartWithClassicDesktopLifetime(args)
    // —— 这是"链式调用 / 流式 API"：每个方法返回对象自身（或自身变体），可以一路点下去。
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    // Avalonia configuration, don't remove; also used by visual designer.

    // ── 构建 Avalonia 应用配置 ────────────────────────────────
    // 返回类型 AppBuilder：Avalonia 的"启动配置器"，用建造者（Builder）模式一步步完成初始化。
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()          // Configure<App>()：指定 Application 类为 App（App.axaml.cs 里定义的那个）
            .UsePlatformDetect()                // 自动检测操作系统（Windows/macOS/Linux）选择对应渲染后端
            .With(new AvaloniaNativePlatformOptions { OverlayPopups = true })  // 防止macOS ComboBox 弹窗崩溃
            //  ↑ new XxxOptions { 属性 = 值 } 是"对象初始化器"语法：
            //    创建对象的同时直接给属性赋值，比逐行写 options.OverlayPopups = true 更紧凑。
            //  ↑ .With(...)：往配置里塞一个平台选项对象（也是链式调用的一环）

            // ── 条件编译 ──────────────────────────────────────
            // #if DEBUG ... #endif 之间的代码"只在 Debug 编译配置下参与编译"，
            // Release 版本编译时这段代码直接被丢弃（注意：不是运行时判断，是编译时）。
            // 调试工具只在开发时用，发布版不需要，所以用条件编译排除。
#if DEBUG
            // .WithDeveloperTools()   // 开发者工具（F12 调试面板），当前注释掉了
#endif

            .WithInterFont()        // 加载 Inter 字体（跨平台默认 UI 字体）
            .LogToTrace();          // 把日志输出到调试跟踪（Debug 输出窗口 / 控制台）
}   // ← 文件范围命名空间下，Program 类无需再闭合 namespace 的大括号
