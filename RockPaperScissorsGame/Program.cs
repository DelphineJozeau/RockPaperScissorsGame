//Rock Paper Scissors Game in C#

Random random = new Random();
bool playAgain = true;
String player;
String computer;

while (playAgain)
{
    player = "";
    computer = "";

    while (player != "ROCK" && player != "PAPER" && player != "SCISSORS")
    {
        Console.WriteLine("Enter ROCK, PAPER or SCISSORS: ");
        player = Console.ReadLine().ToUpper();

        Console.WriteLine(player);

    }


    Console.ReadKey();
}
