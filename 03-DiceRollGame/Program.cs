using _03_DiceRollGame.Game;
using _03_DiceRollGame.Game.Enums;

var random = new Random();
var dice = new Dice(random);
var guessingGame = new GuessingGame(dice);

GameResult gameResult = guessingGame.Play();
GuessingGame.PrintResult(gameResult);

const int CommitNumber = 2;
const string Name = "AbdelrahmanAhmed63";
const string Email = "barmga72@gmail.com";
const string MyRepository = "AbdelrahmanAhmed63";
const string RepositoryOwner = "aboelmaaty632004";

Console.WriteLine(
    $"""
    Name: {Name}
    Email: {Email}
    Repository Owner: {MyRepository}

    I will send a pull request to the repository owner {RepositoryOwner}.
    """);

Console.ReadKey();