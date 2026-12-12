using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace UpcMonitor.Models;

public class Device: INotifyPropertyChanged
{
  public event PropertyChangedEventHandler? PropertyChanged;
  protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
  private int _id;
  public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }
  private string _name = "";
  public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
  private double _temperature;
  public double Temperature { get => _temperature; set { _temperature = value; OnPropertyChanged(); } }
  private double _pressure;
  public double Pressure { get => _pressure; set { _pressure = value; OnPropertyChanged(); } }
  private string _status = "";
  public string Status { get => _status; set { _status = value; OnPropertyChanged(); } }
  private string _line="";
  public string Line { get => _line; set { _line = value; OnPropertyChanged(); } }
}
