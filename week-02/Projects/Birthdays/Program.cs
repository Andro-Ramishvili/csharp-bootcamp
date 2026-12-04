
/*
--- Tests for HasSharedBirthday()
Console.WriteLine($"No match: {HasSharedBirthday(noMatch)} (expected False)");
// TODO week-03: null test (try/catch → expect ArgumentNullException)
Console.WriteLine($"Empty: {HasSharedBirthday([])} (expected False)");
Console.WriteLine($"match: {HasSharedBirthday(twoPersonMatches)} (expected True)");
Console.WriteLine($"One Employee match anyone: {HasSharedBirthday(oneEmployee)} (expected False)");
Console.WriteLine($"firstAndLastDatesMatch: {HasSharedBirthday(firstAndLastDatesMatch)} (expected True)");
*/


/*
-- Tests for ToDayIndex() --- 
Console.WriteLine($"01.01 → {ToDayIndex(new(2001, 1, 1))} (expected 0)");
Console.WriteLine($"02.29 → {ToDayIndex(new(2000, 2, 29))} (expected 59)");
Console.WriteLine($"2001.03.01 → {ToDayIndex(new(2001, 3, 1))} (expected 60)");
Console.WriteLine($"2000.03.01 → {ToDayIndex(new(2000, 3, 1))} (expected 60)");
Console.WriteLine($"05.12 → {ToDayIndex(new(2024, 5, 12))} (expected 132)");
Console.WriteLine($"12.31 → {ToDayIndex(new(2001, 12, 31))} (expected 365)");
*/

DateOnly[] noMatch = [new(1995, 5, 12), new(2001, 9, 3), new(1990, 1, 1)];
DateOnly[] twoPersonMatches = [new(2002, 11, 11), new(2009, 11, 11), new(1986, 7, 7), new(1999, 7, 7), new(1986, 7, 7)];
DateOnly[] oneEmployee = [new(2002, 10, 11)];
DateOnly[] firstAndLastDatesMatch = [new(2002, 11, 11), new(2009, 10, 11), new(1986, 2, 7), new(1999, 1, 7), new(1986, 11, 11)];
DateOnly[] threeSameDay = [new(year: 1990, month: 6, day: 15), new(year: 1995, month: 6, day: 15), new(year: 2000, month: 6, day: 15)];
DateOnly[] LeapFebToMarch = [new(year: 2000, month: 2, day: 29), new(year: 2001, month: 3, day: 1), new(year: 2000, month: 6, day: 15)];
DateOnly[] LastDayCheck = [new(year: 2000, month: 12, day: 31), new(year: 2001, month: 2, day: 1), new(year: 2000, month: 6, day: 15), new(year: 2002, month: 12, day: 31)];
DateOnly[] sameDateDifferentYear = [new(year: 2000, month: 3, day: 1), new(year: 2001, month: 3, day: 1), new(year: 2000, month: 6, day: 15), new(year: 2002, month: 12, day: 31)];


//--Tests for CountSharedDays ---
Console.WriteLine($"Empty: {CountSharedDays([])} (expected 0)");
Console.WriteLine($"match: {CountSharedDays(twoPersonMatches)} (expected 2)");
Console.WriteLine($"One Employee match anyone: {CountSharedDays(oneEmployee)} (expected 0)");
Console.WriteLine($"firstAndLastDatesMatch: {CountSharedDays(firstAndLastDatesMatch)} (expected 1)");
Console.WriteLine($"No Match: {CountSharedDays(noMatch)} (expected 0)");
Console.WriteLine($"Three same day: {CountSharedDays(threeSameDay)} (expected 1)");
Console.WriteLine($"29 Feb - 1 March: {CountSharedDays(LeapFebToMarch)} (expected 0)");
Console.WriteLine($"31 Dec Check: {CountSharedDays(LastDayCheck)} (expected 1, without outOfRangeException)");
Console.WriteLine($"Same dates in different years: {CountSharedDays(sameDateDifferentYear)} (expected 1)");

/*
HasSharedBirthday:

null → guard clause (ArgumentNullException)
two loops, inner: j = i + 1-დან
month + day compare. DateOnly has .Month and .Day properties.
First match causes early return true. If one couple is found, no need to check every left ones

*/

static bool HasSharedBirthday(DateOnly[] birthdays)
{

    //null → guard clause (ArgumentNullException)
    if (birthdays is null)
    {
        throw new ArgumentNullException(nameof(birthdays));
    }

    //ორი ციკლი, შიდა j = i + 1-დან
    for (int i = 0; i < birthdays.Length; i++)
    {
        for (int j = i + 1; j < birthdays.Length; j++)
        {
            if (birthdays[i].Month == birthdays[j].Month && birthdays[i].Day == birthdays[j].Day)
            {
                return true;
            }
        }

    }

    return false;
}


/*
CountSharedDays

structure:
1 - null guard + int[] counts = new int[366]; + daysInMonth array
2 - One loop for employees: find index and counts[index]++
3 - One loop for counts: count in array, where >= 2

O(n + 366) = O(n).

*/

// O(n): one pass over birthdays + one pass over 366 days
static int CountSharedDays(DateOnly[] birthdays)
{
    if (birthdays is null)
    {
        throw new ArgumentNullException(nameof(birthdays));
    }

    int countSharedDays = 0;
    int[] counts = new int[366];

    for (int i = 0; i < birthdays.Length; i++)
    {
        int index = ToDayIndex(birthdays[i]);
        counts[index]++;

    }


        for (int j = 0; j < counts.Length; j++)
        {
            if (counts[j] >= 2)
            {
                countSharedDays++;
            }
        }
    

    return countSharedDays;
}

static int ToDayIndex(DateOnly date)
{
    // Days in month array with 29 days in February
    int[] daysInMonth = [31, 29, 31, 30, 31, 30, 31, 31, 30, 31, 30, 31];
    int dayToIndex = 0;
    for (int i = 0; i < date.Month - 1; i++)
    {
        dayToIndex += daysInMonth[i];
    }
    dayToIndex += date.Day - 1;

    return dayToIndex;
}



