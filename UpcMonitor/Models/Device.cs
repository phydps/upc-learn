namespace UpcMonitor.Models;

// ── 设备对象（Model 模型层）──────────────────────────────────
// 纯数据类，只放"属性"，不放任何业务逻辑——这种风格叫"贫血模型"，
// 在小型 MVVM 程序里很常见：数据放 Model，逻辑放 ViewModel。
//
// 三层职责回顾：
//   Model     → 描述"数据长什么样"（本文件）
//   ViewModel → 描述"数据怎么变化、能做什么操作"（ViewModels/DeviceViewModel.cs）
//   View      → 描述"数据怎么显示"（Views/*.axaml）
public class Device
{
  // ── 自动属性（auto-implemented property）────────────────────
  // { get; set; } 写法下，编译器会自动生成一个私有字段 + get/set 访问器，
  // 无需手写 private int _id; 这种配套代码。这是 C# 最常用的属性写法。
  //
  // 访问修饰符 public = 公开，任何地方都能读写。

  public int Id { get; set; }            // 设备编号（int 整数）

  // ── 属性默认值 ────────────────────────────────────────────
  // "= '';" 给属性一个初始值。项目开启了 <Nullable>enable</Nullable>（可空引用类型），
  // string 不写默认值会报"可能为 null"的警告。给默认值 "" 是最省事的合规做法。
  public string Name { get; set; } = ""; // 设备名称（string 文本）

  public double Temperature { get; set; } // 温度（double 双精度小数，用于计算）
  public double Pressure { get; set; }    // 压力（double）

  // 小知识：状态目前用 string 表示（"运行中"/"报警"/"已停止"）。
  // 更严谨的写法是用枚举 enum（如 DeviceStatus.Running），
  // 能避免拼写错误，Converters/StatusToBrushConverter.cs 里的 switch 也会更安全。
  public string Status { get; set; } = ""; // 运行状态
}
