using System;
namespace day1
{
  // IO流读取
  public class ReadAndWriteIO
  {
    // static void Main(string[] args)
    // {
    //   FileStream fs = new FileStream("test.dat",FileMode.OpenOrCreate,FileAccess.ReadWrite);
    //   for(int i = 1 ;i <= 20;i++)
    //   {
    //     fs.WriteByte((byte)i);
    //   }
    //   fs.Position = 0;
    //   for(int i = 0 ;i <= 20;i++)
    //   {
    //     Console.WriteLine(fs.ReadByte());
    //   }
    //   fs.Close();

    // }
  }

  // 范型
  class MyGenericArray<T>
  {
    private T[] arr;
    public MyGenericArray(int size)
    {
      arr = new T[size + 1];
    }
    public T getItem(int index)
    {
      return arr[index];
    }
    public void setItem(int index,T value)
    {
      arr[index] = value;
    }
  }

  // 范型委托
  delegate T NumberChanger<T>(T n);
  class TestGeneric
  {
    // 范型委托
    static int num = 10;
    public static int AddNum(int i)
    {
      num += i;
      return num;
    }
    public static int MultNum(int i)
    {
      num *= i;
      return num;
    }
    public static int getNum()
    {
      return num;
    }

    // 范型方法
    static void Swap<T>(ref T lhs,ref T rhs)
    {
      T temp;
      temp = lhs;
      lhs = rhs;
      rhs = temp;
    }
    /*
    static void Main(string[] args)
    {
      // 范型委托
      NumberChanger<int> changer1 = new NumberChanger<int>(AddNum);
      NumberChanger<int> changer2 = new NumberChanger<int>(MultNum);
      //使用委托对象调用方法
      changer1(5);
      Console.WriteLine($"----------Current number is :{getNum()}---------");
      changer2(10);
      Console.WriteLine($"----------Current number is :{getNum()}---------");


      // 范型基础
      MyGenericArray<int> intArray = new MyGenericArray<int>(5);
      for(int i = 0 ;i < 5;i++)
      {
        intArray.setItem(i,i*5);
      }
      for(int i = 0 ;i < 5;i++)
      {
        Console.Write(intArray.getItem(i) + " ");
      }
      Console.WriteLine();

      MyGenericArray<char> charArray = new MyGenericArray<char>(5);
      for(int i = 0 ;i <5;i++)
      {
        charArray.setItem(i,(char)(i+97));
      }
      for(int i = 0 ;i <5;i++)
      {
        Console.Write(charArray.getItem(i) + " ");
      }
      Console.WriteLine();


      // 范型方法调用
      int a =10,b=20;
      char c='T',d='L';
      Console.WriteLine("Int value before calling swap:");
      Console.WriteLine($"a = {a}, b= {b}");
      Console.WriteLine("Char value before calling swap:");
      Console.WriteLine($"c = {c}, d = {d}");

      Swap<int>(ref a,ref b);
      Swap<char>(ref c,ref d);

      Console.WriteLine("Int value after calling swap:");
      Console.WriteLine($"a = {a}, b= {b}");
      Console.WriteLine("Char value after calling swap:");
      Console.WriteLine($"c = {c}, d = {d}");
    }
    
    */
  }
}