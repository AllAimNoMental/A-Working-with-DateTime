public class Program
{
    static void Main()
    {
        Console.WriteLine("Entered a date");
        DateTime input = DateTime.Parse(Console.ReadLine());
     

       

        DateTime currentDate = DateTime.Now;
        TimeSpan sustraction = currentDate - input;
        Console.WriteLine(sustraction.Days);


    }
}