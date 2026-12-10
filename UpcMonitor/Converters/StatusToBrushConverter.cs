using System;
using System.Globalization;
using Avalonia.Data.Converters;
using Avalonia.Media;

namespace UpcMonitor.Converters;

public class StatusToBrushConverter : IValueConverter
{
  public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
      => value switch
      {
        "运行中" => new SolidColorBrush(Color.Parse("#16a34a")),
        "报警" => new SolidColorBrush(Color.Parse("#dc2626")),
        "已停止" => new SolidColorBrush(Color.Parse("#64748b")),
        _ => new SolidColorBrush(Color.Parse("#94a3b8"))
      };

  public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
      => throw new NotImplementedException();
}
