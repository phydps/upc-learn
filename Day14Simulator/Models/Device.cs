namespace Day14Simulator.Models
{
  public class Device
  {
    public int Id { get; set; }
    public required string Name { get; set; }
    public double Temperature { get; set; }
    public double Pressure { get; set; }
    public string Status { get; set; } = "Running";
    public DateTime LastUpdate { get; set; }
  }
  public class HistoryRecord
  {
    public DateTime Time { get; set; }
    public int DeviceId { get; set; }
    public string DeviceName { get; set; } = "";
    public double Temperature { get; set; }
    public double Pressure { get; set; }
    public string Alarm { get; set; } = "";

  }
}