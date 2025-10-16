// See https://aka.ms/new-console-template for more information

/*
 This file shows some basic usage of functions. After testing the functionality, implement some functionality to allow for multiple runs by a user. 
*/

Console.WriteLine("Please select an option:");
Console.WriteLine("1) Demo 1- Simple Function");
Console.WriteLine("2) Demo 2- Function with Parameters");
Console.WriteLine("Press any other key to exit.");
Console.Write("Input your choice: :");
int userChoice = Convert.ToInt32(Console.ReadLine());
switch (userChoice)
{
    case 1:
    {
        CountToTen();
        break;
    }
    case 2:
    {
        Console.Write("Please Enter a Number to Count To:");
         int numberToCount = Convert.ToInt32(Console.ReadLine());
         CountToNumber(numberToCount);
         break;
    }
    default:
    {
     //Do Nothing.
     break;
    }
}





//To Do - Add a loop to the user choice to prevent having to re-run the program multiple times. 











void CountToTen()
{
    for (int currentNumber = 0; currentNumber <= 10; currentNumber++)
    {
        Console.WriteLine(currentNumber);
    }
    
    
}


void CountToNumber(int numberToCountTo)
{
    for (int currentNumber = 0; currentNumber <= numberToCountTo; currentNumber++)
    {
        Console.WriteLine(currentNumber);
    }
}









