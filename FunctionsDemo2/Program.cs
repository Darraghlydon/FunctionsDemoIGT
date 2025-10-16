// See https://aka.ms/new-console-template for more information




int numberToCountTo = ObtainNumberFromUser("Please enter a number to count to:");
CountToNumber(numberToCountTo);




int multipleParametersNumber = ObtainNumberFromUser("Please enter a number to count to:");
int factorToSkip = ObtainNumberFromUser("Please enter a factor to skip:");

MultipleParametersExample(multipleParametersNumber,factorToSkip); 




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





// To Do: Write a function that has more than one parameter - this can be anything you like.  