const int correctPin = 1234;

var attempts = 3;
var isAuthenticated = false;

while (attempts > 0)
{
    Console.Write("Enter PIN: ");

    var isNumber = int.TryParse(Console.ReadLine(), out int pin);
    if (isNumber && pin == correctPin)
    {
        isAuthenticated = true;
        break;
    }

    attempts--;
    Console.WriteLine($"Wrong PIN. Attempts left: {attempts}");
}

if (!isAuthenticated)
{
    Console.WriteLine("Access blocked.");
    return;
}

