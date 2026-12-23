// Console.WriteLine("Hello, World!");
using System;
using Microsoft.Data.Sqlite;

// 连接数据库
string connStr = "Data Source=upc_data.db";
using var conn = new SqliteConnection(connStr);
conn.Open();

// 1.建表
using (var cmd = conn.CreateCommand())
{
  cmd.CommandText = @"
    CREATE TABLE IF NOT EXISTS SensorData (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        DeviceCode TEXT NOT NULL,
        Temperature REAL NOT NULL,
        Humidity INTEGER NOT NULL,
        RecordedAt TEXT NOT NULL
    );";
  cmd.ExecuteNonQuery();
}
Console.WriteLine("[1]表 SensorData 已创建成功");

// 2.插入数据
string[] devices = { "A01", "B01" };
var rnd = new Random();
for (int i = 0; i < 6; i++)
{
  using var cmd = conn.CreateCommand();
  cmd.CommandText = @"
    INSERT INTO SensorData (DeviceCode, Temperature, Humidity, RecordedAt)
  VALUES (@code, @temp, @hum, @time);";
  cmd.Parameters.AddWithValue("@code", devices[i % 2]);
  cmd.Parameters.AddWithValue("@temp", 60.0 + rnd.NextDouble() * 10);
  cmd.Parameters.AddWithValue("@hum", 45 + rnd.Next(20));
  cmd.Parameters.AddWithValue("@time", DateTime.Now.AddSeconds(-i * 2).ToString("yyyy-MM-dd HH:mm:ss"));
  cmd.ExecuteNonQuery();
}
Console.WriteLine("[1]表 SensorData 插入6条数据成功");

// 3.查询数据
Console.WriteLine("\n[3] 全部记录:");
using (var cmd = conn.CreateCommand())
{
  cmd.CommandText = "Select Id,DeviceCode, Temperature, Humidity, RecordedAt from SensorData order by Id;";
  using var reader = cmd.ExecuteReader();
  while (reader.Read())
  {
    Console.WriteLine($" {reader.GetInt32(0),2} | {reader.GetString(1)} | {reader.GetDouble(2):F1} ℃ | {reader.GetInt32(3)}% | {reader.GetString(4)}");
  }
}


// 4.数据聚合分组
Console.WriteLine("\n[4] 按设备统计：");
using (var cmd = conn.CreateCommand())
{
  cmd.CommandText = @"SELECT DeviceCode, COUNT(*), AVG(Temperature), MAX(Humidity)
        FROM SensorData GROUP BY DeviceCode;";
  using var reader = cmd.ExecuteReader();
  while (reader.Read())
  {
    Console.WriteLine($"  {reader.GetString(0)}: {reader.GetInt32(1)} 条, 平均温度 {reader.GetDouble(2):F1}℃, 最高湿度 {reader.GetInt32(3)}%");
  }
}



