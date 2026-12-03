using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;

namespace Day15Hmi.Views;

public partial class DeviceCard : UserControl
{
    // 类似 Vue 的 props：外部传入 Device 对象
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
    // 双击show、传参
    private void OnDoubleTapped(object? sender, TappedEventArgs e)
    {
      if (Device == null) return;

      var detail = new DeviceDetailWindow(Device);   // 把当前设备传进去
      var parent = this.VisualRoot as Window;        // 找到父窗口

      if (parent != null)
        detail.Show(parent);                        // 非模态：可切回主窗口
      else
        detail.Show();
    }
}