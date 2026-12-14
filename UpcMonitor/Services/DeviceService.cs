using System;
using System.Collections.ObjectModel;
using UpcMonitor.Models;
using System.Text.Json;
using System.Collections.Generic;
using System.IO;

namespace UpcMonitor.Services;

public class DeviceService: IDisposable
{
  // private readonly Random _rnd = new();

  // public ObservableCollection<Device> Devices { get; } = new()
  // {        
  //   new Device { Id = 1, Name = "A-01 注塑机", Temperature = 182.5, Pressure = 12.3, Status = "运行中" },
  //   new Device { Id = 2, Name = "A-02 机械臂", Temperature = 35.0,  Pressure = 8.5,  Status = "已停止" },
  //   new Device { Id = 3, Name = "B-01 检测台", Temperature = 215.8, Pressure = 13.1, Status = "报警" },
  //   new Device { Id = 4, Name = "B-02 包装机", Temperature = 68.2,  Pressure = 9.0,  Status = "运行中" },
  // };

  // public void Update()
  // {
  //   foreach (var device in Devices)
  //   {
  //     device.Temperature = Math.Round(60 + _rnd.NextDouble() * 160, 1);  // 60~220
  //     device.Pressure = Math.Round(5 + _rnd.NextDouble() * 10, 1);       // 5~15      
  //   }
  // }
  // private readonly RegisterMap _registers;
  private readonly ModbusService _modbus;
  private readonly AlarmService _alarmService = new();
  private readonly int _deviceCount;
  public ObservableCollection<Device> Devices { get; } = new();

  public DeviceService(string configPath,ModbusService modbus)
  {
    _modbus = modbus;
    
    // 从json配置文件读取设备数量
    var json = File.ReadAllText(configPath);
    var config = JsonSerializer.Deserialize<List<DeviceConfig>>(json) ?? new();
    _deviceCount = config.Count;

    // 按配置数量建寄存器映射
    // _registers = new RegisterMap(config.Count);

    // 用配置初始化设备
    foreach (var i in config)
    {
      Devices.Add(new Device { Id = i.Id, Name = i.Name, Line = i.Line, Status = "已停止" });
    };
    Update();
  }
  public void Update()
  {
    // _registers.Simulate();

    // 从modbus读取寄存器
    ushort[] registers = _modbus.ReadRegisters(_deviceCount);

    for (int i = 0; i < Devices.Count; i++)
    {
      int b = i * RegisterMap.RegistersPerDevice;
      var d = Devices[i];
      // d.Temperature = _registers.Read(b) / 10.0;        // 整数还原成小数
      // d.Pressure = _registers.Read(b + 1) / 10.0;
      d.Temperature = registers[b] / 10.0;
      d.Pressure = registers[b + 1] / 10.0; 
      d.Status = _alarmService.IsAlarm(d) ? "报警" : "运行中";
    }
  }
  public void Dispose()
  {
    _modbus.Dispose();
  }
}