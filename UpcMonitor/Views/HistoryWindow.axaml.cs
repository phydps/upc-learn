using Avalonia.Controls;

namespace UpcMonitor.Views;

public partial class HistoryWindow : Window
{
  public HistoryWindow(ViewModels.DeviceViewModel vm )
  {
    InitializeComponent();

    DataContext = vm;
  }
}