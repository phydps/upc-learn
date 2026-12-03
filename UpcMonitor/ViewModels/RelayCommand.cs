using System;              // Action、Func<>、EventHandler 等基础类型
using System.Windows.Input; // ICommand 接口（本来是 WPF 的，Avalonia 沿用同一套，方便 MVVM 通用）

namespace UpcMonitor.ViewModels;

// ── RelayCommand：把"方法"包装成"可绑定的命令"────────────────
// 背景：XAML 按钮的 Command="{Binding XxxCommand}" 属性只接受实现了 ICommand 的对象，
// 而不接受普通方法。RelayCommand 就是那个"适配器"。
//
// 本类是学习 C# 的绝佳样本，浓缩了：接口实现、委托、可空性、空值运算符、表达式体方法。
public class RelayCommand : ICommand   // ": ICommand" 表示实现接口——必须实现接口约定的成员
{
  // ── 委托（Delegate）───────────────────────────────────────
  // 委托 = "对方法的引用"，可以像变量一样传递方法。
  //   Action            —— 无参数、无返回值的方法（如 () => Console.WriteLine()）
  //   Func<bool>        —— 无参数、返回 bool 的方法（如 () => x > 0）
  //
  // 委托字段保存"要执行什么"（_execute）和"能不能执行"（_canExecute），
  // 这样同一个 RelayCommand 类可复用于任何按钮逻辑，而不是为每个按钮写一个类。
  private readonly Action _execute;         // readonly：只能在构造函数里赋值，之后不可改（防误改）
  private readonly Func<bool>? _canExecute; // 末尾的 ? 表示"这个委托可以为 null"（可空引用类型）

  // ── 构造函数（Constructor）────────────────────────────────
  // 与类同名、无返回值，new 对象时自动调用，用来初始化字段。
  //
  // 参数默认值：Func<bool>? canExecute = null
  //   → 第二个参数是"可选参数"，不传就取默认值 null（表示"没有限制，什么情况都能点"）。
  //   → 可选参数必须放在必需参数后面。
  public RelayCommand(Action execute, Func<bool>? canExecute = null)
  {
    _execute = execute;       // 调用方传进来的"执行动作"存入字段
    _canExecute = canExecute; // 调用方传进来的"可用条件"存入字段
  }

  // ── 事件（Event）──────────────────────────────────────────
  // ICommand 接口要求实现 CanExecuteChanged 事件：
  // 当"能否执行"的条件变了，就触发它，按钮会自动重新查询 CanExecute
  // ——决定自己是该亮（可点）还是灰（禁用）。
  // EventHandler? 表示事件可能没有任何订阅者（=null），所以触发时要用 ?. 安全调用。
  public event EventHandler? CanExecuteChanged;

  // ── 接口成员 ①：查询"按钮现在能点吗"────────────────────────
  // UI 会频繁调用此方法来刷新按钮状态。
  // 逐段拆解 `_canExecute?.Invoke() ?? true`：
  //   _canExecute?.Invoke()  —— 若 _canExecute 不为 null 就调用它，得到 bool?（可能没有结果）
  //   ?? true                —— 若上一步是 null（即没传条件），取默认值 true（默认可点）
  // 一行同时处理"有条件"和"无条件"两种情况，是 ?. 与 ?? 组合的经典用法。
  public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

  // ── 接口成员 ②：执行命令（按钮被点击时 UI 调用）────────────
  // 转调用构造时存下的 _execute 委托。parameter 是命令参数（CommandParameter），本项目没用到。
  public void Execute(object? parameter) => _execute();

  // ── 主动通知按钮刷新状态 ──────────────────────────────────
  // 何时需要？例如温度变化后，"加热"按钮的可用条件 (Temperature < 100) 结果变了，
  // 就要调用本方法触发 CanExecuteChanged，按钮才会重新变灰/变亮。
  // ?.Invoke(...) 的 ?. 也是防止"没人订阅事件"时空引用异常。
  public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}
