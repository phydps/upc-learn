// Console.WriteLine("Hello, World!");
using System.Net;
using System.Net.Sockets;
using Modbus.Device;
using Modbus.Data;
using System.Timers;

// 端口用 5020（502 是标准端口，macOS 非 root 用户没权限绑定）
var listener = new TcpListener(IPAddress.Any, 5020);
listener.Start();
Console.WriteLine("Modbus 从站已启动，端口 5020");

var slave = ModbusTcpSlave.CreateTcp(1, listener);
slave.DataStore = DataStoreFactory.CreateDefaultDataStore();

// 坑：NModbus4 的 DataStore 索引从 1 开始（40001 对应 [1]）
// slave.DataStore.HoldingRegisters[1] = 1850;  // 温度 60.0℃
// slave.DataStore.HoldingRegisters[2] = 50;   // 压力 5.0MPa
var rnd = new Random();

void RefreshRegisters()
{
  for (int i = 0; i < 4; i++)
  {
    int b = i * 2 + 1;
    slave.DataStore.HoldingRegisters[b] = (ushort)(600 + rnd.Next(0,1601));//Temperature(60.0~220.0)
    slave.DataStore.HoldingRegisters[b+1] = (ushort)(50 + rnd.Next(0,101));//Pressure(5.0~15.0)
  }
}

RefreshRegisters();//启动时先填一次数据

//2秒刷新一次数据
var timer = new System.Timers.Timer(2000);
timer.Elapsed +=(_,_) => RefreshRegisters();
timer.Start();

slave.Listen();   // 阻塞监听
Console.WriteLine("从站运行中，8 个寄存器每 2 秒刷新，按回车退出");
Console.ReadLine();