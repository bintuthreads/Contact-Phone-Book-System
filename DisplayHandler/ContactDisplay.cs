using System;
using Contact_Phone_Book_System.Services;

namespace Contact_Phone_Book_System.DisplayHandler;

public class ContactDisplay
{
    private static ContactService _contactService =
        new ContactService();

    public static void Display()
    {
        while (true)
        {
            Console.WriteLine("\n==== MENU ====");
            Console.WriteLine("1. View All Contacts");
            Console.WriteLine("2. Add Contact");
            Console.WriteLine("3. Update Contact");
            Console.WriteLine("4. Delete Contact");
            Console.WriteLine("5. Search Contact by Phone");
            Console.WriteLine("6. Search Contact by Name");
            Console.WriteLine("7. Sort Contacts (by Phone Number)");
            Console.WriteLine("8. Sort Contacts (by Name)");
            Console.WriteLine("9. Exit");

            Console.Write("Choose option: ");
            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    ViewAll();
                    break;
                case "2":
                    AddContact();
                    break;
                case "3":
                    UpdateContact();
                    break;
                case "4":
                    DeleteContact();
                    break;
                case "5":
                    SearchByPhone();
                    break;
                case "6":
                    SearchByName();
                    break;
                case "7":
                    SortByPhone();
                    break;
                case "8":
                    SortByName();
                    break;
                case "9":
                    return;
            }
        }
    }

    //CASE 1
    private static void ViewAll()
    {
        var contacts =
            _contactService.ViewAll();
        foreach (var c in contacts)
        {
            Console.WriteLine($"{c.Key} - {c.Value}");
        }
        Console.WriteLine($"Total Contacts: {_contactService.CountContacts()}");
    }

    //CASE 2
    private static void AddContact()
    {
        Console.Write("Enter Phone: ");
        var phone = Console.ReadLine();
        Console.Write("Enter Name: ");
        var name = Console.ReadLine();
        if (_contactService.AddContact(phone, name))
            Console.WriteLine("Successfully Added");
        else
            Console.WriteLine("Invalid Input");
    }

    //CASE 3
    private static void UpdateContact()
    {
        Console.Write("Enter Phone: ");
        var phone = Console.ReadLine();
        Console.Write("Enter New Name: ");
        var name = Console.ReadLine();
        if (_contactService.UpdateContact(phone, name))
            Console.WriteLine("Contact Updated");
        else
            Console.WriteLine("Not Found");
    }
    
    //CASE 4
    private static void DeleteContact()
    {
        Console.Write("Enter Phone: ");
        var phone = Console.ReadLine();
        if (_contactService.DeleteContact(phone))
            Console.WriteLine("Contact Deleted");
        else
            Console.WriteLine("Not Found");
    }
    
    //CASE 5
    private static void SearchByPhone()
    {
        Console.Write("Enter Phone: ");
        var phone = Console.ReadLine();
        var result = _contactService.SearchByPhone(phone);
        if (result != null)
            Console.WriteLine(result);
        else
            Console.WriteLine("Contact not found");
    }
    
    //CASE 6
    private static void SearchByName()
    {
        Console.Write("Enter Name: ");
        var name = Console.ReadLine();
        var results = _contactService.SearchByName(name);
        foreach (var c in results)
        {
            Console.WriteLine(
                $"{c.Key} - {c.Value}");
        }
    }
    
    //CASE 7
    private static void SortByPhone()
    {
        var contacts = _contactService.SortByPhone();
        foreach (var c in contacts)
        {
            Console.WriteLine(
                $"{c.Key} - {c.Value}");
        }
    }
    
    //CASE 8
    private static void SortByName()
    {
        var contacts = _contactService.SortByName();
        foreach (var c in contacts)
        {
            Console.WriteLine(
            $"{c.Key} - {c.Value}");
        }
    }
}