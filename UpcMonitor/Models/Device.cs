namespace UpcMonitor.Models;

public class Device
{
  public int Id { get; set; }

  public string Name { get; set; } = "";

  public double Temperature { get; set; }
  public double Pressure { get; set; }

  public string Status { get; set; } = "";
}
