// Console.WriteLine("Hello, World!");
using Day13Structure.Models;
using Day13Structure.Services;

var service = new DeviceService();
var alarmService = new AlarmService();


Console.WriteLine("\n--全部设备--");

foreach(var item in service.getAll())
{
  Console.WriteLine($"{item.Name} | {item.Id} | {item.Status}");
}

Console.WriteLine("\n-- 在线设备（LINQ 在 Service 层）--");
foreach (var item in service.getOnline())
{
  Console.WriteLine($"{item.Name} | {item.Temperature}");
}

Console.WriteLine("\n-- 温度报警检查 --");                    
alarmService.printAlarmInfo(service.getAll());