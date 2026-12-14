// Console.WriteLine("Hello, World!");
using System.Net.Sockets;
using Modbus.Device;

using var client = new TcpClient("127.0.0.1", 5020);
var master = ModbusIpMaster.CreateIp(client);

// 参数：从站ID=1，起始地址=0（协议地址0对应 DataStore[1]），读2个
ushort[] registers = master.ReadHoldingRegisters(1, 0, 2);

Console.WriteLine($"温度 = {registers[0] / 10.0} ℃");
Console.WriteLine($"压力 = {registers[1] / 10.0} MPa");
