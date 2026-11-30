using System.Threading.Tasks;
// Console.WriteLine("Hello, World!");
using Day14Simulator.Models;
using Day14Simulator.Services;

var deviceService = new DeviceService();
var alarmService = new AlarmService();
var storage = new DataStorageService();

int round = 0;
bool running = true;
var cts = new CancellationTokenSource();

Console.WriteLine("===== 设备数据模拟器（阶段①收官项目）=====");
Console.WriteLine("设备: 20 台 | 刷新: 每 2 秒 | 报警阈值: 200°C");
Console.WriteLine("命令: [p]暂停 [r]恢复 [h]查历史 [q]退出并保存（输入后回车）\n");

var collectTask = Task.Run(async () =>
{
  while (!cts.Token.IsCancellationRequested)
  {
    if(running)
    {
      round++;
      deviceService.UpdateAllDevice();
      var alarms = alarmService.GetAlarms(deviceService.GetAllDevice());
      Console.WriteLine($"--- 第 {round} 轮采集 {DateTime.Now:HH:mm:ss} | 报警 {alarms.Count} 台 ---");
      foreach (var item in deviceService.GetAllDevice())
      {
        // 校验当前设备是否有超温 告警
        var flag = alarmService.IsAlarm(item) ? " ⚠报警" : "";
        Console.WriteLine($"  {item.Name} | {item.Temperature,6}°C | {item.Pressure,4}MPa | {item.Status}{flag}");
        storage.Append(item, flag.Trim());
      }
    }
    // 循环
    try { await Task.Delay(2000, cts.Token); }
    catch (TaskCanceledException) { break; }
  }
});

while (!cts.Token.IsCancellationRequested)
{
  var cmd = Console.ReadLine()?.Trim().ToLower();
  if (cmd == "q") { cts.Cancel(); break; }
  else if (cmd == "p") { running = false; Console.WriteLine("  >> 已暂停"); }
  else if (cmd == "r") { running = true; Console.WriteLine("  >> 已恢复"); }
  else if (cmd == "h") { storage.PrintRecent(10); }
}

// 存储设备信息 退出程序
storage.Save();
Console.WriteLine("\n已保存 history.json，程序退出。");
