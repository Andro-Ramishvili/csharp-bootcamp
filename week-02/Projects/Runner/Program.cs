

int[] denominations = [20, 10, 5, 1];
int passed = 0;

if (Check("Null denominations", 87, null!, false, 0)) passed++;
if (Check("MaxValue with 50-GEL note", int.MaxValue, [50, 20, 10, 5, 1], true, 42_949_677)) passed++;
if (Check("Max value note", int.MaxValue, [20, 10, 5, 1], true, 107374185)) passed++;
if (Check("87 without 1-GEL note", 87, [20, 10, 5], false, 0)) passed++;
if (Check("87 with 1-GEL note", 87, denominations, true, 7)) passed++;
if (Check("87 second call (idempotency)", 87, denominations, true, 7)) passed++;
if (Check("Empty array", 87, [], false, 0)) passed++;
if (Check("Denominations with ascending order", 87, [1, 5, 10, 20], true, 7)) passed++;
if (Check("Bad data in denominations", 87, [20, 10, 0, 1], true, 7)) passed++;
if (Check("21 as an input", 21, denominations, true, 2)) passed++;
if (Check("negative number note", -5, denominations, false, 0)) passed++;
if (Check("0 as an input", 0, denominations, false, 0)) passed++;
if (Check("1 as an input", 1, denominations, true, 1)) passed++;

Console.WriteLine($"Total passed: {passed}");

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
    catch (DivideByZeroException)
    {
        Console.WriteLine($"{name}: ERROR: ATM configuration error");
        return false;
    }
    catch (Exception ex)
    {
        Console.WriteLine($"{name}: ERROR: {ex.GetType().Name}: {ex.Message}");
        
        return false;
    }

    
}



static bool TryDispense(int amount, int[] denominations, out int[] counts)
{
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
