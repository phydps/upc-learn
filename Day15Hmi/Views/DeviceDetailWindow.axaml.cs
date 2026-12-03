using Avalonia.Controls;
using Avalonia.Interactivity;
using Day15Hmi.Models;

namespace Day15Hmi.Views;

public partial class DeviceDetailWindow: Window
{
  // 无参构造
  public DeviceDetailWindow()
  {
    InitializeComponent();
  }
  // 带参构造
  public DeviceDetailWindow(Device device)
  {
    InitializeComponent();
    // 父组件传参 接收
    DataContext = device;
  }
  public void Close_Click(object? sender, RoutedEventArgs e) => Close();
}