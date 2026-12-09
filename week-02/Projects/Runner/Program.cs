

int[] denominations = [20, 10, 5, 1];
int passed = 0;
int total = 0;

total++; if (CheckThrows("#12 zero note", 87, [20, 0, 5],"ArgumentOutOfRangeException")) passed++;
total++; if (CheckThrows("#14 null", 87, null!,"ArgumentNullException")) passed++;
total++; if (CheckThrows("#13 ascending", 87, [1, 5, 10, 20],"ArgumentException")) passed++;
total++; if (CheckThrows("Empty array", 87, [], "ArgumentException")) passed++;
total++; if(CheckThrows("#16 negative denomination", 87, [20, -5, 1], "ArgumentOutOfRangeException")) passed++;
total++; if(CheckThrows("#17 same data in denomination", 87, [20, 20, 5], "ArgumentException" )) passed++;
total++; if(CheckThrows("#18 zero at last", 87, [20, 5, 0], "ArgumentOutOfRangeException")) passed++;

total++; if (Check("MaxValue with 50-GEL note", int.MaxValue, [50, 20, 10, 5, 1], true, 42_949_677)) passed++;
total++; if (Check("Max value note", int.MaxValue, [20, 10, 5, 1], true, 107374185)) passed++;
total++; if (Check("87 without 1-GEL note", 87, [20, 10, 5], false, 0)) passed++;
total++; if (Check("87 with 1-GEL note", 87, denominations, true, 7)) passed++;
total++; if (Check("87 second call (idempotency)", 87, denominations, true, 7)) passed++;
total++; if (Check("21 as an input", 21, denominations, true, 2)) passed++;
total++; if (Check("negative amount", -5, denominations, false, 0)) passed++;
total++; if (Check("0 as an input", 0, denominations, false, 0)) passed++;
total++; if (Check("1 as an input", 1, denominations, true, 1)) passed++;

Console.WriteLine($"Total passed: {passed}/{total}");

static bool Check(string name, int amount, int[] denominations, bool expectedOk, int expectedNotes)
{
    int sum = 0;
    try
    {
        bool isOk = TryDispense(amount, denominations, out int[] counts);
        foreach (int c in counts)
        {
            sum += c;
        }
        if (sum != expectedNotes || isOk != expectedOk)
        {
            Console.WriteLine($"{name}: FAIL {amount}: expected {expectedOk}/{expectedNotes}, got {isOk}/{sum}");
            return false;
        }
        Console.WriteLine($"{name}: PASS: {amount}");
        return true;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{name}: ERROR: {ex.GetType().Name}: {ex.Message}");

        return false;
    }


}

static bool CheckThrows(string name, int amount, int[] denominations, string expectedException)
{
    // try: TryDispense-ის გამოძახება
    //      თუ აქამდე მოვიდა → exception არ ისროლა → FAIL, return false
    // catch (Exception ex): ex.GetType().Name შეადარე expectedException-ს
    //      ემთხვევა → PASS, true
    //      არ ემთხვევა → FAIL (expected X, got Y), false
     
    try
    {
        TryDispense(amount, denominations, out int[] counts);
        Console.WriteLine($"{name}: FAIL. expected {expectedException}");
        return false;
    }
    catch (Exception ex)
    {
        if(ex.GetType().Name == expectedException)
        {
            Console.WriteLine($"{name}: PASS");
            return true;
        }
        Console.WriteLine($"{name}: FAIL. expected {expectedException}, got {ex.GetType().Name}");
        return false;
    }
}

/*
User story: როგორც ბანკომატის ოპერატორს, მინდა, რომ არასწორად დატვირთულმა კასეტამ ბანკომატი მაშინვე გააჩეროს და 
ჩუმად არასწორი თანხა არ გასცეს.

Acceptance criteria:

TryDispense-ის თავში guard clause-ებია:
denominations == null → ArgumentNullException
ცარიელი მასივი → ArgumentException
ნებისმიერი კუპიურა <= 0 → ArgumentOutOfRangeException
მასივი მკაცრად კლებადი არ არის → ArgumentException
amount < 1 ისევ return false-ს აბრუნებს (შენი პასუხი d).
Runner-ში არის CheckThrows(name, amount, denominations, expectedExceptionType). ის PASS-ს მაშინ ბეჭდავს, 
როცა სწორედ ამ ტიპის exception ისროლა, ხოლო FAIL-ს, როცა არაფერი ისროლა ან სხვა ტიპი ისროლა.
ძველი ტესტები ისევ მწვანეა, Total passed ბოლოს იბეჭდება.

*/


static bool TryDispense(int amount, int[] denominations, out int[] counts)
{
    ArgumentNullException.ThrowIfNull(denominations);

    if (denominations.Length == 0)
        throw new ArgumentException("Denominations must contain at least one banknote.", nameof(denominations));

    foreach (int banknote in denominations)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(banknote, nameof(denominations));
    }

    for (int i = 1; i < denominations.Length; i++)
    {
        if (denominations[i] >= denominations[i - 1])
            throw new ArgumentException("Denominations must be in strictly descending order.", nameof(denominations));
    }


    if (amount < 1)
    {
        counts = [];
        return false;
    }
    counts = new int[denominations.Length];

    for (int i = 0; i < denominations.Length; i++)
    {
        counts[i] = amount / denominations[i];
        amount %= denominations[i];
    }
    if (amount != 0)
    {
        counts = [];
        return false;
    }
    return true;

}



