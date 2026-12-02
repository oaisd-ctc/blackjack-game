Random rng = new Random();


int total = DrawCard() + DrawCard();
Console.WriteLine("Total: " + total);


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
