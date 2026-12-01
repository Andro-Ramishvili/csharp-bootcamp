/*
Acceptance criteria
BuildSchedule returns months only dates. each is calculated from firstDue: first is firstDue, 
second - firstDue + 1 months, and so on.
months <= 0 → empty array, without crash.
PrintSchedule divides total amount equally and rounds amount with 2 digits 
Last payment takes total lost amount during the divide by months to make total amount equal to principal amount.
Every amount is in decimal and never in double.
When array is empty PrintSchedule doesn't get crashed and prints message: "No payments found" or smthing like that..
Table format: # column 4 symbols (left), date 12 (left, yyyy-MM-dd), amount 10 (right, N2). 
ბოლოში Total ხაზი.

Example: PrintSchedule(BuildSchedule(new DateOnly(2026, 1, 31), 3), 1000m)

#   Due date        Amount
1   2026-01-31      333.33
2   2026-02-28      333.33
3   2026-03-31      333.34
    Total         1,000.00
*/

using System.Globalization;
CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;

DateOnly testToday = new DateOnly(2026, 1, 1);

// tests
Console.WriteLine("1) 31 Jan, 4 months");
PrintSchedule(BuildSchedule(new DateOnly(2026, 1, 31), 4, testToday), 1000m);

Console.WriteLine("2) leap year 2028");
PrintSchedule(BuildSchedule(new DateOnly(2028, 1, 30), 3, testToday), 1000m);

Console.WriteLine("3) anchor 28");
PrintSchedule(BuildSchedule(new DateOnly(2026, 1, 28), 3, testToday), 1000m);

Console.WriteLine("4) 12 months");
PrintSchedule(BuildSchedule(new DateOnly(2026, 1, 28), 12, testToday), 1000m);

Console.WriteLine("5) 1 month");
PrintSchedule(BuildSchedule(new DateOnly(2026, 1, 28), 1, testToday), 1000m);

Console.WriteLine("6) 0 months");
PrintSchedule(BuildSchedule(new DateOnly(2026, 1, 28), 0, testToday), 1000m);

Console.WriteLine("7) past date");
PrintSchedule(BuildSchedule(new DateOnly(2025, 1, 28), 12, testToday), 1000m);

Console.WriteLine("8) ==testtoday");
PrintSchedule(BuildSchedule(new DateOnly(2026, 1, 1), 12, testToday), 1000m);

Console.WriteLine("8) negative amount");
PrintSchedule(BuildSchedule(new DateOnly(2026, 1, 28), 12, testToday), -1000m);


static DateOnly[] BuildSchedule(DateOnly firstDue, int months, DateOnly today)
{
    if (months <= 0) return [];
    if(firstDue < today) return [];
    DateOnly[] schedule = new DateOnly[months];
    for (int i = 0; i < months; i++)
    {
        schedule[i] = firstDue.AddMonths(i);
    }

    return schedule; 

}



static void PrintSchedule(DateOnly[] dates, decimal principal)
{
    
    if (dates.Length == 0)
    {
         Console.WriteLine("No payments were found"); 
        return; 
    }
    if(principal <= 0)
    {
        Console.WriteLine("Principal amount must be positive."); 
        return; 
    }
    decimal dueAmount = Math.Round(principal / dates.Length, 2, MidpointRounding.ToEven);
    decimal lastDueAmount = principal - dueAmount * (dates.Length - 1);
    decimal total = 0;
    Console.WriteLine($"{"#",-4}{"Due date",-12}{"Amount",10}");
    for (int i = 0; i < dates.Length; i++)
    {
        if (i == dates.Length - 1) { dueAmount = lastDueAmount; }
        total += dueAmount;
        Console.WriteLine($"{i + 1,-4}{dates[i],-12:yyyy-MM-dd}{dueAmount,10:N2}");
    }
    if(total != principal)
    {
        Console.WriteLine($"ERROR: sum {total:N2} != principal {principal:N2}");
        return;
    }
    Console.WriteLine($"{"",-4}{"Total",-12}{total,10:N2}");
}
