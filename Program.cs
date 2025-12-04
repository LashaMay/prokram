// See https://aka.ms/new-console-template for more information
class Program
{
    static void Main(string[] args)
    {
        for(int i = 67; i < 68; i++){
            //this repeats the program once
        float[] numbers = new float[2];
        //the command creates a massive containing two numbers, numbers are entered by the user and the console reads them and puts them in this massive using console.readline command
        Console.WriteLine("enter the first number");
        numbers[0] = float.Parse(Console.ReadLine());
        Console.WriteLine("enter the second number");
        numbers[1] = float.Parse(Console.ReadLine());
        Console.WriteLine("now choose what action you want to be performed between those two numbers");
        Console.WriteLine("to sum them up, write + ");
        Console.WriteLine("to substract one from another, write '-' ");
        Console.WriteLine("to divide, write '/'");
        Console.WriteLine("to multiply, write '*' ");
        string answeris = "the answer is ";
        string function = Console.ReadLine();
//here using multiple if functions the program determines whether the user typed +, -, /, or *
        if( function == "*")
        {
            float c = numbers[0]*numbers[1]; 
            Console.WriteLine(answeris + c );
        }
        else
        {
            if(function== "+")
            {
                float c = numbers[0]+numbers[1];
                Console.WriteLine(answeris + c );
            }
            else
            {
                if(function == "-")
                {
                    float c = numbers[0]-numbers[1];
                    Console.WriteLine(answeris + c);
                }
                else
                {
                    if(function == "/")
                    {
                        
                        if(numbers[1] == 0)
                        {
                            Console.WriteLine("wrong input! cannot divide by zero");
                            //since we cannot divide by zero, we can use if functions to find out whether the second number is zero, and if it is instead of performing the task we can just make it so that the console writes "invalid function"
                        }
                        else
                        {
                            float c = numbers[0]/numbers[1];
                            Console.WriteLine(answeris + c);
                        }

                    }
                    else
                    {
                        Console.WriteLine("not a valid function, the program cannot work with that one yet");
                        
                    }
                }

            }
        }
        }
    }
}
