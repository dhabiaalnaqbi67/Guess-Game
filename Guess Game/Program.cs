var  rnd = new Random();

var number = rnd.NextInt64(1, 101);


do
{
    Console.WriteLine("Choose A Number Between 1 - 100:");
    var user_number = Int64.Parse(Console.ReadLine());
    if (user_number == number)
    {
        Console.WriteLine("!! YOU WIN !!");
        break;
    }
    else
    {
        Console.WriteLine("!! YOU LOSE !!");
    }
    if (user_number > number)
    {
        Console.WriteLine("!!THE NUMBER IS LOWER!!")
    }
    if
} while (true);

