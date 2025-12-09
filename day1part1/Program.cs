// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

var lines = await File.ReadAllLinesAsync("input.txt");

int start = 50;
int zeroesCount = 0;
foreach (var line in lines)
{
    int direction = line[0] == 'L' ? -1 : 1;
    int distance = int.Parse(line[1..]);
    Console.WriteLine($"{direction} {distance}");

    start += direction * distance;

    start %= 100;

    start = start < 0 ? start + 100 : start;

    if (start == 0)
    {
        zeroesCount++;
    }

    Console.WriteLine($"Start: {start}");
}

Console.WriteLine($"Zeroes Count: {zeroesCount}");
