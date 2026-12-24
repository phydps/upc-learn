// Console.WriteLine("Hello, World!");
using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

//设备模型
public class SensorRecord
{
  public long Id { get; set; }
  public string DeviceCode { get; set; } = "";
  public double Temperature { get; set; }
  public int Humidity { get; set; }
  public string RecordedAt { get; set; } = "";
}

// 统一封装 sql语句
public class SensorRecordRepository
{
  private readonly string _connStr;
  public SensorRecordRepository(string dbPath) => _connStr = $"Data Source={dbPath}";
  private SqliteConnection Open()
  {
    var conn = new SqliteConnection(_connStr);
    conn.Open();
    return conn;
  }

  public void InitTable()
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
      CREATE TABLE IF NOT EXISTS SensorRecord (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        DeviceCode TEXT NOT NULL,
        Temperature REAL NOT NULL Check(Temperature between -50 and 200),
        Humidity INTEGER NOT NULL,
        RecordedAt TEXT NOT NULL
      );";
    cmd.ExecuteNonQuery();
    Console.WriteLine("[1]表 SensorRecord 已创建成功");
  }

  // 插入单条数据,，返回自增主键
  public long Insert(SensorRecord record)
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
      INSERT INTO SensorRecord (DeviceCode, Temperature, Humidity, RecordedAt)
    VALUES (@code, @temp, @hum, @time);";
    cmd.Parameters.AddWithValue("@code", record.DeviceCode);
    cmd.Parameters.AddWithValue("@temp", record.Temperature);
    cmd.Parameters.AddWithValue("@hum", record.Humidity);
    cmd.Parameters.AddWithValue("@time", record.RecordedAt);
    cmd.ExecuteNonQuery();          // 先只管插入
    Console.WriteLine($"表 SensorRecord 插入记录成功：{record.DeviceCode} {record.Temperature:F1} ℃ {record.Humidity}% {record.RecordedAt}");
    // 再查询插入的自增主键，并返回
    using var idCmd = conn.CreateCommand();
    idCmd.CommandText = "SELECT last_insert_rowid();";
    // 返回自增主键
    return Convert.ToInt64(idCmd.ExecuteScalar());   // 同一连接上取自增 Id
  }

  // 查看全部数据
  public List<SensorRecord> GetAll()
  {
    var list = new List<SensorRecord>();
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "Select Id,DeviceCode, Temperature, Humidity, RecordedAt from SensorRecord order by Id;";
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
      list.Add(ReadRow(reader));
    }
    return list;
  }

  // 按设备code筛选
  public List<SensorRecord> GetByDeviceCode(string deviceCode)
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "Select Id,DeviceCode, Temperature, Humidity, RecordedAt from SensorRecord where DeviceCode = @code order by Id;";
    cmd.Parameters.AddWithValue("@code", deviceCode);
    var list = new List<SensorRecord>();
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
      list.Add(ReadRow(reader));
    }
    return list;
  }

  // 修改一条，返回受影响行数
  public int Update(long id, double temp, int hum)
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "UPDATE SensorRecord SET Temperature = @temp, Humidity = @hum ,RecordedAt = @time WHERE Id = @id;";
    cmd.Parameters.AddWithValue("@temp", temp);
    cmd.Parameters.AddWithValue("@hum", hum);
    cmd.Parameters.AddWithValue("@id", id);
    cmd.Parameters.AddWithValue("@time", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
    return cmd.ExecuteNonQuery();
  }

    // D：删除一条，返回受影响行数
  public int Delete(long id)
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "DELETE FROM SensorRecord WHERE Id = @id;";
    cmd.Parameters.AddWithValue("@id", id);
    return cmd.ExecuteNonQuery();
  }

  // 事务：批量写入，全部成功或全部回滚
  public void InsertBatch(List<SensorRecord> records)
  {
    using var conn = Open();
    using var tx =conn.BeginTransaction();
    try
    {
      foreach (var record in records)
      {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx; //开启事务
        cmd.CommandText = @"
        Insert into SensorRecord (DeviceCode, Temperature, Humidity, RecordedAt) values (@code, @temp, @hum, @time);
        ";
        cmd.Parameters.AddWithValue("@code", record.DeviceCode);
        cmd.Parameters.AddWithValue("@temp", record.Temperature);
        cmd.Parameters.AddWithValue("@hum", record.Humidity);
        cmd.Parameters.AddWithValue("@time", record.RecordedAt);
        cmd.ExecuteNonQuery();
      }
      tx.Commit(); //提交事务
    }
    catch (System.Exception ex)
    {
      tx.Rollback(); // 中途任何一条失败，整批撤销
      Console.WriteLine($"表 SensorRecord 批量插入失败：{ex.Message}");
      throw;
    } 
  }
  // 读取数据库值，转换为模型对象
  private static SensorRecord ReadRow(SqliteDataReader reader) => new()
  {
    Id = reader.GetInt64(0),
    DeviceCode = reader.GetString(1),
    Temperature = reader.GetDouble(2),
    Humidity = reader.GetInt32(3),
    RecordedAt = reader.GetString(4)
  };
}

class Program
{
  static void Main(string[] args)
  {
    var repo = new SensorRecordRepository("upc_repo.db");
    repo.InitTable();

    // C
    long id = repo.Insert(new SensorRecord {
        DeviceCode = "A01", Temperature = 61.5, Humidity = 50,
        RecordedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
    });
    Console.WriteLine($"[C] 插入成功，Id={id}");

    // R
    Console.WriteLine("[R] 全部记录:");
    foreach (var r in repo.GetAll())
      Console.WriteLine($"  {r.Id} | {r.DeviceCode} | {r.Temperature:F1}℃ | {r.Humidity}% | {r.RecordedAt}");
    
    int rowsAffected = repo.Update(id, 62.0, 55);
    Console.WriteLine($"[U] 更新成功，受影响行数={rowsAffected}");

    Console.WriteLine("更新成功后，全部记录:");
    foreach (var r in repo.GetAll())
      Console.WriteLine($"  {r.Id} | {r.DeviceCode} | {r.Temperature:F1}℃ | {r.Humidity}% | {r.RecordedAt}");

    // 事务成功
    var batchOk = new List<SensorRecord> {
      new() { DeviceCode = "B01", Temperature = 63.0, Humidity = 48, RecordedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
      new() { DeviceCode = "B01", Temperature = 64.0, Humidity = 49, RecordedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
    };
    repo.InsertBatch(batchOk);
    Console.WriteLine($"\n[事务成功] 当前总数 = {repo.GetAll().Count}");

    Console.WriteLine("事务成功后，全部记录:");
    foreach (var r in repo.GetAll())
      Console.WriteLine($"  {r.Id} | {r.DeviceCode} | {r.Temperature:F1}℃ | {r.Humidity}% | {r.RecordedAt}");
    
    // 事务回滚：第 2 条温度 999 触发 CHECK 约束
    var batchBad = new List<SensorRecord> {
      new() { DeviceCode = "C01", Temperature = 65.0, Humidity = 50, RecordedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") },
      new() { DeviceCode = "C01", Temperature = 999.0, Humidity = 50, RecordedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
    };
    try { repo.InsertBatch(batchBad); }
    catch (Exception ex) { Console.WriteLine($"[事务回滚] {ex.Message}"); }
    Console.WriteLine($"[事务回滚] 当前总数仍为 = {repo.GetAll().Count}（C01 一条都没进）");

    Console.WriteLine("事务失败后，全部记录，和失败之前进行对比:");
    foreach (var r in repo.GetAll())
      Console.WriteLine($"  {r.Id} | {r.DeviceCode} | {r.Temperature:F1}℃ | {r.Humidity}% | {r.RecordedAt}");
    
    int deleteRows = repo.Delete(id);
    Console.WriteLine($"[D] 删除成功，受影响行数={deleteRows}");
    Console.WriteLine("删除后，查询全部记录和删除之前进行对比:");
    foreach (var r in repo.GetAll())
      Console.WriteLine($"  {r.Id} | {r.DeviceCode} | {r.Temperature:F1}℃ | {r.Humidity}% | {r.RecordedAt}");
  }
}