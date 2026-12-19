// Console.WriteLine("Hello, World!");
using System.Net.Sockets;

// 链接从站
using var client = new TcpClient();
await client.ConnectAsync("localhost", 5020);
using var stream = client.GetStream();

// 手动组装请求报文：功能码03 从地址0 2个寄存器
//MBAP头（7字节） + PDU（5字节） = 12字节
byte[] requestHeader =
{
  0x00, 0x01, // Transaction ID
  0x00, 0x00, // Protocol ID（TCP 固定0）
  0x00, 0x06, // Data Length（6字节）= Unit ID 1 + PDU 5字节
  0x01,       // Unit ID
  0x03,       //Funtion Code 03
  0x00,0x00,  // Start Address 40001(0)
  0x00,0x02,  // Quantity of Registers 2  
};

await stream.WriteAsync(requestHeader);
Console.WriteLine("请求：" + BitConverter.ToString(requestHeader).Replace("-", " "));

// 2.读取响应：先读6字节 头，再按Length读剩余
byte[] header = new byte[6];
await ReadExactlyAsync(stream, header, 6);
int length = (header[4] << 8) | header[5]; // Length = Unit ID + PDU
byte[] response = new byte[length];
Console.WriteLine("Length: " + length);
await ReadExactlyAsync(stream, response, length);

// 解析PDU
Console.WriteLine("[5] 响应: " + BitConverter.ToString(response).Replace("-", " "));
byte unitId = response[0];
byte functionCode = response[1];
byte byteCount = response[2];
if (functionCode == 0x03)
{
  // 解析寄存器值
  int reg0 = (response[3] << 8) | response[4];
  int reg1 = (response[5] << 8) | response[6];
  Console.WriteLine($"40001= {reg0},温度= {reg0 / 10} ℃");
  Console.WriteLine($"40002= {reg1},压力= {reg1 / 10} PMA");
}
else
{
  Console.WriteLine($"异常响应！功能码 = 0x{functionCode:X2}（0x83 表示异常）");
}

// 严格读满指定字节数（呼应 Day6 的粘包解法）
static async Task ReadExactlyAsync(NetworkStream s, byte[] buf, int count)
{
  int read = 0;
  while (read < count)
    read += await s.ReadAsync(buf, read, count - read);
}
