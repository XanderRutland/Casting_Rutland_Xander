internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("I need a whole number.");
        
        int number = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine("Your favorite number is " + number);



        Console.WriteLine("Do you like food?    Type true or false");

        bool isTrue = Convert.ToBoolean(Console.ReadLine());

        

        Console.WriteLine("It is " + isTrue + " that you like food");
    }
}