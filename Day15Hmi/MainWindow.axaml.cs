using System;
using System.Data;
using System.Collections.Specialized;
using Avalonia.Controls;
using System.Collections.Generic;
using Avalonia.Interactivity;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Day15Hmi.ViewModels;

namespace Day15Hmi;

public partial class MainWindow : Window
{
  public MainWindow()
  {
    InitializeComponent();
    // DataContext = this;
    DataContext = new DeviceViewModel();

    // 数据填充
    var rows = new List<DeviceRow>
    {
      new() { Id = 1, Name = "A-01 注塑机", Temperature = 182.5, Pressure = 12.3, Status = "Running" },
      new() { Id = 2, Name = "A-02 机械臂", Temperature = 35.0,  Pressure = 8.5,  Status = "Idle" },
      new() { Id = 3, Name = "B-01 检测台", Temperature = 215.8, Pressure = 13.1, Status = "Alarm" },
      new() { Id = 4, Name = "B-02 包装机", Temperature = 68.2,  Pressure = 9.0,  Status = "Running" },
    };
    dgDevices.ItemsSource = rows;
  }

  private void Start_Click(object? sender, RoutedEventArgs e)
  {
    txtStatus.Text = "系统运行中";
  }

  private void Stop_Click(object? sender, RoutedEventArgs e)
  {
    txtStatus.Text = "系统已停止";
  }

  private void Reset_Click(object? sender, RoutedEventArgs e)
  {
    txtStatus.Text = "系统就绪";
  }
  private void SaveDevice_Click(object? sender, RoutedEventArgs e)
  {
    // Console.WriteLine("点击保存按钮");
    string name = txtName.Text ?? "";
    string type = (cmbType.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "";
    bool enabled = chkEnabled.IsChecked == true;
    string mode = rbAuto.IsChecked == true ? "自动" : "手动";

    resultText.Text = $"已保存：{name} / {type} / {(enabled ? "启用" : "停用")} / {mode}模式";
    txtStatus.Text = $"设备【{name}】已保存";

  }
  // public string Greeting => "你好，数据绑定！这是从 DataContext 读出来的";

  // private void HeatUp_Click(object? sender, RoutedEventArgs e)
  // {
  //   if (DataContext is DeviceViewModel vm)
  //     vm.Temperature += 5;
  // }

  // private void CoolDown_Click(object? sender, RoutedEventArgs e)
  // {
  //   if (DataContext is DeviceViewModel vm)
  //     vm.Temperature -= 5;
  // }

}

// public class DeviceViewModel : INotifyPropertyChanged
// {
//   public event PropertyChangedEventHandler? PropertyChanged;

//   private double _temperature = 25.0;
//   public double Temperature
//   {
//     get => _temperature;
//     set
//     {
//       _temperature = value;
//       OnPropertyChanged();
//       OnPropertyChanged(nameof(TemperatureText));
//       HeatUpCommand.RaiseCanExecuteChanged();
//       CoolDownCommand.RaiseCanExecuteChanged();
//     }
//   }
//   // 给界面显示用的字符串（带单位）
//   public string TemperatureText => $"{_temperature:F1} ℃";

//   // Day19 的 Greeting 搬到这里，保持原来的绿色文字不消失
//   public string Greeting => "你好，数据绑定！这是从 DataContext 读出来的";

//   private string _status = "已停止";
//   public string Status
//   {
//     get => _status;
//     set
//     {
//       _status = value;
//       OnPropertyChanged();
//     }
//   }

//   public RelayCommand HeatUpCommand { get; }
//   public RelayCommand CoolDownCommand { get; }
//   public RelayCommand StartCommand { get; }
//   public RelayCommand StopCommand { get; }

//   public DeviceViewModel()
//   {
//     HeatUpCommand = new RelayCommand(
//       () => Temperature += 5,
//       () => Temperature < 100
//     );
//     CoolDownCommand = new RelayCommand(
//       () => Temperature -= 5,
//       () => Temperature > 0
//     );
//     StartCommand = new RelayCommand(() => Status = "运行中");
//     StopCommand = new RelayCommand(() => Status = "已停止");
//   }

//   protected void OnPropertyChanged([CallerMemberName] string? name = null)
//     => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
// }

// public class RelayCommand : ICommand
// {
//   private readonly Action _execute;
//   private readonly Func<bool>? _canExecute;
//   public RelayCommand(Action execute, Func<bool>? canExecute = null)
//   {
//     _execute = execute;
//     _canExecute = canExecute;
//   }

//   public event EventHandler? CanExecuteChanged;

//   public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;

//   public void Execute(object? parameter) => _execute();

//   // 手动调用它，界面会重新问一次 CanExecute，刷新按钮可用性
//   public void RaiseCanExecuteChanged()
//     => CanExecuteChanged?.Invoke(this, EventArgs.Empty);

// }

public class DeviceRow
{
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public double Temperature { get; set; }
  public double Pressure { get; set; }
  public string Status { get; set; } = "";
};
