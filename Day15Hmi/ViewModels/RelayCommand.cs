using System.Windows.Input;
using System;

namespace Day15Hmi.ViewModels;

public class RelayCommand : ICommand
{
  private readonly Action _execute; //执行动作
  private readonly Func<bool>? _canExecute; //能不能执行

  public RelayCommand(Action execute, Func<bool>? canExecute = null)
  {
    _canExecute = canExecute;
    _execute = execute;
  }
  // 委托
  public event EventHandler? CanExecuteChanged;

  public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
  public void Execute(object? parameter) => _execute();
  public void RaiseCanExecuteChanged() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}