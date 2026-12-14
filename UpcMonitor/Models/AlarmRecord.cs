

namespace UpcMonitor.Models;

public class AlarmRecord
{
  public DateTime Time { get; set; }
  public string DeviceName { get; set; } = "";

  public double Temperature { get; set; }
  public string Text => $"{Time:yyyy-MM-dd HH:mm:ss} {DeviceName} 温度 {Temperature}℃ 超限！！！";
}
  