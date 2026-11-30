using System.Runtime.Intrinsics.X86;
using System.Net;
// Console.WriteLine("Hello, World!");
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;

var devices = new List<Device>
{
  new Device { Id = 1, Name = "A-01 注塑机", IsOnline = true,  Status = "Running", Temperature = 182.5 },
  new Device { Id = 2, Name = "A-02 机械臂", IsOnline = true,  Status = "Idle",    Temperature = 35.0  },
  new Device { Id = 3, Name = "A-03 传送带", IsOnline = false, Status = "Offline", Temperature = 0     },
};

var options = new JsonSerializerOptions
{
  WriteIndented = true,
  Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping  // 让中文不被转成 \uXXXX
};

Console.WriteLine("===== 1. 序列化：设备列表 → JSON 文件 =====");
string json = JsonSerializer.Serialize(devices,options);
File.WriteAllText("devices.json", json);
Console.WriteLine("已写入 devices.json:\n" + json);

Console.WriteLine("\n===== 2. 反序列化：JSON 文件 → 设备列表 =====");
var readJson = File.ReadAllText("devices.json");
var loaded = JsonSerializer.Deserialize<List<Device>>(readJson,options);
foreach(var i in loaded)
{
  Console.WriteLine($"{i.Id,2} {i.Name,2} {i.Status,2} {i.Temperature}°C");
}

Console.WriteLine("\n===== 3. 追加写入日志文件 =====");
string logFile = "collect.log";
File.AppendAllText(logFile,$"[{DateTime.Now:HH:mm:ss}]数据采集完成，共{loaded!.Count}台设备\n");
Console.WriteLine("日志:\n" + File.ReadAllText(logFile));


 class Device
{
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public bool IsOnline { get; set; }
  public string Status { get; set; } = "";
  public double Temperature { get; set; }
}