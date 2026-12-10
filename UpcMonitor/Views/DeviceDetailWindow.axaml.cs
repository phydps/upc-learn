using Avalonia.Controls;
using Avalonia.Interactivity;
using UpcMonitor.Models;

namespace UpcMonitor.Views;

public partial class DeviceDetailWindow : Window
{
  public DeviceDetailWindow()
  {
    InitializeComponent();
  }

  public DeviceDetailWindow(Device device)
  {
    InitializeComponent();
    DataContext = device;
  }

  private void Close_Click(object? sender, RoutedEventArgs e) => Close();
}
