namespace VariablesDemoCSharp_74;

class Program
{
    static void Main(string[] args)
    {
      //this is a comment
      
      //type - name - value
      //variable names are camelCase
      
      //word types

      char middleInitial = 'S';
      string myName = "Seth";
      
      //just declare a variable
      string word;
      
      //initialize a variable (once it's been created)
      word = "Hello";

      //word = "Hello World";
      
      //number types

      int year = 2026;

      double average = 98.67;

      decimal amount = 10000.56776m;
      
      //fact type

      bool passwordCorrect = false;
      
      //string interpolation

      string message = $"{word} it is the year {year}.";

      //Console.WriteLine(message);
      
      //prompt the user to get what you need from them
      
      Console.WriteLine("What is your name?");
      
      //take the input from the user and store it into a variable
      
      string userName = Console.ReadLine();
      
      //display the value back to the user
      
      Console.WriteLine($"Hello {userName}.");
    }
}
