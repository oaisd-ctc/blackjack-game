
Random rng = new Random();


int hand = 0;

void playBj()
{
    hand = DrawCard() + DrawCard();
    Console.WriteLine("Total: " + hand);

    if (hand == 21)
    {
        Console.WriteLine("Black Jack");
    }

    while (hand < 21 && bl("Do you want to hit or stand"))
    {
        hand = hand + DrawCard();
        Console.WriteLine("Total: " + hand);
    }

    if (hand > 21)
    {
        Console.WriteLine("You busted");
    }
    else
    {
        Console.WriteLine("You stand with " + hand);
    }
}

int DrawCard()
{
    int card = rng.Next(2, 15);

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
    if (card == 14)
    {
        Console.WriteLine("A");
        if (hand <= 10)
        {
            return 11;
        }
        else
        {
            return 1;
        }
    }

    Console.WriteLine(card);
    return card;
}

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

static void playGame(string[] args)
{
    string play;
    do
    {
       playBj();
        Console.WriteLine("Would you like to play again? (y/n)");
        play = Console.ReadLine();
    } while (play == "y" || play == "Y"); 
}




















 
}
