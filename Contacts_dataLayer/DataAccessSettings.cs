using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace Contacts_dataLayer
{
    internal static class DataAccessSettings
    {
        internal static readonly string connecionString = "server=.;database=contactsdb;user id=sa;password=mohamed2005";


        internal static SqlConnection GetConnection()
        {
            return new SqlConnection(connecionString);
        }

    }
}
