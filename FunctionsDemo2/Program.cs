// See https://aka.ms/new-console-template for more information

MultipleParametersExample(10,3);



int numberToCountTo = ObtainNumberFromUser("Please enter a number to count to:");
CountToNumber(numberToCountTo);




int multipleParametersNumber = ObtainNumberFromUser("Please enter a number to count to:");
int factorToSkip = ObtainNumberFromUser("Please enter a factor to skip:");

MultipleParametersExample(multipleParametersNumber,factorToSkip); 




void CountToNumber(int numberToCountTo)
{
    for (int currentNumber = 0; currentNumber <= numberToCountTo; currentNumber++)
    {
        Console.WriteLine(currentNumber);
    }
}

void MultipleParametersExample(int numberToCountTo, int factorToSkip)
{
    for (int currentNumber = 0; currentNumber <= numberToCountTo; currentNumber++)
    {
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