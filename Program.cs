if (hand == 21)
{
    Console.WriteLine("Black Jack");
}
else if (hand <= 20)
{
    while (bl("Do you want to hit or stand"))
    { }
    static bool bl(string HS)
    {
        while (true)
        {
            Console.WriteLine($"{HS} (h/s): ");
            switch (Console.ReadLine())
            {
                case "h":
                    return true;
                case "s":
                    return false;
                default:
                    Console.WriteLine("type h or s");
                    break;
            }
        }
    }
}
else
{
    Console.WriteLine("You busted");
}