using System;
namespace day1
{
  delegate void NumberChanger(int a);
  public class Function
  {
    private static int num;
    public static void AddNum(int a)
    {
      num += a;
      Console.WriteLine("Named Method: {0}", num);
    }
    public static void MultNum(int a)
    {
      num *= a;
      Console.WriteLine("Named Method: {0}", num);
    }
    public static int getNum()
    {
      return num;
    }
    // static void Main(string[] args)
    // {
    //   // 使用匿名函数创建委托实例
    //   NumberChanger nc = delegate(int input)
    //   {
    //     Console.WriteLine($"匿名函数传入的参数：{input}");
    //   };
    //   // 使用匿名方法调用委托
    //   nc(22);

    //   // 使用命名方法实例化委托
    //   nc = new NumberChanger(AddNum);
    //   nc(10);

    //   nc = new NumberChanger(MultNum);
    //   nc(5);
    // }
  }

  // 索引
  class IndexedNames
  {
    static public int size = 10;
    private string[] namelist = new string[size];
    public IndexedNames()
    {
      for(int i = 0;i<size;i++)
      {
        namelist[i] = "N. A.";
      }
    }
    public string this[int index]
    {
      get
      {
        string temp;
        if(index >=0 && index <= size -1)
        {
          temp = namelist[index];
        }
        else
        {
          temp = "";
        }
        return temp;
      }
      set
      {
        if(index >=0 && index <= size -1)
        {
          namelist[index] = value;
        }
      }
    }
    // 重载方法(根据传入value值，返回index)
    public int this[string val]
    {
      get
      {
        int index = 0;
        while(index < size)
        {
          if(namelist[index] == val)
          {
            return index;
          }
          index++;
        }
        return index;
      }
    }
    static void Main(string[] args)
    {
      IndexedNames list = new IndexedNames();
      list[0] = "Zara";
      list[1] = "Housetun";
      list[2] = "Davinder";
      list[3] = "Rubic";
      list[4] = "Asif";
      list[5] = "Python";
      list[6] = "Java";
      for(int i = 0;i<IndexedNames.size;i++)
      {
        Console.WriteLine($"{list[i]}");
      }
      // 使用带有string参数的第二个索引器
      Console.WriteLine($"Python对应的index位置：{list["Python"]}");

    }
  }
}