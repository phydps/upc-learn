using Avalonia.Controls;
using Avalonia.Input;
using UpcMonitor.Models;

namespace UpcMonitor.Views;

public partial class MonitorWindow : Window
{
  public MonitorWindow()
  {
    InitializeComponent();

    DataContext = new ViewModels.DeviceViewModel();
  }

  private void DevicesList_DoubleTapped(object? sender, TappedEventArgs e)
  {
    if (sender is ListBox listBox && listBox.SelectedItem is Device device)
    {
      var detail = new DeviceDetailWindow(device);
      detail.Show(this);
    }
  }

  private void OpenHistory_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
  {
    new HistoryWindow((ViewModels.DeviceViewModel)DataContext!).Show(this);
  }
}
