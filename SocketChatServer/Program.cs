// Console.WriteLine("Hello, World!");

using System.Net;
using System.Net.Sockets;
using System.Text;

var listener = new TcpListener(IPAddress.Any, 5020);
listener.Start();
Console.WriteLine("SocketChatServer 已启动端口 5020。监听端口中...");

using var client = await listener.AcceptTcpClientAsync();
Console.WriteLine("已连接客户端");
using var stream = client.GetStream();//数据流

// var buff = new byte[1024];
// while (true)
// {
//   int len = stream.Read(buff);// 返回实际读到的字节数
//   if(len == 0) 
//   {
//     Console.WriteLine("客户端已断开连接");
//     break;
//   }
//   string msg = Encoding.UTF8.GetString(buff, 0, len);// 只取 len 长度！
//   Console.WriteLine($"收到客户端消息: {msg}");
//   await stream.WriteAsync(Encoding.UTF8.GetBytes("收到你方消息: " + msg+"。over！"));// 回复客户端
// }
// 接收（必须读满，ReadAsync 可能只读一部分）
static async Task<bool> ReadExactlyAsync(NetworkStream s, byte[] buf, int count)
{
  int read = 0;
  while (read < count)
  {
    int n = await s.ReadAsync(buf, read, count - read);
    if (n == 0) return false;
    read += n;
  }
  return true;
}
var lenBuf = new byte[4];
while (true)
{
  if (!await ReadExactlyAsync(stream, lenBuf, 4))
  {
    Console.WriteLine("客户端已断开连接");
    break;
  }
  int len = BitConverter.ToInt32(lenBuf);
  var data = new byte[len];
  if (!await ReadExactlyAsync(stream, data, len))
  {
    Console.WriteLine("客户端已断开连接");
    break;
  }
  string msg = Encoding.UTF8.GetString(data);
  Console.WriteLine($"收到客户端消息: {msg}");
  await stream.WriteAsync(Encoding.UTF8.GetBytes("收到你方消息。over！"));// 回复客户端
}
