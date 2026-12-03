// using Avalonia.Media;

namespace UpcMonitor.Models;

public class Device
{
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public double Temperature { get; set; }
  public double Pressure { get; set; }
  public string Status { get; set; } = "";
  // public IBrush StatusBrush => Status switch
  // {
  //   "运行中" => new SolidColorBrush(Color.Parse("#16a34a")),  // 绿
  //   "报警"   => new SolidColorBrush(Color.Parse("#dc2626")),  // 红
  //   _        => new SolidColorBrush(Color.Parse("#64748b"))   // 灰
  // };
}