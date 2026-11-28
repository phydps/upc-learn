// Console.WriteLine("Hello, World!");
using System;
using System.Collections.Generic;
using System.Linq;


// ===== 模拟设备数据（真实上位机里这些来自 PLC 采集）=====
var devices = new List<Device>
{
    new Device { Id = 1, Name = "A-01 注塑机", IsOnline = true,  Status = "Running", Temperature = 182.5 },
    new Device { Id = 2, Name = "A-02 机械臂", IsOnline = true,  Status = "Idle",    Temperature = 35.0  },
    new Device { Id = 3, Name = "A-03 传送带", IsOnline = false, Status = "Offline", Temperature = 0     },
    new Device { Id = 4, Name = "B-01 检测台", IsOnline = true,  Status = "Alarm",   Temperature = 215.8 },
    new Device { Id = 5, Name = "B-02 包装机", IsOnline = true,  Status = "Running", Temperature = 68.2  },
    new Device { Id = 6, Name = "B-03 贴合机", IsOnline = true,  Status = "Alarm",   Temperature = 198.3 },
};

Console.WriteLine("===== 1. Where 筛选在线设备 =====");
var res = devices.Where(item => item.IsOnline).ToList();
foreach (var item in res)
{
  Console.WriteLine($"{item.Name}");
}

Console.WriteLine("\n===== 2. Where + 复合条件：在线且温度 > 180 =====");
var res2 = devices.Where(item => item.IsOnline && item.Temperature > 180).ToList();
foreach (var item in res2)
{
  Console.WriteLine($"{item.Name,2} {item.Temperature}°C");
}

Console.WriteLine("\n===== 3. Select 投影：只取设备名 =====");
var names = devices.Select(item => item.Name).ToList();
Console.WriteLine(string.Join(" | ", names));

Console.WriteLine("\n===== 4. OrderByDescending 按温度降序 =====");
var temps = devices.OrderByDescending(item => item.Temperature).ToList();
foreach (var item in temps)
{
  Console.WriteLine($"{item.Name} 的温度是{item.Temperature}°C");
}

Console.WriteLine("\n===== 5. GroupBy 按状态分组（今日检验重点）=====");
foreach (var item in devices.GroupBy(item => item.Status))
{
  Console.WriteLine($"状态是{item.Key}，状态对应数量是：{item.Count()}");
}

Console.WriteLine("\n===== 6. FirstOrDefault 找第一台报警设备 =====");
var alermDevice = devices.FirstOrDefault(i => i.Status == "Alarm2");
Console.WriteLine($"告警设备信息：{alermDevice?.Name ?? "无报警设备"}");

Console.WriteLine("\n===== 7. Any / All / Count =====");
Console.WriteLine($"有设备告警：{devices.Any(i => i.Status == "Alarm")}");
Console.WriteLine($"设备全部在线：{devices.All(i => i.IsOnline)}");
Console.WriteLine($"设备在线数量：{devices.Count(i => i.IsOnline)}");

Console.WriteLine("\n===== 8. 查询语法（类 SQL）=====");
var query = from d in devices where d.IsOnline && d.Temperature > 150 orderby d.Temperature descending select d.Name;
foreach (var item in query)
{
  Console.WriteLine($"{item}");
}

class Device
{
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public bool IsOnline { get; set; }
  public string Status { get; set; } = "";
  public double Temperature { get; set; }
}