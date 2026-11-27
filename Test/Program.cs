namespace Test;

internal static class Test
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Test1");
        int a = int.Parse(Console.ReadLine()!);
        Console.WriteLine(a % 2 == 0 ? "奇数" : "偶数");
        
        Console.WriteLine("\nTest2");
        int b = int.Parse(Console.ReadLine()!);
        Console.WriteLine(b >= 60 ? "及格" : "不及格");
        
        Console.WriteLine("\nTest3");
        int c = int.Parse(Console.ReadLine()!);
        Console.WriteLine(c % 4 == 0 && c % 100 != 0 || c % 400 == 0 ? "闰年" : "平年");
        
        Console.WriteLine("\nTest4");
        double d = int.Parse(Console.ReadLine()!);
        string output1 = d switch
        {
            < 18.5 => "偏瘦",
            < 24 => "正常",
            < 28 => "超重",
            _ => "肥胖"
        };
        Console.WriteLine(output1);
        
        Console.WriteLine("\nTest5");
        int e = int.Parse(Console.ReadLine()!);
        string output2 = e switch
        {
            1 => "星期一",
            2 => "星期二",
            3 => "星期三",
            4 => "星期四",
            5 => "星期五",
            6 => "星期六",
            7 => "星期日",
            _ => "输入无效"
        };
        Console.WriteLine(output2);
        
        Console.WriteLine("\nTest6");
        int n1 = int.Parse(Console.ReadLine()!);
        int n2 = int.Parse(Console.ReadLine()!);
        int n3 = int.Parse(Console.ReadLine()!);
        int[] sides = [n1, n2, n3];
        int max = sides.Max();
        int sum = sides.Sum();
        string output3;
        if (!(sum - max > max)) output3 = "无法构成三角形";
        else if (n1 == n2 && n2 == n3) output3 = "等边三角形";
        else if (n1 == n2 || n2 == n3 || n1 == n3) output3 = "等腰三角形";
        else output3 = "普通三角形";
        Console.WriteLine(output3);
    }
}