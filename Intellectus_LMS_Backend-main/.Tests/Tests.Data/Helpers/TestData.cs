using Data.Entities;

namespace Tests.Data.Helpers;

public class TestData
{
    // ________________________________________________________________________________
    public static AppUser MakeTestUser() => new()
    {
        FirstName = "Slisk",
        LastName = "Lindqvist",
        Email = "slisk.lindqvist@querzion.com"
    };
    public static AppUser MakeTestUser(string firstName, string lastName, string email) => new()
    {
        FirstName = firstName,
        LastName = lastName,
        Email = email
    };
    public static AppUser MakeTestUser1() => MakeTestUser("Slisk", "Lindqvist", "slisk.lindqvist@querzion.com");
    public static AppUser MakeTestUser2() => MakeTestUser("Tilda", "Leonartsson", "tilda@domain.com");
    public static AppUser MakeTestUser3() => MakeTestUser("Liam", "Svensson Garcia", "liam@domain.com");
    public static AppUser MakeTestUser4() => MakeTestUser("Alexander", "Lahouel", "alex@domain.com");
}