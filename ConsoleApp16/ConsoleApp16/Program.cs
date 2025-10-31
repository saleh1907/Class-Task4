namespace ConsoleApp16;

enum ColorType
{
   Red=1,
   Green,
   Blue,
   Yellow
}

public class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("eded daxil edin");
        int n;
        n = Convert.ToInt32(Console.ReadLine());
        if (n >= 1 && n <= 4)
        {
            ColorType reng = (ColorType) n ;
            Console.WriteLine(reng);
        }
        else
        {
            Console.WriteLine("duzgun daxil edin");

        }
       
    }
}
