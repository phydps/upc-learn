// Console.WriteLine("Hello, World!");

using System.Net.Sockets;
using System.Text;

using var client = new TcpClient();
await client.ConnectAsync("localhost", 5020);
Console.WriteLine("已连接服务器,输入消息（exit 退出客户端）");
using var stream = client.GetStream();//获取数据流

while (true)
{
  Console.Write("我: ");
  string msg = Console.ReadLine() ?? string.Empty;
  if(msg == "exit")
  {
    break;
  }
  // await stream.WriteAsync(Encoding.UTF8.GetBytes(msg!));
  var data = (Encoding.UTF8.GetBytes(msg));
  await stream.WriteAsync(BitConverter.GetBytes(data.Length)); // 长度头
  await stream.WriteAsync(data); // 数据

  
  var buffer = new byte[1024];
  int len = await stream.ReadAsync(buffer);
  
  Console.WriteLine($"收到服务器消息:{Encoding.UTF8.GetString(buffer, 0, len)}");

}