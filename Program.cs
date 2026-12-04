



Random rng = new Random();


int hand = 0;
int handAces = 0;
int chips = 100;

void playBj()
{
    int bet = getBet();
    hand = 0;
    handAces = 0;
    hand = AddCard(hand, ref handAces);
    hand = AddCard(hand, ref handAces);
    Console.WriteLine("Total: " + hand);

    if (hand == 21)
    {
        Console.WriteLine("Black Jack");
    }

    while (hand < 21 && bl("Do you want to hit or stand"))
    {
        hand = AddCard(hand, ref handAces);
        Console.WriteLine("Total: " + hand);
    }

    if (hand > 21)
    {
        Console.WriteLine("You busted");
        chips = chips - bet;
    }
    else
    {
        Console.WriteLine("You stand with " + hand);

        int dealerTotal = dealer();
        if (dealerTotal > 21)
        {
            Console.WriteLine("Dealer busted, you win");
            chips = chips + bet;
        }
        else if (hand > dealerTotal)
        {
            Console.WriteLine("You win");
            chips = chips + bet;
        }
        else if (hand == dealerTotal)
        {
            Console.WriteLine("Push");
        }
        else
        {
            Console.WriteLine("Dealer wins");
            chips = chips - bet;
        }
    }

    Console.WriteLine("Chips: " + chips);
}

int getBet()
{
    while (true)
    {
        Console.WriteLine($"You have {chips} chips. How much do you bet?");
        if (int.TryParse(Console.ReadLine(), out int bet) && bet > 0 && bet <= chips)
        {
            return bet;
        }
        Console.WriteLine($"Enter a number from 1 to {chips}");
    }
}

// Adds a card to a hand. Aces count as 11, but drop to 1 if the hand would bust.
int AddCard(int total, ref int aces)
{
    int card = DrawCard();
    if (card == 11)
    {
        aces++;
    }
    total = total + card;
    while (total > 21 && aces > 0)
    {
        total = total - 10;
        aces--;
    }
    return total;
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
        return 11;
    }

    Console.WriteLine(card);
    return card;
}

bool bl(string HS)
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

int dealer()
{
    int dealerHand = 0;
    int dealerAces = 0;
    dealerHand = AddCard(dealerHand, ref dealerAces);
    dealerHand = AddCard(dealerHand, ref dealerAces);
    Console.WriteLine("Dealer total: " + dealerHand);

    while (dealerHand < 17)
    {
        dealerHand = AddCard(dealerHand, ref dealerAces);
        Console.WriteLine("Dealer total: " + dealerHand);
    }

    return dealerHand;
}

void playGame()
{
    string play;
    do
    {
        playBj();
        if (chips <= 0)
        {
            Console.WriteLine("You're out of chips. Game over");
            break;
        }
        Console.WriteLine("Would you like to play again? (y/n)");
        play = Console.ReadLine();
    } while (play == "y" || play == "Y");
}
playGame();