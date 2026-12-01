Random slump = new Random();
int HemligtTal = slump.Next(1, 101);
int försök = 0;
int gissning = 0;

Console.WriteLine("Gissa talet mellan 1 och 100!");

while (gissning != HemligtTal)
{
    Console.Write("Din gissning: ");
    gissning = int.Parse(Console.ReadLine());
    försök++;

    if (gissning < HemligtTal)
    Console.WriteLine("För lågt!");
    else if (gissning > HemligtTal)
    Console.WriteLine("För högt!");
}

Console.WriteLine($"Rätt! Du klarade det på {försök} försök");
Console.ReadLine();