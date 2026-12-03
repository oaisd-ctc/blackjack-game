Random rng = new Random();


int hand = DrawCard() + DrawCard();
Console.WriteLine("Total: " + hand);


int DrawCard()
{
    
    int card = rng.Next(2, 14);

    if (card == 11)
    {
        Console.WriteLine("J");
        return 10;
    }
    if (card == 12)
    {
        Console.WriteLine("Q");
        return 10;
    }
    if (card == 13)
    {
        Console.WriteLine("K");
        return 10;
    }

    Console.WriteLine(card);
    return card;
}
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
