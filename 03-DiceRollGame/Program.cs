using _03_DiceRollGame.Game;
using _03_DiceRollGame.Game.Enums;

var random = new Random();
var dice = new Dice(random);
var guessingGame = new GuessingGame(dice);

GameResult gameResult = guessingGame.Play();
GuessingGame.PrintResult(gameResult);
Console.WriteLine("Hello, barmga72@gmail.com");
Console.WriteLine("secondMessage");

Console.ReadKey();