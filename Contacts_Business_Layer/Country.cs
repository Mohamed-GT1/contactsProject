using Contacts_dataLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace Contacts_Business_Layer
{
    public class Country
    {
        public int CountryID {  get; private set; }

        public string CountryName { get;  set; }

        public Country()
        {
            CountryID = -1;
            CountryName = "";
        }

        private Country(int ID , string name)
        {
            CountryID = ID;
            CountryName = name;
        }


        public bool AddNewCountry()
        {
            if (string.IsNullOrWhiteSpace(CountryName))
                return false;

            int insertedID = -1;
            bool success = CountriesData.AddNewCountry(ref insertedID, CountryName);

            if(success)
            {
                CountryID = insertedID;
                return true;
            }
            else
            {
                return false;
            }

        }

        public static Country FindCountryByID(int id)
        {
            
            string name;
            if (CountriesData.FindCountryByID(id,out name))
            {
                return new Country(id, name);
            }

            return null;


        } 
    }
}
