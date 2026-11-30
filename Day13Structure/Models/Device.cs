namespace Day13Structure.Models;

public class Device
{
  public int Id { get; set; }
  public string Name { get; set; } = "";
  public bool IsOnline { get; set; }
  public string Status { get; set; } = "";
  public double Temperature { get; set; }
} 