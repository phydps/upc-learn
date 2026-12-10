using Avalonia;
using Avalonia.Controls;

namespace UpcMonitor.Views;

public partial class DeviceCard : UserControl
{
  public static readonly StyledProperty<Models.Device?> DeviceProperty =
      AvaloniaProperty.Register<DeviceCard, Models.Device?>(nameof(Device));

  public Models.Device? Device
  {
    get => GetValue(DeviceProperty);
    set => SetValue(DeviceProperty, value);
  }

  public DeviceCard()
  {
    InitializeComponent();
  }
}
