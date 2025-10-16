// See https://aka.ms/new-console-template for more information

/*
 This file contains functions that return values, and have multiple parameters. Atfer testing out the functionality, complete the assignment at the bottom where you have to write your own function with multiple parameters. 
 */






Console.WriteLine("Please select an option:");
Console.WriteLine("1) Demo 1- Function with Parameters");
Console.WriteLine("2) Demo 2- Multiple Parameters- Factor Skipping");
Console.WriteLine("Press any other key to exit.");
Console.Write("Input your choice: :");
int userChoice = Convert.ToInt32(Console.ReadLine());
switch (userChoice)
{
    case 1:
    {
        int numberToCountTo = ObtainNumberFromUser("Please enter a number to count to:");
        CountToNumber(numberToCountTo);
        break;
    }
    case 2:
    {
        int multipleParametersNumber = ObtainNumberFromUser("Please enter a number to count to:");
        int factorToSkip = ObtainNumberFromUser("Please enter a factor to skip:");
        MultipleParametersExample(multipleParametersNumber,factorToSkip); 
        break;
    }
    default:
    {
        //Do Nothing.
        break;
    }
}






//





void CountToNumber(int numberToCountTo)
{
    if (numberToCountTo < 1)
        return;
    for (int currentNumber = 0; currentNumber <= numberToCountTo; currentNumber++)
    {
        Console.WriteLine(currentNumber);
    }
}

void MultipleParametersExample(int numberToCountTo, int factorToSkip)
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





// To Do: Write a function that has more than one parameter - this can be anything you like. An example would be taking 
// a word from the user and printing it back out ignoring certain letters. Add this as an option to the switch statement.   