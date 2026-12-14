
using System.Globalization;


// TryGetStatement(string[] accounts, DateOnly[] operationDates, string[] operationTypes, string[] operationAccounts, decimal[] operationAmounts ) 
// --> AccountExists() --> check if transaction exists -- true: return values -- IncomeSum/OutcomeSum/Net -- false: return no transactions found
static bool TryGetStatement(string[] accounts, DateOnly[] operationDates, string[] operationTypes, string[] operationAccounts, decimal[] operationAmounts)
{
    if (AccountExists(Console.ReadLine(), accounts, out int IndexInt))
    {
        int transactionsCount = 0;
        decimal incomeSum = 0;
        decimal outcomeSum = 0;
        decimal totalSum = 0;
        Console.WriteLine("Transactions history: ");
        for (int i = 0; i < operationAccounts.Length; i++)
        {
            if (operationAccounts[i] == accounts[IndexInt])
            {
                Console.WriteLine($"date:{operationDates[i]}, type:{operationTypes[i]}, amount:{operationAmounts[i].ToString("+0.00;-0.00;0.00")}");
                if (operationAmounts[i] > 0)
                {
                    incomeSum += operationAmounts[i];
                }
                else
                {
                    outcomeSum += operationAmounts[i];
                }
                transactionsCount++;
            }
        }
        if (transactionsCount == 0)
        {
            Console.WriteLine("Transactions not found.");
            return false;
        }
        totalSum = incomeSum + outcomeSum;

        Console.WriteLine($"totalIncome: {incomeSum}, totalOutcome: {outcomeSum}, net:{totalSum}");
        return true;
    }

    return false;
}



// Transfer -- AccountExists for both accounts --> if indexInt1 = indexInt2 error --> readAmount() --> check if amount <= balance --> DateCanBeAdded() --> successfull transactions saved with date, type, account, amount
static bool TryTransfer(string[] accounts, decimal[] balances, DateOnly[] operationDates, string[] operationTypes, string[] operationAccounts, decimal[] operationAmounts)
{
    // check if first account exists
    Console.WriteLine("Enter sender account index:");
    string firstAccountIndex = (Console.ReadLine() ?? "").Trim();
    if (AccountExists(firstAccountIndex, accounts, out int firstIndexInt))
    {
        Console.WriteLine("Enter receiver account index:");
        string secondAccountIndex = (Console.ReadLine() ?? "").Trim();
        if (AccountExists(secondAccountIndex, accounts, out int secondIndexInt))
        {
            if (secondIndexInt == firstIndexInt)
            {
                Console.WriteLine("Transfer between same accounts is not allowed");
                return false;
            }

            decimal transferAmount = ReadAmount();
            if (transferAmount > balances[firstIndexInt])
            {
                Console.WriteLine("Insufficient balance.")
                return false;
            }
            if (TwoDatesCanBeAdded(operationDates, out int emptyIndex, out int emptyIndexSecond))
            {

                operationTypes[emptyIndex] = "Outcome";
                operationAccounts[emptyIndex] = accounts[firstIndexInt];
                operationAmounts[emptyIndex] = -transferAmount;
                balances[firstIndexInt] -= transferAmount;

                operationTypes[emptyIndexSecond] = "Income";
                operationAccounts[emptyIndexSecond] = accounts[secondIndexInt];
                operationAmounts[emptyIndexSecond] = transferAmount;
                balances[secondIndexInt] += transferAmount;


                return true;
            }
        }
        return false;
    }
    return false;
}

// widthraw -- AccountExists() --> readAmount() --> check if amount <= balance --> DateCanBeAdded() --> successfull transactions saved with date, type, account, amount
static bool TryWithdraw(string[] accounts, decimal[] balances, DateOnly[] operationDates, string[] operationTypes, string[] operationAccounts, decimal[] operationAmounts)
{
    // check if account exists
    Console.WriteLine("Enter account index:");
    if (AccountExists(Console.ReadLine(), accounts, out int indexInt))
    {
        // Enter amount
        decimal withdrawAmount = ReadAmount();
        if (withdrawAmount > balances[indexInt])
        {
            Console.WriteLine($"Insufficient balance. {balances[indexInt]} < {withdrawAmount}.");
            return false;
        }
        if (DateCanBeAdded(operationDates, out int emptyIndex))
        {
            operationTypes[emptyIndex] = "Withdraw";
            operationAccounts[emptyIndex] = accounts[indexInt];
            operationAmounts[emptyIndex] = -withdrawAmount;
            balances[indexInt] -= withdrawAmount;
            return true;
        }

    }

    return false;
}

// deposit -- readAmount() --> DateCanBeAdded() --> successfull transactions saved with date, type, account, amount
static bool TryDeposit(string[] accounts, decimal[] balances, DateOnly[] operationDates, string[] operationTypes, string[] operationAccounts, decimal[] operationAmounts)
{
    // check if account exists
    Console.WriteLine("Enter account index:");
    if (AccountExists(Console.ReadLine(), accounts, out int indexInt))
    {
        // enter amount
        decimal depositAmount = ReadAmount();

        // enter date
        if (DateCanBeAdded(operationDates, out int emptyIndex))
        {
            operationTypes[emptyIndex] = "Deposit";
            operationAccounts[emptyIndex] = accounts[indexInt];
            operationAmounts[emptyIndex] = depositAmount;
            balances[indexInt] += depositAmount;
            return true;
        }

    }

    return false;
}



// AddDate -- if arary is full return false -- if today < date return false --  if format is incorrect return false -- otherways true
static bool DateCanBeAdded(DateOnly[] operationDates, out int emptyIndex)
{
    emptyIndex = Array.IndexOf(operationDates, DateOnly.MinValue);

    if (emptyIndex == -1)
    {
        Console.WriteLine("Journal is full");
        return false;
    }

    DateOnly today = DateOnly.FromDateTime(DateTime.Today);
    while (true)
    {
        Console.Write("Enter the date: ");
        string? operationDate = Console.ReadLine();

        if (operationDate == "")
        {
            operationDates[emptyIndex] = today;
            return true;
        }
        if (!DateOnly.TryParseExact(operationDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly newDate))
        {
            Console.WriteLine("Date format is incorrect. Please use this format: dd.MM.yyyy");
            continue;
        }

        if (newDate > today || newDate < today.AddDays(-7)) // Assuming we don't allow future dates or dates older than 7 days
        {
            Console.WriteLine("Future dates are not allowed.");
            continue;
        }

        operationDates[emptyIndex] = newDate;
        return true;
    }

}

// AddDate -- check for transfer operation -- check for 2 empty slots
static bool TwoDatesCanBeAdded(DateOnly[] operationDates, out int emptyIndex, out int emptyIndexTwo)
{
    emptyIndex = Array.IndexOf(operationDates, DateOnly.MinValue);
    emptyIndexTwo = -1;
    if (emptyIndex == -1)
    {
        Console.WriteLine("Journal is full");
        return false;
    }
    emptyIndexTwo = Array.IndexOf(operationDates, DateOnly.MinValue, emptyIndex + 1);
    DateOnly today = DateOnly.FromDateTime(DateTime.Today);
    if (emptyIndexTwo == -1)
    {
        Console.WriteLine("Journal is full");
        return false;
    }
    while (true)
    {
        Console.Write("Enter the date: ");
        string? operationDate = Console.ReadLine();

        if (operationDate == "")
        {
            operationDates[emptyIndex] = today;
            operationDates[emptyIndexTwo] = today;
            return true;
        }
        if (!DateOnly.TryParseExact(operationDate, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateOnly newDate))
        {
            Console.WriteLine("Date format is incorrect. Please use this format: dd.MM.yyyy");
            continue;
        }

        if (newDate > today) 
        {
            Console.WriteLine("Future dates are not allowed.");
            continue;
        }

        if(newDate < today.AddDays(-7))
        {
            Console.WriteLine("Dates older than 7 days are not allowed.");
            continue;
        }

        operationDates[emptyIndex] = newDate;
        operationDates[emptyIndexTwo] = newDate;
        return true;
    }

}


// decimal, 0.01 <= amount <= 10 000, 
static decimal ReadAmount()
{
    NumberStyles style = NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign;
    while (true)
    {
        Console.Write("Enter amount: ");
        string amount = (Console.ReadLine() ?? "").Trim();
        if (!decimal.TryParse(amount, style, CultureInfo.InvariantCulture, out decimal amountDec) || amountDec.Scale > 2 || amountDec < 0.01m || amountDec > 10_000m)
        {
            Console.WriteLine("Invalid input. Enter an amount between 0.01 and 10,000.");
            continue;
        }


        return amountDec;
    }

}


static void PrintAccount(string? index, string[] accounts, string[] owner, decimal[] balances)
{
    if (AccountExists(index, accounts, out int indexInt))
    {
        Console.WriteLine($"Account number: {accounts[indexInt]} | Owner: {owner[indexInt]} | Balance: {balances[indexInt]:N2}");
    }
}

static bool AccountExists(string? index, string[] accounts, out int indexInt)
{
    if (int.TryParse(index, out indexInt))
    {
        indexInt--;
        if (indexInt < 0 || indexInt >= accounts.Length)
        {
            Console.WriteLine("Account doesn't exist.");
            return false;
        }
        return true;

    }
    Console.WriteLine("Wrong format");
    return false;
}

static bool IsValidOperation(string? option)
{

    return option == "1" || option == "2" || option == "3" || option == "4" || option == "5" || option == "0";
}


static void PrintMenu()
{
    Console.WriteLine($"Menu: {"1:Accounts",-15}{"2:Deposit",-15}{"3:Widthraw",-15}{"4:Transfer",-15}{"5:Statement",-15}{"0:Exit"}");
}






string? option;
string[] accounts = { "ACC-001", "ACC-002", "ACC-003" };
string[] owners = { "Andro", "Nino", "Murtazi" };
decimal[] balances = { 1500m, 800m, 0m };
DateOnly[] operationDates = new DateOnly[50];
string[] operationTypes = new string[50];
string[] operationAccounts = new string[50];
decimal[] operationAmounts = new decimal[50];

try
{
    do
    {
        PrintMenu();
        option = (Console.ReadLine() ?? "").Trim();
        if (IsValidOperation(option))
        {
            switch (option)
            {
                case "1":
                    Console.WriteLine("Enter the account index:");
                    PrintAccount((Console.ReadLine() ?? "").Trim(), accounts, owners, balances);
                    break;

                case "2":
                    TryDeposit(accounts, balances, operationDates, operationTypes, operationAccounts, operationAmounts);
                    break;
                case "3":
                    TryWithdraw(accounts, balances, operationDates, operationTypes, operationAccounts, operationAmounts);
                    break;
                case "4":
                    TryTransfer(accounts, balances, operationDates, operationTypes, operationAccounts, operationAmounts);
                    break;
                case "5":
                    TryGetStatement(accounts, operationDates, operationTypes, operationAccounts, operationAmounts);
                    break;
                case "0":
                    Console.WriteLine("Exit..");
                    break;
            }
        }
    } while (option != "0");

}
catch (IndexOutOfRangeException ex)
{
    // Runs if the specific exception occurs
    Console.WriteLine($"Invalid index: {ex.Message}");
}
catch (Exception ex)
{
    // Fallback for any other exception type
    Console.WriteLine($"Something went wrong: {ex.Message}");
}
finally
{
    // Optional: Always runs whether an exception occurred or not
    Console.WriteLine("Cleanup complete.");
}
