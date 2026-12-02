Console.WriteLine("Hello!");
Console.WriteLine("Input the first number:");
var firstNumber = int.Parse(Console.ReadLine());

Console.WriteLine("Input the second number:");
var secondNumber = int.Parse(Console.ReadLine());

Console.WriteLine("What do you want to do with those numbers?");
Console.WriteLine("[A]dd numbers");
Console.WriteLine("[S]ubtract numbers");
Console.WriteLine("[M]ultiply numbers");

var userChoice = Console.ReadLine();
if(EqualsCaseInsensitive(userChoice, "A"))
{
    var sum = firstNumber + secondNumber;
    PrintFinalEquation(
        firstNumber, secondNumber, sum, "+");
}
else if (EqualsCaseInsensitive(userChoice, "S"))
{
    var difference = firstNumber - secondNumber;
    PrintFinalEquation(
        firstNumber, secondNumber, difference, "-");
}
else if (EqualsCaseInsensitive(userChoice, "M"))
{
    var multiplied = firstNumber * secondNumber;
    PrintFinalEquation(
        firstNumber, secondNumber, multiplied, "*");
}
else
{
    Console.WriteLine("Invalid choice!");
}

Console.WriteLine("Press any key to close.");
Console.ReadKey();

void PrintFinalEquation(
    int firstNumber, int secondNumber, int result, string @operator)
{
    Console.WriteLine(
        firstNumber + " " + @operator + " " + secondNumber + " = " + result);
}

bool EqualsCaseInsensitive(string left, string right)
{
    return left.ToUpper() == right.ToUpper();
}