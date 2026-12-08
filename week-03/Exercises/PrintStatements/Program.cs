using System.Globalization;
DateOnly today = DateOnly.FromDateTime(DateTime.Now);

DateOnly[] dates = [new(2026, 12, 1), new(2026, 12, 3), new(2026, 12, 5), new(2026, 12, 7), new(2026, 12, 31), new(2026, 12, 2), new(2026, 12, 4), new(2026, 12, 6)];
string[] descr = ["Salary", "Grocery store Nikora", "Netflix", "Transfer to Giorgi", "Future rent", "Card verification", "Payment for apartment rent December 2026", "Payment to Magti 22chr"];
decimal[] amounts = [2500.00m, -84.35m, -27.99m, -300m, -500m, 0m, -1200m, -15m];


/*
Acceptance criteria:

მეთოდი PrintStatement(dates, descr, amounts): სვეტები Date | Description | Amount, ერთმანეთის ქვეშ გასწორებული.
თარიღის ფორმატი: 01.12.2026. თანხა მარჯვნივაა გასწორებული, 2 ათწილადით და +/- ნიშნით.
ბოლოს ხაზი: Income, Expenses, Net.
თუ მასივები ცარიელია → No transactions (და არა ცარიელი ცხრილი).
გამოთვლა გამოყოფილია ბეჭდვისგან (დღევანდელი გაკვეთილი!): ჯამებს ცალკე მეთოდი ითვლის.

*/

PrintStatement(dates, descr, amounts, today);

static void PrintStatement(DateOnly[] dates, string[] descr, decimal[] amounts, DateOnly today)
{
    if (dates.Length != descr.Length || descr.Length != amounts.Length)
    {
        Console.WriteLine("Invalid data: arrays have different lengths");
        return;
    }
    if (amounts.Length == 0)
    {
        Console.WriteLine("No transactions");
        return;
    }
    const int DescrWidth = 22;
    const int DateWidth = 12;
    const int AmountWidth = 12;
    Console.Write($"{"Date",-DateWidth}|{"Description",-DescrWidth}|{"Amount",AmountWidth}\n");
    string divideLine = new string('-', DateWidth + DescrWidth + AmountWidth + 2);
    Console.WriteLine(divideLine);
    for (int i = 0; i < dates.Length; i++)
    {
        if (dates[i] > today)
        {
            continue;
        }
        string formatted = FormatAmount(amounts[i]);
        string shortDescr = descr[i];
        if (descr[i].Length > DescrWidth)
        {
            shortDescr = descr[i][..(DescrWidth - 3)].TrimEnd() + "...";
        }

        Console.Write($"{dates[i].ToString("dd.MM.yyyy"),-DateWidth}|{shortDescr,-DescrWidth}|{formatted,AmountWidth}\n");
    }
    Console.WriteLine(divideLine);
    CalculateTotals(dates, amounts, today, out decimal income, out decimal expenses);
    decimal net = expenses + income;
    string formattedIncome = FormatAmount(income);
    string formattedExpense = FormatAmount(expenses);
    string formattedNet = FormatAmount(net);
    Console.WriteLine($"{"Income",-DateWidth} {formattedIncome,AmountWidth+DescrWidth}");
    Console.WriteLine($"{"Expenses",-DateWidth} {formattedExpense,AmountWidth+DescrWidth}");
    Console.WriteLine($"{"Net",-DateWidth} {formattedNet,AmountWidth+DescrWidth}");

}

static void CalculateTotals(DateOnly[] dates, decimal[] amounts, DateOnly today,
                            out decimal income, out decimal expenses)
{
    income = 0;
    expenses = 0;
    for (int i = 0; i < dates.Length; i++)
    {
        if (dates[i] > today)
        {
            continue;
        }
        if (amounts[i] > 0)
        {
            income += amounts[i];
        }
        if (amounts[i] < 0)
        {
            expenses += amounts[i];
        }
    }

}

static string FormatAmount(decimal amount) =>
    amount.ToString("+#,##0.00;-#,##0.00;0.00", CultureInfo.InvariantCulture);


