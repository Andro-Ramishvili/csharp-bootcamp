/*
როგორც ფილიალის მენეჯერი, მინდა ვიცოდე, აქვს თუ არა ჯგუფში ორ ან მეტ თანამშრომელს დაბადების დღე ერთ დღეს, 
რათა საერთო მილოცვა დავგეგმო.

მეთოდები (static class Birthdays, საქაღალდე week-02/Birthdays):

csharp
static bool HasSharedBirthday(DateOnly[] birthdays)
static int CountSharedDays(DateOnly[] birthdays)  // რამდენ კალენდარულ დღეზე მოდის 2+ დაბადების დღე



✅ Acceptance Criteria
v1: HasSharedBirthday brute force-ით, ანუ ორი ჩადგმული ციკლით. Big-O კომენტარად დაწერე.
v2: CountSharedDays ერთი გავლით (O(n)), მხოლოდ მასივებით. List, Dictionary და HashSet ჯერ აკრძალულია (მე-5 კვირა) 🙂
დაბადების დღე დღე + თვე-ა. წელი არ ითვლება: 12.05.1995 და 12.05.2001 ერთი დღეა.
Main-ში 30 სატესტო თარიღი და ორივე მეთოდის შედეგი.


HasSharedBirthday:

null → guard clause (ArgumentNullException)
ორი ციკლი, შიდა j = i + 1-დან
თვე + დღე შეადარე. DateOnly-ს აქვს .Month და .Day property-ები
პირველივე დამთხვევაზე ადრეული return true. თუ ერთი წყვილი უკვე იპოვე, დანარჩენის შემოწმებას აზრი აღარ აქვს


*/

DateOnly[] noMatch = [new(1995, 5, 12), new(2001, 9, 3), new(1990, 1, 1)];
DateOnly[] twoPersonMatches = [new(2002, 11, 11), new(2009, 11, 11), new(1986, 7, 7), new(1999, 3, 7), new(1986, 7, 7)];
DateOnly[] oneEmployee = [new(2002, 10, 11)];
DateOnly[] firstAndLastDatesMatch = [new(2002, 11, 11), new(2009, 10, 11), new(1986, 2, 7), new(1999, 1, 7), new(1986, 11, 11)];


Console.WriteLine($"No match: {HasSharedBirthday(noMatch)} (expected False)");
// TODO week-03: null test (try/catch → expect ArgumentNullException)
Console.WriteLine($"Empty: {HasSharedBirthday([])} (expected False)");
Console.WriteLine($"match: {HasSharedBirthday(twoPersonMatches)} (expected True)");
Console.WriteLine($"One Employee match anyone: {HasSharedBirthday(oneEmployee)} (expected False)");
Console.WriteLine($"firstAndLastDatesMatch: {HasSharedBirthday(firstAndLastDatesMatch)} (expected True)");

static bool HasSharedBirthday(DateOnly[] birthdays)
{
    
    //null → guard clause (ArgumentNullException)
    if(birthdays is null)
    {
        throw new ArgumentNullException(nameof(birthdays));
    }

    //ორი ციკლი, შიდა j = i + 1-დან
    for(int i = 0; i < birthdays.Length; i++)
    {
        for(int j = i + 1; j < birthdays.Length; j++)
        {
            if(birthdays[i].Month == birthdays[j].Month && birthdays[i].Day == birthdays[j].Day)
            {
                return true;
            }
        }
        
    }

    return false;
}