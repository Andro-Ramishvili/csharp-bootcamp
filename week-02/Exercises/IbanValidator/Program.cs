/*
AC:
1. Each spaces must be removed
2. All the letters must be uppercase
3. If the result starts with "GE" and has length 22, method returns true and normilized Iban
4. For other different cases it returns false and "" as an Iban
5. MaskIban("GE29TB0000000000000001") → "GE29****0001"
*/


string?[] inputArrays = ["", "   ", null, "aa    220ddd   sa21  ", "GE5604835012345678009", 
"GB29TB0000000000000001", " ge 89TB04004 405320 13001", "GE840330000000000000001", "GE29TB0000000000000001", 
"GE29TB000000d0000sa001"];

Console.WriteLine($"{"Input",-30} {"Valid",-30} {"Masked",-30}");
foreach (string? testInput in inputArrays)
{
    string? maskedIban = "";
    if (testInput == null)
    {
        maskedIban = "null";
    }
    if (TryNormalizeIban(testInput, out string iban))
    {
        maskedIban = MaskIban(iban);
        Console.WriteLine($"{testInput,-30} {"True",-30} {maskedIban,-30}");
    }
    else
    {
        Console.WriteLine($"{testInput,-30} {"False",-30} {maskedIban,-30} out=[{iban}]");

        //Console.WriteLine($"{testInput, -30} {"False", -30} {maskedIban, -30}");
    }

}


static bool TryNormalizeIban(string? input, out string iban)
{
    // we are not taking format like " - " between numbers/letters
    input = input?.Replace(" ", "").ToUpperInvariant();
    iban = "";
    if (input?.Length == 22)
    {
        foreach(char c in input[6..])
        {
            if(!char.IsAsciiDigit(c)) return false;
        }

        if (char.IsAsciiDigit(input[2]) && char.IsAsciiDigit(input[3]) && char.IsAsciiLetterUpper(input[4]) && char.IsAsciiLetterUpper(input[5]))
        {
            string? firstChars = input[0..2];
            if (firstChars == "GE")
            {
                iban = input ?? "";
                return true;
            }

            return false;
        }

    }
    return false;

}



static string MaskIban(string iban)
{
    // for invalid Ibans return empty
    string maskedIban = "";
    if (TryNormalizeIban(iban, out string normilized))
    {
        maskedIban = $"{normilized[0..4]}****{normilized[^4..]}";
        return maskedIban;
    }

    return maskedIban;
}