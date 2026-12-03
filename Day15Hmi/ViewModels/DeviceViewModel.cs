using System.Collections.Specialized;
using System.Security.AccessControl;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Day15Hmi.Models;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using Avalonia.Threading;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System;
using System.Linq;

namespace Day15Hmi.ViewModels;

public class DeviceViewModel : INotifyPropertyChanged
{
  public event PropertyChangedEventHandler? PropertyChanged;

  private readonly Device _device = new Device
  {
    Id = 1,
    Name = "A-01 注塑机",
    Temperature = 25.0,
    Pressure = 8.5,
    Status = "已停止"
  };
  private readonly Random _rnd = new();
  // 观察数据变化（温度）
  public ObservableCollection<double> TemperatureHistoryOne { get; } = new();
  public ObservableCollection<double> TemperatureHistoryTwo { get; } = new();

  // 单台设备温度对比变化
  public ISeries[] Series { get; private set; } = Array.Empty<ISeries>();

  // 多台设备温度对比变化
  public ISeries[] MultiSeries { get; set; } = Array.Empty<ISeries>();
  // 设备状态分布饼图
  public ISeries[] PieSeries { get; set; } = Array.Empty<ISeries>();

  private void StartChartSimulation()
  {
    for (int i = 0; i < 20; i++)
    {
      TemperatureHistoryOne.Add(70 + _rnd.Next(-10, 11)); 
      TemperatureHistoryTwo.Add(80 + _rnd.Next(-8, 9)); 
    }
    // TabItem“实时曲线”tab数据 
    Series = new ISeries[]
    {
        new LineSeries<double>
        {
            Values = TemperatureHistoryOne,
            Fill = null,
            Stroke = new SolidColorPaint(SKColors.CornflowerBlue, 3),
            GeometrySize = 6,
            Name = "温度"
        }
    };
    // 两条折线：注塑机 vs 检测台（tab“图表进阶”）
    MultiSeries = new ISeries[]
    {
      new LineSeries<double>
      {
        Name = "A-01 注塑机",
        Values = TemperatureHistoryOne,
        Fill = null,
        Stroke = new SolidColorPaint(SKColors.CornflowerBlue, 3),
        GeometrySize = 4
      },
      new LineSeries<double>
      {
        Name = "B-01 检测台",
        Values = TemperatureHistoryTwo,
        Fill = null,
        Stroke = new SolidColorPaint(SKColors.OrangeRed, 3),
        GeometrySize = 4
      }
    };

    // 状态饼图：运行 2 / 报警 1 / 停止 1
    PieSeries = new ISeries[]
    {
      new PieSeries<double> { Name = "运行中", Values = new double[] { 2 }, Fill = new SolidColorPaint(SKColors.MediumSeaGreen) },
      new PieSeries<double> { Name = "报警",   Values = new double[] { 1 }, Fill = new SolidColorPaint(SKColors.IndianRed) },
      new PieSeries<double> { Name = "已停止", Values = new double[] { 1 }, Fill = new SolidColorPaint(SKColors.SlateGray) }
    };

    var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
    timer.Tick += (_, _) =>
    {
      TemperatureHistoryOne.Add(70 + _rnd.Next(-10, 11)); 
      if (TemperatureHistoryOne.Count > 30) TemperatureHistoryOne.RemoveAt(0);

      TemperatureHistoryTwo.Add(80 + _rnd.Next(-8, 9));
      if(TemperatureHistoryTwo.Count > 30) TemperatureHistoryTwo.RemoveAt(0);
    };
    timer.Start();
  }

  public ObservableCollection<Device> Devices { get; } = new()
  {
    new Device { Id = 1, Name = "A-01 注塑机", Temperature = 182.5, Pressure = 12.3, Status = "运行中" },
    new Device { Id = 2, Name = "A-02 机械臂", Temperature = 35.0,  Pressure = 8.5,  Status = "已停止" },
    new Device { Id = 3, Name = "B-01 检测台", Temperature = 215.8, Pressure = 13.1, Status = "报警" },
    new Device { Id = 4, Name = "B-02 包装机", Temperature = 68.2,  Pressure = 9.0,  Status = "运行中" },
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

  public string Greeting => "你好，数据绑定！这是从 DataContext 读出来的";

  public RelayCommand HeatUpCommand { get; }
  public RelayCommand CoolDownCommand { get; }
  public RelayCommand StartCommand { get; }
  public RelayCommand StopCommand { get; }

  public DeviceViewModel()
  {
    HeatUpCommand = new RelayCommand(() => Temperature += 5, () => Temperature < 100);
    CoolDownCommand = new RelayCommand(() => Temperature -= 5, () => Temperature > 0);
    StartCommand = new RelayCommand(() => Status = "运行中");
    StopCommand = new RelayCommand(() => Status = "已停止");
    StartChartSimulation();
  }

  protected void OnPropertyChanged([CallerMemberName] string? name = null)
      => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

}