using System.Net.Sockets;
using Modbus.Device;

namespace UpcMonitor.Services;

/// <summary>
/// 真·Modbus TCP 主站，替换 RegisterMap 的本地模拟。
/// </summary>
/// <remarks>
/// 该服务负责与 Modbus 从站进行通信，读取寄存器值。
/// </remarks>
public class ModbusService: IDisposable
{
  private readonly TcpClient _client;
  private readonly ModbusIpMaster _master;
  public bool IsConnected { get; private set; }
  public ModbusService(string ip, int port)
  {
    _client = new TcpClient(ip, port);
    _master = ModbusIpMaster.CreateIp(_client);
    IsConnected = true;
  }

  // <summary>
  // 读取从站的保持寄存器 起始地址0 读count*2 个寄存器（每个设备温度、压力各一个）
  // 返原始回ushort值
  // </summary>
  public ushort[] ReadRegisters(int deviceCount)
  {
    return _master.ReadHoldingRegisters(1,0, (ushort)(deviceCount * 2));
  }

  // 断开与从站的连接
  public void Dispose()
  {
    _client.Dispose();
    IsConnected = false;
  } 
}