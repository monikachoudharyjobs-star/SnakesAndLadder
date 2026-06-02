public static class StringExtensions
{ 

  public static int WordCount(this string str)
  {
        if(string.IsNullOrWhiteSpace(str))
            return 0;

        return str.Length;
   }


}

class Program
{ 

    static void Main()
    {
        string str = "Vikash";
        int count = str.WordCount();
        Console.WriteLine(count);
    }

}
