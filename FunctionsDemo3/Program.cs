// See https://aka.ms/new-console-template for more information



/*This file contains functions that demonstrate default values, and the use of the params keyword.  */



Console.WriteLine("Please select an option:");
Console.WriteLine("1) Demo 1- Function with Default Parameters");
Console.WriteLine("2) Demo 2- Params Demo- varied numbers");
Console.WriteLine("3) Demo 2- Params Demo- user input and Array");
Console.WriteLine("Press any other key to exit.");
Console.Write("Input your choice: :");
int userChoice = Convert.ToInt32(Console.ReadLine());
switch (userChoice)
{
    case 1:
    {
        int multipleParametersNumber = ObtainNumberFromUser("Please enter a number to count to:");
        MultipleParametersExample(multipleParametersNumber);
        break;
    }
    case 2:
    {
         AddNumbersUp(3, 5);
         AddNumbersUp(2, 5,9);
         AddNumbersUp(4, 8, 1,5);
        break;
    }
    case 3:
    { 
        int amountOfNumbersToAddUp = ObtainNumberFromUser("Please enter the amount of numbers to add up:");
        int[] numbersToAddUp = new int[amountOfNumbersToAddUp];
        for (int index = 0; index < amountOfNumbersToAddUp; index++)
        {
             numbersToAddUp[index] = ObtainNumberFromUser("Please enter a number to add:");
        }
        AddNumbersUp(numbersToAddUp);
        break;
    }
    default:
    {
        //Do Nothing.
        break;
    }
}



 void AddNumbersUp(params int[] numbersToAddUp)
 {
     int total = 0;
     foreach(int numberToAdd in numbersToAddUp)
     {
         total += numberToAdd;
     }
     Console.WriteLine("The total for the numbers is:"+total);
     
 }
 
//For this example, our default factor to skip will be 2. This means if you don't provide a factor to skip, the function will still run. 
void MultipleParametersExample(int numberToCountTo, int factorToSkip = 2)
{
    for (int currentNumber = 0; currentNumber <= numberToCountTo; currentNumber++)
    {//The percentage sign is used for obtaining the remainder or modulus of a division operation
        if(currentNumber%factorToSkip != 0)
            Console.WriteLine(currentNumber);
    }
}

int ObtainNumberFromUser(string promptText)
{
    Console.Write(promptText);
    int numberToCount = Convert.ToInt32(Console.ReadLine());
    return numberToCount;
}




