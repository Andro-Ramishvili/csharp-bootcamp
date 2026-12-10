/*
User story: As a bank, I want to display card number with only last 4 digits visible, others masked by '*' symbol

AC:
- only last 4 digits remain unchanged
-length of result == length of input
-Length: 13–19 digits.
-format: input contains only digits, without spacea and slashes. Every other format is mistake
-null: card number comes from our db. null or incorrect format is mistake of our programmer.

*/


string[] inputArr = ["1234", "777", null!, "-122355899975421", "GE29NB0000000104917", "",
"4532015112830366", "4532015112830366991", "45320151128303667712", "4532 0151 1283 0366",
"400000123457", "4000001234562"];

foreach (string test in inputArr)
{
    try
    {
        Console.WriteLine(MaskCard(test));
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Input: '{test ?? "null"}' -> Threw {ex.GetType().Name}: {ex.Message}");
    }
}


static string MaskCard(string cardNumber)
{

    ArgumentException.ThrowIfNullOrEmpty(cardNumber);

    if (cardNumber.Length < 13 || cardNumber.Length > 19)
    {
        throw new ArgumentOutOfRangeException(nameof(cardNumber), "Card Number length must be between 13 - 19 digits");
    }

    if (!cardNumber.All(char.IsAsciiDigit))
    {
        throw new ArgumentException("Card Number must contain only digits", nameof(cardNumber));
    }

    string maskedCard = cardNumber[^4..].PadLeft(cardNumber.Length, '*');

    return maskedCard;


}