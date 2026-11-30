using System.Collections.Generic;
using Day13Structure.Models;

namespace Day13Structure.Services;

public class DeviceService
{
  private readonly List<Device> _devices = new()
  {
    new Device { Id = 1, Name = "A-01 注塑机", IsOnline = true,  Status = "Running", Temperature = 182.5 },
    new Device { Id = 2, Name = "A-02 机械臂", IsOnline = true,  Status = "Idle",    Temperature = 235.0  },
    new Device { Id = 3, Name = "A-03 传送带", IsOnline = false, Status = "Offline", Temperature = 0     },
  };

  // public List<Device> getAll(){return _devices;}
  public List<Device> getAll() => _devices;

  public List<Device> getOnline() => _devices.Where(i => i.IsOnline).ToList();

}