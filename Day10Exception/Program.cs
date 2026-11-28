using System.Threading;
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
    new Device { Id = 99, Name = "B-99 贴合机", IsOnline = true,  Status = "Alarm",   Temperature = 198.3 },

};

Console.WriteLine("===== 1. try/catch 基础：模拟读取 PLC 数据 =====\n");
foreach (var item in devices)
{
  try
  {
    double temp = ReadTemperature(item);
    Console.WriteLine($"  [OK] {item.Name}: {temp}°C");
  }
  catch (PlcOfflineException e)
  {
    
    Console.WriteLine($"  [离线]：{item.Name} {e.Message}");
  } 
  catch(TimeoutException exc)
  {
    Console.WriteLine($"  [超时]： {exc.Message}");

  }
  catch(Exception e)
  {
    Console.WriteLine($"  [错误]：{item.Name} {e.Message}");
  }
}

Console.WriteLine("\n===== 2. finally：无论成功失败都执行 =====\n");
try
{
  var data = devices.First(i => i.Status == "NOT_EXIST");
  Console.WriteLine(data?.Name ?? "test");
}
catch (InvalidOperationException exc)
{
  
  Console.WriteLine($"  捕获异常: {exc.GetType().Name}");
}
finally
{
  Console.WriteLine($"  [finally]资源释放 执行");
}

Console.WriteLine("\n===== 3. throw：主动抛出异常 =====\n");
try
{
  ValidateTemperature(999);
  Console.WriteLine("温度合法");
}
catch (ArgumentOutOfRangeException exc)
{
  Console.WriteLine($"  校验失败：{exc.Message}");
}


// ========== 业务方法 ==========
double ReadTemperature(Device d)
{
    if (!d.IsOnline) throw new PlcOfflineException($"设备 {d.Name} 不在线，无法读取");
    if (d.Temperature > 200) throw new Exception($"温度 {d.Temperature} 超过量程");
    if (d.Id == 99) throw new TimeoutException($"设备 {d.Name} 响应超时（5000ms）");
    return d.Temperature;
}

// void FindById(int id)
// {
//   if(99 == id)
//   {
//     throw new TimeoutException($"设备 {d.Name} 响应超时（5000ms）");
//   }
// }

void ValidateTemperature(double t)
{
    if (t < 0 || t > 300)
        throw new ArgumentOutOfRangeException(nameof(t), t ,$"温度 {t} 超出 0~300 范围");
}

// 自定义异常类（放最后，继承 Exception）
class PlcOfflineException : Exception
{
    public PlcOfflineException(string message) : base(message) { }
}

class Device
{
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public bool IsOnline { get; set; }
  public string Status { get; set; } = "";
  public double Temperature { get; set; }
}