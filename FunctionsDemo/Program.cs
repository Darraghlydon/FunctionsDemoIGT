// See https://aka.ms/new-console-template for more information



CountToTen();

Console.Write("Please enter a number to count to:");
int numberToCount = Convert.ToInt32(Console.ReadLine());
CountToNumber(numberToCount);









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