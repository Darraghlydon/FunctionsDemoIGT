// See https://aka.ms/new-console-template for more information



/*This file contains functions that demonstrate default values, and the use of the params keyword. */

 int multipleParametersNumber = ObtainNumberFromUser("Please enter a number to count to:");


 MultipleParametersExample(multipleParametersNumber); 

 
 //
 // int amountOfNumbersToAddUp = ObtainNumberFromUser("Please enter the amount of numbers to add up:");
 // List<int> numbersToAddUp = new List<int>();
 // for (int i = 0; i < amountOfNumbersToAddUp; i++)
 // {
 //     numbersToAddUp.Add(ObtainNumberFromUser("Please enter a number:"));
 // }







 int AddNumbersUp(params int[] numbersToAddUp)
 {
     int total = 0;
     foreach(int numberToAdd in numbersToAddUp)
     {
         total += numberToAdd;
     }
     return total;
 }
 
void CountToNumber(int numberToCountTo)
{
    if (numberToCountTo < 1)
        return;
    for (int currentNumber = 0; currentNumber <= numberToCountTo; currentNumber++)
    {
        Console.WriteLine(currentNumber);
    }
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




