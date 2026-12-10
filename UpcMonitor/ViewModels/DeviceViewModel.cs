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

namespace UpcMonitor.ViewModels;

public class DeviceViewModel : INotifyPropertyChanged
{
  public event PropertyChangedEventHandler? PropertyChanged;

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

  public ObservableCollection<Device> Devices { get; } = new()
    {
        new Device { Id = 1, Name = "A-01 注塑机", Temperature = 182.5, Pressure = 12.3, Status = "运行中" },
        new Device { Id = 2, Name = "A-02 机械臂", Temperature = 35.0,  Pressure = 8.5,  Status = "已停止" },
        new Device { Id = 3, Name = "B-01 检测台", Temperature = 215.8, Pressure = 13.1, Status = "报警" },
        new Device { Id = 4, Name = "B-02 包装机", Temperature = 68.2,  Pressure = 9.0,  Status = "运行中" },
    };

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

  // 采集控制
  private bool _isCollecting = false;
  private DispatcherTimer? _collectTimer;
  public string CollectButtonText => _isCollecting ? "⏸ 暂停采集" : "▶ 开始采集";
  public int AlarmCount => Devices.Count(d => d.Status == "报警");
  public RelayCommand ToggleCollectCommand { get; }


  public DeviceViewModel()
  {
    HeatUpCommand = new RelayCommand(() => Temperature += 5, () => Temperature < 100);
    CoolDownCommand = new RelayCommand(() => Temperature -= 5, () => Temperature > 0);
    StartCommand = new RelayCommand(() => Status = "运行中");
    StopCommand = new RelayCommand(() => Status = "已停止");
    ResetCommand = new RelayCommand(() => Status = "系统就绪");
    ToggleCollectCommand = new RelayCommand(ToggleCollect);
    StartChartSimulation();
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
    foreach (var device in Devices)
    {
      device.Temperature = Math.Round(60 + _rnd.NextDouble() * 160, 1);  // 60~220
      device.Pressure = Math.Round(5 + _rnd.NextDouble() * 10, 1);       // 5~15
      device.Status = device.Temperature > 200 ? "报警" : "运行中";      // ← Day14 的阈值
    }
    OnPropertyChanged(nameof(AlarmCount));
  }

  private void StartChartSimulation()
  {
    for (int i = 0; i < 20; i++)
    {
      TemperatureHistory.Add(60 + _rnd.Next(-10, 11));
      DetectorHistory.Add(95.0 + _rnd.Next(-8, 9));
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

    var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

    timer.Tick += (_, _) =>
    {
      TemperatureHistory.Add(60 + _rnd.Next(-10, 11));
      if (TemperatureHistory.Count > 30) TemperatureHistory.RemoveAt(0);

      DetectorHistory.Add(95.0 + _rnd.Next(-8, 9));
      if (DetectorHistory.Count > 30) DetectorHistory.RemoveAt(0);
    };
    timer.Start();
  }

  protected void OnPropertyChanged([CallerMemberName] string? name = null)
      => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
