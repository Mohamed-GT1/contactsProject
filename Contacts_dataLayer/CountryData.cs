using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Deployment.Internal;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace Contacts_dataLayer
{
    public static class CountryData
    {

        public static bool AddNewCountry(ref int insertedID,string name,string Code,string PhoneCode)
        {
            bool success = false;
            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"insert into countries(countryname,Code,PhoneCode) values (@countryname,@Code,@PhoneCode); select SCOPE_IDENTITY();";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@countryname", name);
            command.Parameters.AddWithValue("@Code", (string.IsNullOrWhiteSpace(Code) ? (object)DBNull.Value : Code));
            command.Parameters.AddWithValue("@PhoneCode", (string.IsNullOrWhiteSpace(PhoneCode) ? (object)DBNull.Value : PhoneCode ));

            int newID;

            try
            {
                connection.Open();
                Object obj = command.ExecuteScalar();

                if (obj != null && int.TryParse(obj.ToString(), out newID))
                {
                    success = true;
                    insertedID = newID;
                }

            }
            catch(Exception e )
            {
                Debug.WriteLine(e.Message);
                success = false;

            }
            finally
            {
                connection?.Close();
            }


            return success;
        }

        public static bool FindCountry(int countryID, out string countryname,out string Code,out string PhoneCode)
        {
            bool found = false;

            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"select * from countries where countryID = @countryID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@countryID", countryID);

            SqlDataReader reader = null;

            countryname = "";
            Code = "";
            PhoneCode = "";

            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    found = true;
                    countryname = reader["countryname"] as string;
                    Code = reader["Code"] as string;
                    PhoneCode = reader["PhoneCode"] as string;
                    
                }


            }
            catch
            {
                found = false;
            }
            finally
            {
                reader?.Close();
                connection?.Close();
            }

            return found;
        }

        public static bool FindCountry(string countryname , out int countryID,out string code , out string phoneCode)
        {
            bool found = false;

            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"select * from countries where countryname = @countryname";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@countryname", countryname);

            SqlDataReader reader = null;

            countryID = -1;
            code = "";
            phoneCode = "";

            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    found = true;
                    countryID = (int)reader["countryID"];
                    code = reader["code"] as string;
                    phoneCode = reader["phoneCode"] as string;

                }


            }
            catch
            {
                found = false;
            }
            finally
            {
                reader?.Close();
                connection?.Close();
            }

            return found;
        }

        public static bool UpdateCountry(int id,string name,string code,string phoneCode)
        {
            bool success = false;

            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"
                            UPDATE [countries]
                               SET [countryname] = @countryname,
                                   [Code] = @Code,
                                   [PhoneCode] = @PhoneCode
                             WHERE countryID = @countryID
                            ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@countryID", id);
            command.Parameters.AddWithValue("@countryname", name);
            command.Parameters.AddWithValue("@Code", (string.IsNullOrWhiteSpace(code) ? (object)DBNull.Value : code));
            command.Parameters.AddWithValue("@PhoneCode", (string.IsNullOrWhiteSpace(phoneCode) ? (object)DBNull.Value : phoneCode));



            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                    success = true;



            }
            catch(Exception e )
            {
                Debug.WriteLine(e.Message);
            }
            finally
            {
                connection?.Close();
            }


            return success;
        }

        public static bool DeleteCountry(int id)
        {
            bool success = false;

            if (id <= 0)
                return false;


            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = "delete from countries where countryID = @countryID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@countryID", id);
            int rowsAffected = -1;
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
                if (rowsAffected > 0)
                    success = true;
            }
            catch
            {
                success = false;
            }
            finally
            {
                connection?.Close();
            }


            return success;
        }

        public static bool DoesCountryExists(int id)
        {
            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"select countryID from countries where countryid=@countryID";

            SqlCommand command = new SqlCommand(query,connection);
            command.Parameters.AddWithValue("@countryid", id);

            bool exists = false;

            try
            {
                connection.Open();
                object obj = command.ExecuteScalar();
                exists = (obj != null);

            }catch(Exception e)
            {
                Debug.WriteLine(e.Message);
            }
            finally
            {
                connection?.Close();
            }

            return exists;
        }

        public static bool DoesCountryExists(string name)
        {
            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"select countryID from countries where countryname = @countryname";

            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@countryname", name);

            bool exists = false;

            try
            {
                connection.Open();
                object obj = command.ExecuteScalar();
                exists = (obj != null);

            }
            catch (Exception e)
            {
                Debug.WriteLine(e.Message);
            }
            finally
            {
                connection?.Close();
            }

            return exists;
        }

        public static DataTable GetCountriesList()
        {
            SqlConnection connection = DataAccessSettings.GetConnection();

            DataTable dt = new DataTable();

            string query = @"select * from countries";

            SqlCommand command = new SqlCommand(query, connection);
            SqlDataReader reader=null;

            try
            {
                connection.Open();
                reader = command.ExecuteReader();
                if (reader.HasRows)
                    dt.Load(reader);

            }catch(Exception e)
            {
                Debug.WriteLine(e.Message);
            }
            finally
            {
                reader?.Close();
                connection?.Close();
            }

            return dt;
        }

    }
}
