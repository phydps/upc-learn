using System.Text.Encodings.Web;
using Day14Simulator.Models;
using System.Text.Json;

namespace Day14Simulator.Services
{
  // 历史数据存储
  public class DataStorageService
  {
    private readonly string _file = "history.json";
    private readonly JsonSerializerOptions _option = new ()
    {
      WriteIndented = true,
      Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping // 汉字字符
    };
    private readonly List<HistoryRecord> _records = new ();
    /*
    新增一条设备的告警相关信息
    */
    public void Append(Device d, string alarm)
    {
      _records.Add(new HistoryRecord
      {
        Time = DateTime.Now,
        DeviceId = d.Id,
        DeviceName = d.Name,
        Temperature = d.Temperature,
        Pressure = d.Pressure,
        Alarm = alarm
      });
    }
    // 告警信息列表写入文件保存
    public void Save()
    {
      string json = JsonSerializer.Serialize(_records,_option);
      File.WriteAllText(_file,json);
    }

    // 前台打印最近日志
    public void PrintRecent(int count)
    {
      Console.WriteLine($"  --- 最近 {Math.Min(count, _records.Count)} 条历史记录 ---");
      foreach (var r in _records.Skip(Math.Max(0, _records.Count - count)))
      {
        Console.WriteLine($"  {r.Time:HH:mm:ss} | {r.DeviceName} | {r.Temperature}°C | {r.Pressure}MPa | {r.Alarm}");
      }
    }
  }
}