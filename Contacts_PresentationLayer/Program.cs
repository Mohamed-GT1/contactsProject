using System;
using System.Collections.Generic;
using System.Data;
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
        public static void testFindContactByID()
        {
            Contact contact = Contact.FindContact(1);

            if (contact == null)
            {
                Console.WriteLine("not found");
            }
            else
            {
                PrintContactCard(contact);
            }
        }

        public static void TestAddContact()
                {
                    Contact contact = new Contact();
                    contact.FirstName = "john";
                    contact.LastName = "doe";
                    contact.Phone = "33462282";
                    contact.Email = "john@yahoo.com";
                    contact.Address = "saint 089";
                    contact.DateOfBirth = new DateTime(1999, 1, 4, 5, 12, 55);
                    contact.CountryID = 2;
                    contact.ImagePath = null;


                    if (contact.AddContact())
                    {
                        Console.WriteLine("sucess");
                    }
                    else
                    {
                        Console.WriteLine("failure");
                    }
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

        static void testUpdateContact(int id)
        {
            Contact contact = Contact.FindContact(id);

            if (contact == null)
            {
                Console.WriteLine("contact not found");
            }
            else
            {
                contact.FirstName = "islam";
                contact.LastName = "yousef";
                contact.Phone = "010367454";
                contact.Email = "islam@yahoo.com";
                contact.Address = "tima 919";
                contact.DateOfBirth = new DateTime(1990, 10, 1, 12, 30, 55);
                contact.CountryID = 2;
                contact.ImagePath = null;

                if (contact.UpdateContact())
                 Console.WriteLine("sucess");
                else
                    Console.WriteLine("failure");

                PrintContactCard(contact);
            }
        }

        public static void TestDeleteContact(int id)
        {

            if (Contact.DeleteContact(id))
            {
                Console.WriteLine("success");
            }
            else
            {
                Console.WriteLine("failure");
            }
        }

        public static void TestPrintAllContacts()
        {
            DataTable dt = Contact.GetContactsList();

            if ( dt == null || dt.Rows.Count == 0 )
                Console.WriteLine("error");
                
            foreach(DataRow row in dt.Rows)
            {

                Console.WriteLine(row["contactid"] +" "+ row["firstname"] + " " + row["lastname"]);
            }
        }

        public static void TestDoesContactExists(int id)
        {
            if (Contact.DoesContactExists(id))
                Console.WriteLine("the contact exists");
            else
                Console.WriteLine("contact doesnt exists");
        }



        public static void PrintCountry(Country country)
        {
            Console.WriteLine($"country name : {country.CountryName}");
            Console.WriteLine($"country id : {country.CountryID}");
            Console.WriteLine($"country Code : {country.Code}");
            Console.WriteLine($"country PhoneCode : {country.PhoneCode}");
        }
        public static void TestAddCountry(string name,string Code,string PhoneCode)
        {
            Country country = new Country();

            country.CountryName = name;
            country.Code = Code;
            country.PhoneCode = PhoneCode;


            if (country.AddNewCountry())
                Console.WriteLine("sucess");
            else
                Console.WriteLine("failure");

            PrintCountry(country);
        }

        public static void TestFindCountryById(int id)
        {
            Country country = Country.FindCountry(id);

            if (country != null)
                PrintCountry(country);
            else
                Console.WriteLine("not found");
        }

        public static void TestUpdateCountry()
        {
            Country country = Country.FindCountry(14);
            PrintCountry(country);

            country.CountryName = "sweden";
            country.Code = "SWE";
            country.PhoneCode = "46";

            if (country.UpdateCountry())
            {
                Console.WriteLine("success");
            }
            else
            {
                Console.WriteLine("failure");
            }
        }
        
        public static void TestDeleteCountry(int id)
        {
            if (Country.DeleteCountry(id))
                Console.WriteLine("sucess");
            else
                Console.WriteLine("failure");
        }

        public static void TestDoesCountryExist(int id)
        {
            if (Country.DoesCountryExists(id))
            {
                Console.WriteLine("it does exist");
            }
            else
            {
                Console.WriteLine("it does not exist");
            }
        }

        public static void TestPrintAllCountries()
        {
            DataTable dt = Country.GetCountriesList();

            if(dt == null ||dt.Rows.Count<=0)
            {
                Console.WriteLine("ther are no data to print");
                return;
            }    


            foreach( DataRow row in dt.Rows)
            {
                Console.WriteLine($"countryID : {row["countryID"]} , countryName : {row["countryname"]} , Code : {row["code"]} , PhoneCode : {row["phoneCode"]} ");
            }

        }

        public static void TestFindCountryByName(string name)
        {
            Country country = Country.FindCountry(name);

            if(country != null)
            {
                PrintCountry(country);
            }
            else
            {
                Console.WriteLine("does not exists");
            }
        }

        public static void TestDoesCountryExist(string name)
        {
            if (Country.DoesCountryExists(name))
            {
                Console.WriteLine("it does exist");
            }
            else
            {
                Console.WriteLine("it does not exist");
            }
        }
        static void Main(string[] args)
        {


            //PrintContactCard(contact);

            //TestAddContact()

            //testUpdateContact(18);

            //TestDeleteContact(170);

            //TestPrintAllContacts();

            //TestDoesContactExists(2);


            //TestAddCountry("jordan","JOR","");

            //TestFindCountryById(1);

            //TestUpdateCountry();

            //TestDeleteCountry(14);

            //TestDoesCountryExist(7);

            //TestPrintAllCountries();


            //TestFindCountryByName("egypt");

            //TestDoesCountryExist("united states");

          

        }
    }
}
