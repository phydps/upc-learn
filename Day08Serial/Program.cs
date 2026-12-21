// Console.WriteLine("Hello, World!");

using System.IO.Ports;
using System.Text;
using System.Text;

// 打开虚拟串口两端：ttyV0 负责收，ttyV1 负责发
using var portIn = new SerialPort("/tmp/ttyV0", 9600, Parity.None, 8, StopBits.One);
// {
//   Encoding = Encoding.UTF8          // 关键：默认 ASCII 不认中文
// };
using var portOut = new SerialPort("/tmp/ttyV1", 9600, Parity.None, 8, StopBits.One);
// {
//   Encoding = Encoding.UTF8          // 关键：默认 ASCII 不认中文
// };

// DataReceived：后台线程收到数据时触发（****DataReceived 事件）
portIn.DataReceived += (sender, e) =>
{
  if (e.EventType == SerialData.Chars)
  {
    // string msg = portIn.ReadExisting();   // 读走缓冲区里的字符串
    //     Console.WriteLine($"\n[ttyV0_收到] {msg}");
    //读取十六进制数据
    int n = portIn.BytesToRead;
    byte[] buf = new byte[n];
    portIn.Read(buf, 0, n);
    Console.WriteLine($"\n[ttyV0_收到] {n}字节，" + BitConverter.ToString(buf).Replace("-", " "));
    Console.Write("发送> ");               // 重画提示符，因为输出被打断了
  }
};

portIn.Open();
portOut.Open();
Console.WriteLine("串口已打开，输入消息发送（exit 退出）");
Console.Write("ttyV1_发送> ");

while (true)
{
  var msg = Console.ReadLine();
  if (msg == "exit") break;
  // portOut.Write(msg + "\n");                // 从 ttyV1 写出，ttyV0 会收到
  // 字符串转十六进制发送
  byte[] bytes = Encoding.UTF8.GetBytes(msg + "\n");
  portOut.Write(bytes,0,bytes.Length);
}
