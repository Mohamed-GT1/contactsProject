using System;
using System.Diagnostics;
using Contacts_Business_Layer;


namespace contactsProject
{
    internal class Program
    {
        public static void PrintContactCard(Contact contact)
        {
            if (contact == null)
            {
                Console.WriteLine("contact not found");
                return;
            }
            Console.WriteLine($"the contactID : {contact.ContactID}");
            Console.WriteLine($"the first name : {contact.FirstName}");
            Console.WriteLine($"the last Name : {contact.LastName}");
            Console.WriteLine($"the phone : {contact.Phone}");
            Console.WriteLine($"the email : {contact.Email}");
            Console.WriteLine($"the address : {contact.Address}");
            Console.WriteLine($"the DateOfBirth: {contact.DateOfBirth}");
            Console.WriteLine($"the countryID : {contact.CountryID}");
            Console.WriteLine($"the imagePath : {contact.ImagePath}");
        }

        public static Contact ReadContactFromUser()
        {
            Contact contact = new Contact();

            Console.Write("enter firstname : ");
            contact.FirstName = Console.ReadLine();
            Console.Write("enter lastname : ");
            contact.LastName = Console.ReadLine();

            Console.Write("enter phone : ");
            contact.Phone = Console.ReadLine();

            Console.Write("enter email : ");
            contact.Email = Console.ReadLine();

            Console.Write("enter address : ");
            contact.Address = Console.ReadLine();

            Console.Write("enter DateOfBirth : ");
            DateTime d;
            if(DateTime.TryParse(Console.ReadLine(),out d))
            {
                contact.DateOfBirth = d;
            }
            else
            {
                contact.DateOfBirth = null;
            } 


            Console.Write("enter countryID : ");
            contact.CountryID = int.Parse(Console.ReadLine());

          

            Console.Write("enter imagePath : ");
            string ans = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(ans))
                contact.ImagePath = null;
            else 
                contact.ImagePath= ans;


            return contact;
        }
        static void Main(string[] args)
        {


            Contact contact = new Contact();
            contact.FirstName = "kareem";
            contact.LastName = "mostafa";
            contact.Phone = "018465222";
            contact.Email = "kareem@yahoo.com";
            contact.Address = "sa 089";
            contact.DateOfBirth = new DateTime(2003,3,12,5,12,55);
            contact.CountryID = 2;
            contact.ImagePath = null;


            //PrintContactCard(Contact.FindContact(2));


            if (Contact.AddContact(contact))
            {
                Console.WriteLine("sucess");
            }else
            {
                Console.WriteLine("failure");
            }

                PrintContactCard(contact);


        
                
        }
    }
}
