using System.Data;
using System;
using Day14Simulator.Models;

// 设备数据管理
namespace Day14Simulator.Services
{
  public class DeviceService
  {
    private readonly List<Device> _devices = new();
    private readonly Random _rand = new();

    public DeviceService()
    {
      for(var i = 0; i <= 20; i++)
      {
        _devices.Add(new Device
        {
          Id = i,
          Name = $"设备-{i:D2}",
          Temperature = 60 + _rand.NextDouble() * 40,
          Pressure = 5 + _rand.NextDouble() * 5,
          Status = "Running",
          LastUpdate = DateTime.Now
        });
      }
    }

    public List<Device> GetAllDevice()
    {
      return _devices;
    }

    // 随机更新所有设备数据
    public void UpdateAllDevice()
    {
      foreach (var item in _devices)
      {
        item.Temperature =  Math.Round(60 + _rand.NextDouble() * 160, 1);  // 60~220
        item.Pressure =  Math.Round(5 + _rand.NextDouble() * 10, 1); //5~15
        item.Status = item.Temperature > 200 ? "Alarm" :"Running";
        item.LastUpdate = DateTime.Now;
      }
    }

  }
}