// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

var lines = await File.ReadAllLinesAsync("test.txt");

int start = 50;
int zeroesSeen = 0;
int zeroesCount = 0;
foreach (var line in lines)
{
    int direction = line[0] == 'L' ? -1 : 1;
    int distance = int.Parse(line[1..]);

    start += direction * distance;

    Console.WriteLine($"Direction: {direction}, Distance: {distance}, New Position: {start}");
    if (start < 0)
    {
        int toDecrease = start % 100 == 0 ? 1 : 0;
        Console.WriteLine($"toDecrease: {toDecrease}");
        int rounds = Math.Abs(start) / 100;
        start = start % 100;
        start += 100;
        zeroesSeen += rounds + (start == 0 ? 0 : 1) - toDecrease;
        Console.WriteLine($"rounds: {rounds}");
        Console.WriteLine($"zeroes seen: {zeroesSeen}");
    }

    if (start > 100)
    {
        int rounds = start / 100;
        start = start % 100;
        zeroesSeen += rounds + (start == 0 ? 0 : 1);
        Console.WriteLine($"rounds: {rounds}");
        Console.WriteLine($"zeroes seen: {zeroesSeen}");
    }

    if (start == 0)
    {
        zeroesCount++;
    }

}

Console.WriteLine($"Zeroes Count: {zeroesCount + zeroesSeen}");
