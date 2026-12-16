# UpcMonitor — Modbus TCP 设备监控上位机

一个基于 .NET 10 + Avalonia 的工业设备监控 HMI，通过 Modbus TCP 与 PLC 从站实时通信，
实现设备数据采集、实时曲线、报警追溯与历史回放。

## 技术栈

| 层 | 技术 |
|---|---|
| 运行时 | .NET 10 (C# 12) |
| UI 框架 | Avalonia 11（跨平台，macOS / Windows / Linux） |
| MVVM | DataContext + INotifyPropertyChanged + ICommand |
| 图表 | LiveCharts2 (SkiaSharp) |
| 通信 | NModbus4 (Modbus TCP Master) |
| 数据 | System.Text.Json（配置驱动 + 持久化） |

## 核心功能

- **设备监控主界面**：深色工业风，左侧设备树、顶部状态栏、底部通信状态
- **实时数据采集**：通过 Modbus TCP 读取保持寄存器（功能码 03），每 2 秒刷新
- **实时曲线**：双序列温度趋势（LiveCharts2），滚动窗口 30 点
- **报警管理**：阈值判定（200℃），只在状态跃迁瞬间记录，避免刷屏，持久化到 `alarms.json`
- **历史回放**：采集数据存 `history.json`，跨重启回看历史曲线
- **配置驱动**：设备清单从 `devices.json` 读取，增删设备无需改代码
- **通信解耦**：`RegisterMap`（模拟）与 `ModbusService`（真实）可切换，上层零改动

## 架构

```
PLC 从站 (ModbusSim)
    ↓ Modbus TCP :5020
ModbusService (读保持寄存器)
    ↓
DeviceService (JSON 配置 + 寄存器映射 + 报警判定)
    ↓
DeviceViewModel (MVVM: 通知 + 命令)
    ↓
Views (MonitorWindow / DeviceCard / DeviceDetailWindow / HistoryWindow)
```

## 运行方式

```bash
# 1. 先启动 Modbus 从站模拟器（模拟 PLC）
cd ModbusSim && dotnet run

# 2. 再启动 HMI（另开终端）
cd UpcMonitor && dotnet run
```

> macOS 注意：`Program.cs` 中启用了 `OverlayPopups = true` 以规避 ComboBox 弹窗崩溃问题。

## 演示截图
![设备监控主界面](docs/home.png)
![历史曲线回放](docs/history.png)
![详情弹窗](docs/detail.png)
