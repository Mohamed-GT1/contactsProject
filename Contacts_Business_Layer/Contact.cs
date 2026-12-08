using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Contacts_dataLayer;

namespace Contacts_Business_Layer
{
    public class Contact
    {

        public enum Mode { AddNew,Update}
        public int ContactID { get; private set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public int CountryID { get; set; }
        public string ImagePath { get; set; }
       
        public Mode mode;

        public Contact()
        {
            ContactID = -1;
            FirstName = "";
            LastName = "";
            Phone = "";
            Email = "";
            Address = "";
            DateOfBirth = null;
            CountryID = -1;
            ImagePath = null;

            mode = Mode.AddNew;
        }

        private Contact(int id ,string firstName,string lastName,string phone , string email,string address,DateTime? dateOfBirth,int countryID , string imagePath)
        {
            this.ContactID = id;
            this.FirstName = firstName;
            this.LastName = lastName;
            this.Phone = phone;
            this.Email = email;
            this.Address = address;
            this.CountryID = countryID;
            this.ImagePath = imagePath;
            this.DateOfBirth = dateOfBirth;
            mode = Mode.Update;
        }

       
        public static Contact FindContact(int id)
        {

            string firstname;
            string lastname;
            string email;
            string phone;
            string address;
            DateTime? dateOfBirth;
            int countryID;
            string imagePath;



            if (ContactsData.FindContactFromID(id, out firstname, out lastname, out email, out phone, out address
                , out dateOfBirth, out countryID, out imagePath))
                return new Contact(id, firstname, lastname, phone, email, address, dateOfBirth, countryID, imagePath);
            else
                return null;


        }

     

        public static bool AddContact(Contact contact)
        {
            if (contact == null)
                return false;

            int ID = -1;

            if(ContactsData.AddNewContact(ref ID, contact.FirstName, contact.LastName, contact.Email, contact.Phone
                ,contact.Address, contact.DateOfBirth, contact.CountryID, contact.ImagePath))
            {
                contact.ContactID = ID;
                contact.mode = Mode.Update;
                return true;
            }
            else
            {
                return false;
            }


        }

        public static bool UpdateContact(Contact contact)
        {
            if (contact == null || contact.ContactID < 0 || contact.mode == Mode.AddNew)
                return false;

           return ContactsData.UpdateContact(contact.ContactID,contact.FirstName,contact.LastName,contact.Email,contact.Phone
                ,contact.Address,contact.DateOfBirth,contact.CountryID,contact.ImagePath);
        
        }

       



    }
}
