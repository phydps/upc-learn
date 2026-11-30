using Day14Simulator.Models;

namespace Day14Simulator.Services
{
  // 报警判断
  public class AlarmService
  {
    private const double Threshold = 200.0; //设备告警标准温度

    //筛选出超温设备信息 
    public List<Device> GetAlarms(List<Device> list)
    {
      return list.Where(i => IsAlarm(i)).ToList();
    }
    // 判断台台设备是否需要告警
    public bool IsAlarm(Device d)
    {
      return d.Temperature > Threshold;
    }
  }
}