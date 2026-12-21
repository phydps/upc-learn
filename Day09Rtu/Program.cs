// Console.WriteLine("Hello, World!");

using System.IO.Ports;

// ===== CRC16 校验（Modbus 专用：多项式 0xA001，初值 0xFFFF，低位在前）=====
static ushort CalcCrc16(byte[] data)
{
  ushort crc = 0xFFFF;
  foreach (byte b in data)
  {
    crc ^= b;
    for (int i = 0; i < 8; i++)
      crc = (crc & 1) != 0 ? (ushort)((crc >> 1) ^ 0xA001) : (ushort)(crc >> 1);
  }
  return crc;
}

/*  Modbus RTU完整时序：
1. 主站空闲 → 发请求帧 01 03 00 00 00 02 C4 0B
2. 总线上所有从站都收到，但只有地址=1 的从站处理
3. 从站校验 CRC → 通过 → 读寄存器 40001/40002 → 得到 600/50
4. 从站组响应帧 01 03 04 02 58 00 32 FB 8D 发回
5. 主站收到 → 校验 CRC → 解析 → 600/10=60.0℃, 50
6. 帧间静默 ≥3.5 字符 → 本次事务结束，主站可发起下一次
*/



// ===== 1. 手工拼 RTU 请求帧：读 40001 起 2 个寄存器 =====
byte[] payload = { 0x01, 0x03, 0x00, 0x00, 0x00, 0x02 };  // 地址+功能码+起始地址+数量
ushort crc = CalcCrc16(payload);
byte[] frame = new byte[8];
Array.Copy(payload, frame, 6);
frame[6] = (byte)(crc & 0xFF);    // CRC 低字节在前
frame[7] = (byte)(crc >> 8);      // CRC 高字节在后
Console.WriteLine("请求帧: " + BitConverter.ToString(frame).Replace("-", " "));
// 预期: 01-03-00-00-00-02-C4-0B

// ===== 2. 通过虚拟串口发送，读响应 =====
using var port = new SerialPort("/tmp/ttyV0", 9600, Parity.None, 8, StopBits.One);
port.ReadTimeout = 3000;
port.Open();

port.Write(frame, 0, frame.Length);

// RTU 无长度字段：读固定 9 字节（地址1+FC1+字节数1+数据4+CRC2）
byte[] response = new byte[9];
int read = 0;
while (read < 9)
  read += port.Read(response, read, 9 - read);
Console.WriteLine("响应帧: " + BitConverter.ToString(response).Replace("-", " "));
// 预期: 01-03-04-02-58-00-32-XX-XX（CRC 我们算出应为 FB-8D）

// ===== 3. 校验响应 CRC =====
ushort crcRecv = (ushort)(response[7] | (response[8] << 8));       // 帧里低在前，拼回来
ushort crcCalc = CalcCrc16(response.AsSpan(0, 7).ToArray());       // 前 7 字节算 CRC
Console.WriteLine($"CRC 校验: 收到 0x{crcRecv:X4}, 计算 0x{crcCalc:X4} → {(crcRecv == crcCalc ? "通过" : "失败")}");

// ===== 4. 解析数据 =====
int reg0 = (response[3] << 8) | response[4];
int reg1 = (response[5] << 8) | response[6];
Console.WriteLine($"40001={reg0} ({(double)reg0 / 10}℃), 40002={reg1}");