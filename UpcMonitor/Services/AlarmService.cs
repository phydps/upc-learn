using UpcMonitor.Models;

namespace UpcMonitor.Services;

public class AlarmService
{
  // 温度报警阈值
  private const double AlarmThreshold = 200.0;
  public bool IsAlarm(Device device)
  {
    return device.Temperature > AlarmThreshold;
  }
}