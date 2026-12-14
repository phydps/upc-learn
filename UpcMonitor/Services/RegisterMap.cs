using UpcMonitor.Models;
using System;

namespace UpcMonitor.Services;

public class RegisterMap
{
  /// <summary>
  /// 模拟 PLC 保持寄存器。将来接 Modbus 时，这个类换成 ModbusMaster.ReadHoldingRegisters 即可。
  /// 每台设备占 2 个寄存器：[基地址]=温度×10，[基地址+1]=压力×10
  /// </summary>

  public const int RegistersPerDevice = 2;
  private readonly ushort[] _registers;
  private readonly Random _rnd = new();

  public RegisterMap(int deviceCount)
      => _registers = new ushort[deviceCount * RegistersPerDevice];

  // 对应 Modbus 的 ReadHoldingRegisters
  public ushort Read(int address) => _registers[address];

  // 模拟 PLC 自动刷新寄存器
  public void Simulate()
  {
    for (int i = 0; i < _registers.Length / RegistersPerDevice; i++)
    {
      int b = i * RegistersPerDevice;
      _registers[b] = (ushort)(600 + _rnd.Next(0, 1601));  // 温度 60.0~220.0 → 600~2200
      _registers[b + 1] = (ushort)(50 + _rnd.Next(0, 101));   // 压力 5.0~15.0  → 50~150
    }
    // Console.WriteLine($"寄存器数组：{string.Join(", ", _registers)}");

    // for (int i = 0; i < _registers.Length; i++)
    //   Console.WriteLine($"  寄存器[{i}] = {_registers[i]}");
  }
}
