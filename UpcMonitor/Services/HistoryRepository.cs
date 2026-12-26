// 历史记录sqlite存储仓库
// 主要函数：插入、查询、删除
using LiveChartsCore.VisualElements;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.Json;
using UpcMonitor.Models;

namespace UpcMonitor.Services;
public class HistoryRepository
{
  private readonly string _connStr;
  public HistoryRepository(string dbPath)
  {
    Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
    _connStr = $"Data Source={dbPath}";
    // 数据库初始化
    InitTable();
  }
  private SqliteConnection Open()
  {
    var conn = new SqliteConnection(_connStr);
    conn.Open();
    return conn;
  }
  private void InitTable()
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
      CREATE TABLE IF NOT EXISTS HISTORYDATA(
        ID INTEGER PRIMARY KEY AUTOINCREMENT,
        RecordedAt Text NOT NULL,
        A01 REAL NOT NULL,
        A02 REAL NOT NULL,
        B01 REAL NOT NULL,
        B02 REAL NOT NULL
      );
      CREATE TABLE IF NOT EXISTS AlarmData (
        Id INTEGER PRIMARY KEY AUTOINCREMENT,
        RecordedAt TEXT NOT NULL,
        DeviceName TEXT NOT NULL,
        Temperature REAL NOT NULL
      );";
    cmd.ExecuteNonQuery();
  }

  // 插入单条采集点记录
  public void Insert(HistoryPoint p)
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"INSERT INTO HISTORYDATA (RecordedAt, A01, A02, B01, B02) values (@time, @a01, @a02, @b01, @b02);";
    cmd.Parameters.AddWithValue("@time", p.Time.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture));
    cmd.Parameters.AddWithValue("@a01", p.A01);
    cmd.Parameters.AddWithValue("@a02", p.A02);
    cmd.Parameters.AddWithValue("@b01", p.B01);
    cmd.Parameters.AddWithValue("@b02", p.B02);
    cmd.ExecuteNonQuery();
  }

  // 批量插入（使用事务）
  public void InsertBatch(List<HistoryPoint> points)
  {
    using var conn = Open();
    using var tx = conn.BeginTransaction();// 开启事务

    try
    {
      foreach (var p in points)
      {
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"INSERT INTO HISTORYDATA (RecordedAt, A01, A02, B01, B02) values (@time, @a01, @a02, @b01, @b02);";
        cmd.Parameters.AddWithValue("@time", p.Time.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("@a01", p.A01);
        cmd.Parameters.AddWithValue("@a02", p.A02);
        cmd.Parameters.AddWithValue("@b01", p.B01);
        cmd.Parameters.AddWithValue("@b02", p.B02);
        cmd.ExecuteNonQuery();
      }
      tx.Commit();// 提交事务
    }
    catch
    {
      tx.Rollback();// 回滚事务
      throw;
    }
  }

  // R：读取最近 limit 条（按时间正序，供历史曲线直接绑定）
  public List<HistoryPoint> LoadRecent(int limit = 200)
  {
    var list = new List<HistoryPoint>();
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
      SELECT RecordedAt, A01, A02, B01, B02 FROM
        (SELECT Id, RecordedAt, A01, A02, B01, B02 FROM HistoryData ORDER BY Id DESC LIMIT @limit)
      ORDER BY Id ASC;";
    cmd.Parameters.AddWithValue("@limit", limit);
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
      list.Add(
        new HistoryPoint{
          Time = DateTime.ParseExact(reader.GetString(0),"yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture),
          A01 = reader.GetDouble(1),
          A02 = reader.GetDouble(2),
          B01 = reader.GetDouble(3),
          B02 = reader.GetDouble(4),
        }
      );
    }
    return list;
  }

  // R：按时间范围查询历史记录
  public List<HistoryPoint> QueryByRange(DateTime startTime, DateTime endTime)
  {
    var list = new List<HistoryPoint>();
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"
      SELECT RecordedAt, A01, A02, B01, B02 FROM HistoryData where RecordedAt >= @startTime and RecordedAt <= @endTime order by Id ASC;
    ";
    cmd.Parameters.AddWithValue("@startTime", startTime.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture));
    cmd.Parameters.AddWithValue("@endTime", endTime.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture));
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
    {
      list.Add(
        new HistoryPoint
        {
          Time = DateTime.ParseExact(reader.GetString(0),"yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture),
          A01 = reader.GetDouble(1),
          A02 = reader.GetDouble(2),
          B01 = reader.GetDouble(3),
          B02 = reader.GetDouble(4),
        }
      );
    }
    return list;
  }

  // 首次运行把旧 history.json 一次性迁移进库（事务）
  public void MigrateFromJson(string jsonPath, string dbPath)
  {
    if (Count() > 0 || !File.Exists(jsonPath)) return;
    var old = JsonSerializer.Deserialize<List<HistoryPoint>>(File.ReadAllText(jsonPath));
    if (old is null || old.Count == 0) return;
    InsertBatch(old);
    Console.WriteLine($"[迁移] 已从 history.json 导入 {old.Count} 条历史记录到 {Path.GetFileName(dbPath)}");
  }

    // 统计：总记录数 / 各设备平均温度
  public int Count()
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT COUNT(*) FROM HistoryData;";
    return Convert.ToInt32(cmd.ExecuteScalar());
  }

  public int CountHistory()
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT COUNT(*) FROM HistoryData;";
    return Convert.ToInt32(cmd.ExecuteScalar());
  }

  public void PrintStats()
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT AVG(A01), AVG(B01), MAX(A01) FROM HistoryData;";
    using var reader = cmd.ExecuteReader();
    if (reader.Read() && reader.GetValue(0) != DBNull.Value)
      Console.WriteLine($"[统计] 历史 {CountHistory()} 条 | A01 平均={reader.GetDouble(0):F1} 最高={reader.GetDouble(2):F1} | B01 平均={reader.GetDouble(1):F1} | 报警 {CountAlarms()} 条");
  }

  //报警记录
  public void InsertAlarm(AlarmRecord r)
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"INSERT INTO AlarmData (RecordedAt, DeviceName, Temperature) values (@time, @device, @temp);";
    cmd.Parameters.AddWithValue("@time", r.Time.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture));
    cmd.Parameters.AddWithValue("@device", r.DeviceName);
    cmd.Parameters.AddWithValue("@temp", r.Temperature);
    cmd.ExecuteNonQuery();
  }
  
  // 批量插入报警记录
  public void InsertAlarmsBatch(List<AlarmRecord> records)
  {
    using var conn = Open();
    using var tx = conn.BeginTransaction();
    try
    {
      foreach(var r in records)
      {
        using var cmd = conn.CreateCommand();
        cmd.Transaction = tx;
        cmd.CommandText =@"INSERT INTO AlarmData (RecordedAt, DeviceName, Temperature) VALUES (@time, @name, @temp);";
        cmd.Parameters.AddWithValue("@time", r.Time.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture));
        cmd.Parameters.AddWithValue("@name", r.DeviceName);
        cmd.Parameters.AddWithValue("@temp", r.Temperature);
        cmd.ExecuteNonQuery();
      }
      tx.Commit();
    }
    catch (System.Exception)
    {
      tx.Rollback();
      throw;
    }
  }

  // 加载前 limit 条报警记录
  public List<AlarmRecord> LoadAlarms(int limit=50)
  {
    var list = new List<AlarmRecord>();
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = @"SELECT RecordedAt, DeviceName, Temperature FROM AlarmData ORDER BY Id DESC LIMIT @limit;";
    cmd.Parameters.AddWithValue("@limit", limit);
    using var reader = cmd.ExecuteReader();
    while (reader.Read())
      list.Add(new AlarmRecord {
        Time = DateTime.ParseExact(reader.GetString(0), "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture),
        DeviceName = reader.GetString(1),
        Temperature = reader.GetDouble(2)
      });
    return list;
  }

  // 首次运行把旧 alarm.json 一次性迁移进库（事务）
  public void MigrateAlarmsFromJson(string jsonPath)
  {
    if (CountAlarms() > 0 || !File.Exists(jsonPath)) return;
    var old = JsonSerializer.Deserialize<List<AlarmRecord>>(File.ReadAllText(jsonPath));
    if (old is null || old.Count == 0) return;
    InsertAlarmsBatch(old);
    Console.WriteLine($"[迁移] 已从 alarms.json 导入 {old.Count} 条报警记录");
  }

  public int CountAlarms()
  {
    using var conn = Open();
    using var cmd = conn.CreateCommand();
    cmd.CommandText = "SELECT COUNT(*) FROM AlarmData;";
    return Convert.ToInt32(cmd.ExecuteScalar());
  }

}