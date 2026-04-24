using System.Collections.Generic;

namespace Contact_Phone_Book_System.Data;

public static class DataStore
{
    public static Dictionary<string, string> Contacts =
        new Dictionary<string, string>()
        {
            { "08012345678", "Aisha Bello" },
            { "08051317787", "Gideon Jumah" },
            { "08123456789", "Isah Mariam" },
            { "08198765432", "David Musa" },
            { "07012345678", "Gidado Imran" },
            { "07087654321", "Paul Lawal" },
            { "09012345678", "Fatima Zahra" },
            { "09087654321", "Balogun Oyinda" },
            { "09123456789", "Zainab Ali" },
            { "09198765432", "Bolu Chibike" }
        };
}
