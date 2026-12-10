using Contacts_dataLayer;
using System;
using System.Collections.Generic;
using System.Data;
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
            bool success = CountryData.AddNewCountry(ref insertedID, CountryName);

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
            if (CountryData.FindCountryByID(id,out name))
            {
                return new Country(id, name);
            }

            return null;


        } 

        public bool UpdateCountry()
        {
            if (CountryID == -1 || string.IsNullOrWhiteSpace(CountryName))
                return false;

            return CountryData.UpdateCountry(CountryID, CountryName);
        }

        public static bool DeleteCountry(int id)
        {
            if (id <= 0)
                return false;

            return CountryData.DeleteCountry(id);
        }

        public static bool DoesCountryExists(int id)
        {
            return CountryData.DoesCountryExists(id);
        }

        public static DataTable GetCountriesList()
        {
            return CountryData.GetCountriesList();
        }
    }
}
