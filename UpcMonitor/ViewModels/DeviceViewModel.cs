using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Avalonia.Threading;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using UpcMonitor.Models;
using System.Linq;
using UpcMonitor.Services;
using System.IO;
using System.Text.Json;
using System.Text.Encodings.Web;

namespace UpcMonitor.ViewModels;

public class DeviceViewModel : INotifyPropertyChanged
{
  public event PropertyChangedEventHandler? PropertyChanged;

  private readonly ModbusService _modbusService = new("127.0.0.1",5020);
  private readonly DeviceService _deviceService;
  private readonly AlarmService _alarmService = new();
  // private readonly DeviceService _deviceService = new();
  // private readonly DeviceService _deviceService = new(
  //   Path.Combine(AppContext.BaseDirectory, "Config", "device.json"));//读取配置文件
  
  //记录每台设备上一次的状态，用于检测“从正常到报警”的瞬间
  private readonly Dictionary<int,string> _lastStatus = new(); 
  private readonly Random _rnd = new();

  private readonly Device _device = new Device
  {
    Id = 1,
    Name = "A-01 注塑机",
    Temperature = 25.0,
    Pressure = 8.5,
    Status = "已停止"
  };

  public double Temperature
  {
    get => _device.Temperature;
    set
    {
      _device.Temperature = value;
      OnPropertyChanged();
      OnPropertyChanged(nameof(TemperatureText));
      HeatUpCommand.RaiseCanExecuteChanged();
      CoolDownCommand.RaiseCanExecuteChanged();
    }
  }

  public string TemperatureText => $"{_device.Temperature:F1} ℃";

  public string Status
  {
    get => _device.Status;
    set { _device.Status = value; OnPropertyChanged(); }
  }

  public ObservableCollection<Device> Devices => _deviceService.Devices;
  public ObservableCollection<AlarmRecord> AlarmLogs { get; } = new();//警报记录日志
  public ObservableCollection<double> TemperatureHistory { get; } = new();
  public ObservableCollection<double> DetectorHistory { get; } = new();
  public ISeries[] Series { get; set; } = Array.Empty<ISeries>();
  public ISeries[] MultiSeries { get; set; } = Array.Empty<ISeries>();
  public ISeries[] PieSeries { get; set; } = Array.Empty<ISeries>();

  public RelayCommand HeatUpCommand { get; }
  public RelayCommand CoolDownCommand { get; }
  public RelayCommand StartCommand { get; }
  public RelayCommand StopCommand { get; }
  public RelayCommand ResetCommand { get; }
  public RelayCommand ToggleCollectCommand { get; }

  // 采集控制
  private bool _isCollecting = false;
  private DispatcherTimer? _collectTimer;
  public string CollectButtonText => _isCollecting ? "⏸ 暂停采集" : "▶ 开始采集";
  public int AlarmCount => Devices.Count(d => d.Status == "报警");

  public DeviceViewModel()
  {
    _deviceService = new DeviceService(Path.Combine(AppContext.BaseDirectory, "Config", "device.json"), _modbusService);

    HeatUpCommand = new RelayCommand(() => Temperature += 5, () => Temperature < 100);
    CoolDownCommand = new RelayCommand(() => Temperature -= 5, () => Temperature > 0);
    StartCommand = new RelayCommand(() => Status = "运行中");
    StopCommand = new RelayCommand(() => Status = "已停止");
    ResetCommand = new RelayCommand(() => Status = "系统就绪");
    ToggleCollectCommand = new RelayCommand(ToggleCollect);
    InitCharts();
  }

  private void ToggleCollect()
  {
    _isCollecting = !_isCollecting;
    if(_isCollecting)
    {
      _collectTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
      _collectTimer.Tick += Collect_Tick;
      _collectTimer.Start();
      Status = "采集中";
    }
    else{
      _collectTimer?.Stop();
      Status = "已停止";
    }
    OnPropertyChanged(nameof(CollectButtonText));
  }

  private void Collect_Tick(object? sender, EventArgs e)
  {
    // Console.WriteLine($"tick {DateTime.Now:HH:mm:ss.fff}");
    _deviceService.Update();//采集交给Service
    foreach (var device in Devices)
    {
      device.Temperature = Math.Round(60 + _rnd.NextDouble() * 160, 1);  // 60~220
      device.Pressure = Math.Round(5 + _rnd.NextDouble() * 10, 1);       // 5~15
      device.Status = _alarmService.IsAlarm(device) ? "报警" : "运行中";      // ← Day14 的阈值
      // Console.WriteLine($"Devices[{device.Id}]: {device}");
      LogAlarmIfNew(device);//调用 报警日志记录方法
    }
    TemperatureHistory.Add(Devices[0].Temperature);       // 图表读真实设备数据
    if(TemperatureHistory.Count > 30) TemperatureHistory.RemoveAt(0); 
    DetectorHistory.Add(Devices[2].Temperature);   
    if(DetectorHistory.Count > 30) DetectorHistory.RemoveAt(0);
    OnPropertyChanged(nameof(AlarmCount));
  }

  private void InitCharts()
  {
    for (int i = 0; i < 20; i++)
    {
      _deviceService.Update();
      TemperatureHistory.Add(_deviceService.Devices[0].Temperature);
      DetectorHistory.Add(_deviceService.Devices[2].Temperature);  
    }

    Series = new ISeries[]
    {
      new LineSeries<double>
      {
        Name = "温度", Values = TemperatureHistory, Fill = null,
        Stroke = new SolidColorPaint(SKColors.CornflowerBlue, 3), GeometrySize = 6
      }
    };

    MultiSeries = new ISeries[]
    {
      new LineSeries<double>
      {
        Name = "A-01 注塑机", Values = TemperatureHistory, Fill = null,
        Stroke = new SolidColorPaint(SKColors.CornflowerBlue, 3), GeometrySize = 4
      },
      new LineSeries<double>
      {
        Name = "B-01 检测台", Values = DetectorHistory, Fill = null,
        Stroke = new SolidColorPaint(SKColors.OrangeRed, 3), GeometrySize = 4
      }
    };

    PieSeries = new ISeries[]
    {
      new PieSeries<double> { Name = "运行中", Values = new double[] { 2 }, Fill = new SolidColorPaint(SKColors.MediumSeaGreen) },
      new PieSeries<double> { Name = "报警",   Values = new double[] { 1 }, Fill = new SolidColorPaint(SKColors.IndianRed) },
      new PieSeries<double> { Name = "已停止", Values = new double[] { 1 }, Fill = new SolidColorPaint(SKColors.SlateGray) }
    };

    // 绘图合并到Collect_Tick
    // var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
    // timer.Tick += (_, _) =>
    // {
    //   TemperatureHistory.Add(60 + _rnd.Next(-10, 11));
    //   if (TemperatureHistory.Count > 30) TemperatureHistory.RemoveAt(0);
    //   DetectorHistory.Add(95.0 + _rnd.Next(-8, 9));
    //   if (DetectorHistory.Count > 30) DetectorHistory.RemoveAt(0);
    // };
    // timer.Start();
    
  }

  protected void OnPropertyChanged([CallerMemberName] string? name = null)
      => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
  
  //新建报警日志 
  private void LogAlarmIfNew(Device d)
  {
    _lastStatus.TryGetValue(d.Id, out string? prev);
    if(d.Status == "报警" && prev != "报警")
    {
      var record = new AlarmRecord
      {
        Time = DateTime.Now,
        DeviceName = d.Name,
        Temperature = d.Temperature
      };
      AlarmLogs.Insert(0,record);//记录日志在最前面
      if (AlarmLogs.Count > 50) AlarmLogs.RemoveAt(AlarmLogs.Count - 1);

      SaveAlarmLogs();//日志存盘
    }
    _lastStatus[d.Id] = d.Status;
  }
  private void SaveAlarmLogs()
  {
    try
    {
      var path = Path.Combine(AppContext.BaseDirectory,"Logs","alarms.json");
      Directory.CreateDirectory(Path.GetDirectoryName(path)!);
      File.WriteAllText(path,JsonSerializer.Serialize(AlarmLogs,new JsonSerializerOptions{WriteIndented = true, Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping}));
    }
    catch (Exception ex)
    {     
      Console.WriteLine($"保存报警日志失败：{ex.Message}");
    }
  }
}
