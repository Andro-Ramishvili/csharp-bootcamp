/*
Dispenser

User story: As a customer I want to receive cash from ATM with minimal quantity of banknotes

Acceptance criteria:

TryDispense(87, out counts) → true, counts = [4, 0, 1, 2] (20, 10, 5, 1)
Print such result: 20 GEL × 4. skip where 0 banknotes are returned
Finally print total amount of banknotes
For invalid amount → false,  counts gets empty (not null)

*/


int[] denominations = [20, 10, 5, 1]; 
if(TryDispense(87, denominations, out int[] counts))
{
    int total = 0;
    for(int i = 0; i < counts.Length; i++)
    {
        if(counts[i] == 0) continue;
        Console.WriteLine($"{denominations[i]} GEL X {counts[i]}");
        total += counts[i];
    }
    Console.WriteLine($"Total: {total} banknotes.");
}
else
{
    Console.WriteLine("Invalid amount.");
}

static bool TryDispense(int amount, int[] denominations, out int[] counts)
{
    if (amount < 1)
    {
        counts = [];
        return false;
    }
    counts = new int[denominations.Length];

    for(int i = 0; i < denominations.Length; i++)
    {
        counts[i] = amount / denominations[i];
        amount %= denominations[i];
    }
    return true;

}

