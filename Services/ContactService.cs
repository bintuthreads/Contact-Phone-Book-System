namespace Contact_Phone_Book_System.Services;
using System.Text.RegularExpressions;
using System.Linq;
using System.Collections.Generic;
using Contact_Phone_Book_System.Data;

public class ContactService
{
    private static Regex phoneRegex =
            new Regex(@"^\d{11}$"); // This Regex checks that the phone number contains exactly 11 digits.
// ^ means start, \d{11} means 11 numbers, and $ means end.
// It prevents letters, spaces, or numbers that are less or more than 11 digits.

        // Validate Phone
        public bool IsValidPhone(string phone)
        {
            return phoneRegex.IsMatch(phone);
        }

        // Validate Name
        public bool IsValidName(string name)
        {
            return !string.IsNullOrWhiteSpace(name);
        }
        
        // View All
        public Dictionary<string, string>
            ViewAll()
        {
            return DataStore.Contacts;
        }

        // Add Contact
        public bool AddContact(string phone, string name)
        {
            if (!IsValidPhone(phone) || !IsValidName(name))
                return false;
            if (DataStore.Contacts.ContainsKey(phone)) return false;
            DataStore.Contacts.Add(phone, name); return true;
        }

        // Update Contact
        public bool UpdateContact(string phone, string name)
        {
            if (!DataStore.Contacts.ContainsKey(phone)) return false;
            DataStore.Contacts[phone] = name; return true;
        }

        // Delete Contact
        public bool DeleteContact(string phone)
        {
            return DataStore.Contacts.Remove(phone);
        }

        // Search by Phone
        public string SearchByPhone(string phone)
        {
            return DataStore.Contacts.Where(c => c.Key == phone)
                .Select(c => c.Value).FirstOrDefault();
        }

        // Search by Name (Partial)
        public Dictionary<string, string> SearchByName(string name)
        {
            return DataStore.Contacts.Where(c => c.Value.ToLower()
                    .Contains(name.ToLower())).ToDictionary(c => c.Key,
                    c => c.Value);
        }

        // Sort by Phone
        public Dictionary<string, string> SortByPhone()
        {
            return DataStore.Contacts
                .OrderBy(c => c.Key)
                .ToDictionary(c => c.Key, c => c.Value);
        }

        // Sort by Name
        public Dictionary<string, string> SortByName()
        {
            return DataStore.Contacts.OrderBy(c => c.Value).ToDictionary
            (c => c.Key, c => c.Value);
        }

        // Count Summary
        public int CountContacts()
        {
            return DataStore.Contacts.Count();
        }

        // Data Projection (Names only)
        public List<string> GetAllNames()
        {
            return DataStore.Contacts.Select(c => c.Value).ToList();
        }

        // Area Code Check
        public bool AreaCodeExists(string code)
        {
            return DataStore.Contacts.Any(c => c.Key.StartsWith(code));
        }
    }
