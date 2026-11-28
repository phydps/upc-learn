// Console.WriteLine("Hello, World!");
using System.ComponentModel;
using System;
using System.Reflection;
using System.Collections;
using System.Security.Cryptography.X509Certificates;
// See https://aka.ms/new-console-template for more information
// Console.WriteLine("Hello, World!");
// Console.WriteLine("Test");

class Rectangle
{
  // member variables
  double length;
  double width;
  public void Acceptdetails()
  {
    length = 4.5;
    width = 3.5;
  }
  public double GetArea()
  {
    return length * width;
  }
  public void Display()
  {
    Console.WriteLine("Length:{0}",length);
    Console.WriteLine("Width:{0}",width);
    Console.WriteLine("Area:{0}",GetArea());

  }
}

class ExecuteRectangle
{
  // static void Main(string[] args)
  // {
  //   Rectangle r = new Rectangle();
  //   r.Acceptdetails();
  //   r.Display();
  //   Console.ReadLine();
  // }
}
// 类型转换
// class StringConversion
// {
//   static void Main(string[] args)
//   {
//     int i = 1;
//     float f = 3.555f;
//     double d = 23434.23534535;
//     bool b = true;
//     int back = (int)d;
//     Console.WriteLine(i.ToString());
//     Console.WriteLine(f.ToString());
//     Console.WriteLine(d.ToString());
//     Console.WriteLine(b.ToString());
//     Console.WriteLine("type change:{0}",back);

//   }
// }

class TestInt
{
  // static void Main()
  // {
  //   int x = 7;
  //   int y = 6;
  //   int z= x / y;
  //   Console.WriteLine($"{x} / {y} = {z}");
  //   Console.WriteLine(sizeof(int));

  //   bool A = true;
  //   bool B = false;
  //   string C = A == B ? "0555555dd":"13434";
  //   Console.WriteLine("C最终值是：{0}",C);
  // } 
  void ShowInfo(){
    Console.WriteLine("message");
  }
  static int Encrypt(int number) => number   * 2 + 4;

  static int Decrypt(int number) => (number - 4) / 2;

  // static void Main()
  // {
  //   TestInt test = new TestInt();
  //   test.ShowInfo();

  //   int qq = 47928794;
  //   int result = Encrypt(qq);
  //   Console.WriteLine(result);
  //   Console.WriteLine(Decrypt(result));
  // }
}

public static class SwitchExample
{
  public enum Direction
  {
    Up,
    Down,
    Left,
    Right
  }

  public enum Orientation
  {
    North,
    South,
    West,
    East
  }

  public static Orientation ToOrientation(Direction direc) => direc switch
  {
    Direction.Up => Orientation.North,
    Direction.Down => Orientation.South,
    Direction.Left => Orientation.West,
    Direction.Right => Orientation.East,
    _ => throw new ArgumentOutOfRangeException(nameof(direc),$"Not expected direction value:{direc}"),
  };

  // public static void Main()
  // {
  //   var direction = Direction.Right;
  //   Console.WriteLine($"Map view direction is {direction}");
  //   Console.WriteLine($"Cardinal orientation is {ToOrientation(direction)}");

  // }
  // static void Main(string[] args)
  // {
  //   int day = 1;
  //   switch (day)
  //   {
  //     case 1:
  //       Console.WriteLine("今天星期一");
  //       break;
  //     case 2:
  //       Console.WriteLine("今天星期二");
  //       break;
  //     case 3:
  //       Console.WriteLine("今天星期三");
  //       break;
  //     case 4:
  //       Console.WriteLine("今天星期4⃣️");
  //       break;
  //     case 5:
  //       Console.WriteLine("今天星期五");
  //       break;
  //     case 6:
  //       Console.WriteLine("今天星期六");
  //       break;
  //     case 7:
  //       Console.WriteLine("今天星期天");
  //       break;
  //     default:
  //       Console.WriteLine("输入错误");
  //       break;
  //   }
  // }

  // static void Main(string[] args)
  // {
  //   while (true)
  //   {
  //     Console.WriteLine("请输入内容或按q推出");
  //     string input = Console.ReadLine();
  //     if(input == "q")
  //     {
  //       Console.WriteLine("程序结束");
  //       break;
  //     }
  //     else
  //     {
  //       Console.WriteLine($"您输入的是:{input}");
  //     }
  //   }
  // }

  // static void Main(string[] args)
  // {
  //   for(int i = 1;i<10;i++)
  //   {
  //     for(int j = 1;j<=i;j++)
  //     {
  //       Console.Write($"{j} * {i} = {j * i,-5}");
        
  //     }
  //     Console.WriteLine();
  //   }
  // }
  // static void Main(string[] args)
  // {
  //   Random rnd = new Random();
  //   int[] arr = new int[10];

  //   for (int i = 0; i < arr.Length; i++)
  //   {
  //       arr[i] = rnd.Next(100);   // Next(100) 返回 0~99
  //   }

  //   Console.WriteLine(string.Join(", ", arr));

  //   for(int i = 0;i<arr.Length - 1;i++)
  //   {
  //     for(int j = 0;j<arr.Length - 1 - i;j++)
  //     {
  //       if(arr[j]>arr[j + 1])
  //       {
  //         int tmp = arr[j];
  //         arr[j] = arr[j+1];
  //         arr[j+1] = tmp;
  //       }
  //     }
  //   }
  //   Console.WriteLine(string.Join(", ", arr));
  // }

}

class Person
{
  private int _age;
  public int Age
  { 
    get
    {
      return _age;
    }
    set
    {
      if(value > 150)
      {
        throw new ArgumentOutOfRangeException();
      }
      _age = value;
    }
  }
  public string Name { get; init; }
  
  public Person(int age,string name)
  {
    Age = age;
    Name = name;
  }

  public void ShowMySelf()
  {
    // Name = "ok";
    Console.WriteLine($"My name is {Name} ,and I am {Age} years old.");
  }
}


class Shape
{
  protected int width;
  protected int height;

  public void setWidth(int w)
  {
    this.width = w;
  }

  public void setHeight(int h)
  {
    this.height = h;
  }
}


class Rectangle2:Shape
{
  public int getArea()
  {
    return (width * height);
  }
}

interface IAniaml
{
  void Speak();
  void Eat();
}

abstract class Animal: IAniaml
{
  public string  Name { get; set; }
  public Animal(string name)
  {
    Name = name;
  }
  public void Eat()
  {
    Console.WriteLine($"{Name}在吃东西");
  }
  // 抽象方法，子类必须实现(子类使用override关键字)
  public abstract void Speak();
}

class Cat:Animal
{
  public Cat(string name):base(name)
  {
    
  }
  public override void Speak()
  {
    Console.WriteLine($"{Name} speak 老吴～～");
  }
}

class Dog:Animal
{
  public Dog(string name):base(name)
  {
    
  }
  public override void Speak()
  {
    Console.WriteLine($"{Name} speak woof～～");
  }
}


interface IPay
{
  void  Pay(decimal money);
}

class AliPay:IPay
{
  public void Pay(decimal money)
  {
    Console.WriteLine($"客户使用支付宝支付{money}元");
  } 
}
class WechatPay:IPay
{
  public void Pay(decimal money)
  {
    Console.WriteLine($"客户使用微信支付{money}元");
  } 
}

class Prograss
{
  static void BuyACar(IPay pay)
  {
   pay.Pay(10000000000); 
  }

  static void PrintAll(IEnumerable collection)
  {
    foreach(var item in collection)
    {
      Console.WriteLine(item);
    }
  }

// 结构体（关键词struct）
  struct Vertor3
  {
    private int x,y,z;
    public Vertor3(int x,int y,int z)
    {
      this.x=x;
      this.y=y;
      this.z=z;
    }
    public void Show()
    {
      Console.WriteLine($"{x}、{y}、{z}");
    }
  }

  // 多态(静态多态和动态多态)
  class Printdata
  {
    
  }

  // 委托
  public delegate int MyDelegate(int a);
  class TestDelegate
  {
    static int num = 10;
    public static int AddNum(int a)
    {
      Console.WriteLine("加法");
      return num + a;
    }
    public int MultNum(int a)
    {
      Console.WriteLine("乘法");
      return num * a;
    }
    public static int getNum()
    {
      return num;
    }
  }

  // static void Main()
  // {
  //   // 结构体
  //   // Vertor3 v3 = new Vertor3(1,2,3);
  //   // v3.Show();

  //   // 运算符重载
  //   // Box box1 = new Box(6,7,5);
  //   // Box box2 = new Box(12.0,13.0,10.0);
  //   // Box box3 = box1 + box2;
  //   // Console.WriteLine($"Box1的长宽高为：{box1.ToString()}");
  //   // Console.WriteLine($"Box2的长宽高为：{box2.ToString()}");
  //   // Console.WriteLine($"Box1的体积为：{box1.getVolume()}");
  //   // Console.WriteLine($"Box2的体积为：{box2.getVolume()}");

  //   // Console.WriteLine($"Box3的体积为：{box3.getVolume()}");
  //   // Console.WriteLine($"Box3的长宽高为：{box3.ToString()}");

  //   // if(box1 > box2)
  //   //   Console.WriteLine($"Box1 is greater than Box2");
  //   // else
  //   //   Console.WriteLine($"Box1 is not greater than Box2");

  //   // 委托
  //   // 创建委托实例

  //   MyDelegate del = TestDelegate.AddNum;
  //   TestDelegate test = new TestDelegate();
  //   // del(1);
  //   del += test.MultNum;

  //   del(5);
  //   Console.WriteLine("Value of Num: {0}", TestDelegate.getNum());

  //   // 接口使用
  //   // int[] arr = {1,2,3};
  //   // PrintAll(arr);
  //   // ArrayList arrList = new();
  //   // arrList.Add(0);
  //   // arrList.Add(1);
  //   // arrList.Add(30);
  //   // PrintAll(arrList);


  //   // IPay pay = new AliPay();
  //   // IPay pay2 = new WechatPay();
  //   // BuyACar(pay2);

  // //   Person p = new Person(18, "Jerry");
  // //   p.Age = 151;
  // //   // p.Name = "Koko";

  // //   p.ShowMySelf();


  //   // Rectangle2 Rec = new Rectangle2();
  //   // Rec.setHeight(20);
  //   // Rec.setWidth(30);
  //   // Console.WriteLine($"Rec 的面积是{Rec.getArea()}");

  //   // Animal cat = new Cat("Tom");
  //   // Animal dog = new Dog("Snopy");

  //   // cat.Speak();
  //   // cat.Eat();

  //   // dog.Speak();
  //   // dog.Eat();


  // }
}
// 委托
namespace StudentSpace
{
  class Student
  {
    public Student(int id, int score,double h)
    {
      Id = id;
      Score = score;
      Height = h;
    }
    public void Show()
    {
      Console.WriteLine($"学号：[{Id,2}] 成绩：{Score} 身高：{Height}");
    }

    public int Id { get; set; }
    public int Score { get; set; }
    public double Height { get; set; }
  }
  internal class Prograss
  {
    // 委托
    delegate bool NeedSwap(Student a,Student b);
    static void MySort(Student[] arr,NeedSwap compare)
    {
      for(int i = 0;i<arr.Length - 1;i++)
      {
        for(int j = 0;j<arr.Length - 1 - i;j++)
        {
          if(compare(arr[j],arr[j+1]))
          {
            Student temp = arr[j];
            arr[j] = arr[j + 1];
            arr[j + 1] = temp;
          }
        }
      }
    }
    static bool IdAsc(Student a, Student b)
    {
      return a.Id > b.Id;
    }
    static bool IdDesc(Student a, Student b)
    {
      return a.Id < b.Id;
    }
    static bool ScoreAsc(Student a, Student b)
    {
      return a.Score > b.Score;
    }
    static bool ScoreDesc(Student a, Student b)
    {
      return a.Score < b.Score;
    }
    
    static bool HeightAsc(Student a, Student b)
    {
      return a.Height > b.Height;
    }
    static bool HeightDesc(Student a, Student b)
    {
      return a.Height < b.Height;
    }
    /*
    static void Main(string[] args)
    {
      Student[] stus =
      {
        new (1,98,1.86),
        new (12,69,1.68),
        new (5,55,1.88),
        new (3,60,1.66),
        new (18,78,1.76),
        new (19,88,1.96),
        new (21,93,1.56),
        new (41,67,1.87),
        new (31,95,1.89),
        new (24,112,1.83)
      };
      MySort(stus,IdAsc);
      foreach(Student s in stus)
      {
        s.Show();
      }
    */
  }
}
// namespace DelegateAppl
// {
//   class PrintString
//   {
//     static FileStream? fs;
//     static StreamWriter? sw;
//     // 委托声明
//     public delegate void printString(string s);
//     public static void WriteToScreen(string str)
//     {
//       Console.WriteLine("To String is {0}",str);
//     }
//     // 该方法打印到文件
//     public static void WriteToFile(string s)
//     {
//       fs = new FileStream("/Users/hoyeepang/Downloads/study/c_study/dayOne/day1/message.txt",
//       FileMode.Append, FileAccess.Write);
//       sw = new StreamWriter(fs);
//       sw.WriteLine(s);
//       sw.Flush();
//       sw.Close();
//       fs.Close();
//     }
//     public static void sendString(printString ps)
//     {
//       ps("Hello World");
//     }
//     static void Main(string[] args)
//     {
//       printString ps1 = new printString(WriteToScreen);
//       printString ps2 = new printString(WriteToFile);
//       sendString(ps1);
//       sendString(ps2);
//     }
//   }
// }

// 事件
namespace ConsoleAppl
{
  class ProcessEventArgs: EventArgs
  {
    public int ProcessId { get; set; }
    public ProcessEventArgs(int processId)
    {
      ProcessId = processId;
    }
  }
  class ProcessManager
  {
    // public delegate void ProcessCreatedHandler(int processId);
    // // 事件
    // public event ProcessCreatedHandler ProcessCreated;
    public event EventHandler? ProcessCreated;
    public void CreateProcess(int processId)
    {
      Console.WriteLine($"[Manager]:{processId}");
      ProcessCreated?.Invoke(this,new ProcessEventArgs(processId));
    }
  }
  class ProcessMonitor
  {
    public void OnProcessMonitor(object sender, EventArgs e)
    {
      if(e is ProcessEventArgs arg)
      {
        Console.WriteLine($"[Monitor]:Process {arg.ProcessId} has been created.");
      }
    }
  }

  // class Program
  // {
  //   static void Main(string[] args)
  //   {
  //     ProcessManager manager = new ProcessManager();
  //     ProcessMonitor monitor = new ProcessMonitor();

  //     manager.ProcessCreated += monitor.OnProcessMonitor;

  //     manager.CreateProcess(1024);
  //   }
  // }
}

namespace BoilerEventAppl
{
  class Boiler
  {
    private int temp;
    private int pressure;
    public Boiler(int t,int p)
    {
      temp = t;
      pressure = p;
    }
    public int GetTemp()
    { return temp; }
    public int GetPressure()
    { return pressure; }
  }
  // 事件发布器
  class DelegateBoilerEvent
  {
    public delegate void BoilerLogHandler(string status);
    public event BoilerLogHandler? BoilerEventLog;
    public void LogProcess()
    {
      string remarks = "0. k";
      Boiler boil = new Boiler(100,12);
      int t  = boil.GetTemp();
      int p = boil.GetPressure();
      if(t > 150 || t< 80 || p>15 || p < 12)
      {
        remarks = "Need Maintenance";
      }
      OnBoilerEventLog("Logging Info:\n");
      OnBoilerEventLog("Temparature " + t + "\nPressure: " + p);
      OnBoilerEventLog("\nMessage: " + remarks);
    }
    protected void OnBoilerEventLog(string message)
      {
         if (BoilerEventLog != null)
         {
            BoilerEventLog(message);
         }
      }
  }


}