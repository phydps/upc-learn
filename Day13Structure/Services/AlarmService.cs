using System.Collections.Generic;
using Day13Structure.Models;

namespace Day13Structure.Services;

public class AlarmService
{
  private const double _alarmTemperature = 200.0;
  // public 
  // 返回所有温度超阈值的设备
  public List<Device> checkTemperature(List<Device> deviceLists) => deviceLists.Where(i => i.Temperature > _alarmTemperature).ToList();

  // 输出报警信息
  public void printAlarmInfo(List<Device> list)
  {
    var alarms = checkTemperature(list);
    if(alarms.Count == 0)
    {
      Console.WriteLine("【正常】无超温设备");
      return;
    }
    Console.WriteLine($"【报警】共{alarms.Count}台设备温度超过{_alarmTemperature}°C：");
    foreach (var item in alarms)
    {
      Console.WriteLine($"  ⚠ {item.Name}:告警温度{item.Temperature}°C");
    }

  }
}