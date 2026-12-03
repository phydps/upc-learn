using System;
using System.Globalization;      // CultureInfo：地区/语言格式信息（IValueConverter 签名要用）
using Avalonia.Data.Converters; // IValueConverter 接口
using Avalonia.Media;           // SolidColorBrush、Color：画刷与颜色

namespace UpcMonitor.Converters;

// ── 值转换器：绑定数据 → 显示数据 的"翻译官" ────────────────
// 场景：数据模型里 Status 只是字符串 "运行中"，
// 但 UI 上希望它变成带颜色的圆角标签。
// XAML 里写法（见 DeviceCard.axaml）：
//   Background="{Binding Status, Converter={StaticResource StatusToBrush}}"
// 绑定引擎会先调用本类的 Convert 方法，把字符串翻成画刷，再交给 Background。
//
// 用法三步：① 定义本类 ② 在 XAML 资源里注册 <converters:StatusToBrushConverter x:Key="..."/>
//          ③ 绑定时 Converter={StaticResource ...} 引用它。
public class StatusToBrushConverter : IValueConverter
{
  // ── 接口成员 ①：正向转换（数据 → 界面）────────────────────
  // 参数由绑定引擎传入，本例只需要 value（= 绑定源的 Status 字符串）；
  // targetType 要转成的目标类型、parameter 绑定附加参数、culture 地区信息——均未使用。
  //
  // ── switch 表达式（C# 8+）────────────────────────────────
  // 比传统 switch 语句更简洁：整个 switch 是"一个表达式"，结果直接 return。
  // 格式：值 switch { 匹配项 => 结果, ... , _ => 兜底 }
  //   "运行中" => ...  —— 常量模式：value 等于字符串就返回对应画刷
  //   _        => ...  —— 丢弃模式（discard）：所有情况都不匹配时的默认分支，相当于 default
  // 用 => 而不是 case+break，没有"贯穿"（fall-through）问题，也不用写 break。
  public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
      => value switch
      {
        "运行中" => new SolidColorBrush(Color.Parse("#16a34a")),   // 绿色
        "报警" => new SolidColorBrush(Color.Parse("#dc2626")),     // 红色
        "已停止" => new SolidColorBrush(Color.Parse("#64748b")),   // 灰蓝
        _ => new SolidColorBrush(Color.Parse("#94a3b8"))           // 未知状态兜底浅灰
        // Color.Parse("#RRGGBB")：把十六进制颜色字符串解析成 Color；
        // SolidColorBrush(color)：用纯色创建画刷（Brush 的子类）。
      };

  // ── 接口成员 ②：反向转换（界面 → 数据）────────────────────
  // 本项目只读展示，不需要反向写回，所以直接"抛出未实现异常"。
  // throw new NotImplementedException(); —— 抛异常的语法；写在 => 后面表示"一调用就抛"。
  // 若哪天要在编辑框里输入颜色名自动改 Status，才需要实现它。
  public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
      => throw new NotImplementedException();
}
