using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contacts_dataLayer
{
    

    public static class ContactsData
    {
        //returns true if found and false if not
        public static bool FindContactFromID(int contactID, out string firstName, out string lastName, out string email
            , out string phone , out string address, out DateTime? dateOfBirth, out int countryID, out string imagePath)
        {
            bool found = false;

            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"select * from contacts where contactID = @contactID";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@contactID", contactID);

            SqlDataReader reader = null;


            firstName = "";
            lastName = "";
            phone = "";
            email = "";
            address = "";
            countryID = -1;
            imagePath = "";
            dateOfBirth = null;

         


            try
            {
                connection.Open();
                reader = command.ExecuteReader();

                if (reader.Read())
                {
                    found = true;
                    firstName = reader["firstname"] as string;
                    lastName = reader["lastname"] as string;
                    phone = reader["phone"] as string;
                    email = reader["email"] as string;
                    address = reader["address"] as string;
                    countryID = (int)reader["countryID"];
                    imagePath = reader["imagepath"] as string;
                    dateOfBirth = reader["dateOfBirth"] as DateTime?;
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


        public static bool AddNewContact(ref int contactID,string firstName,  string lastName,  string email
            , string phone, string address, DateTime? dateOfBirth, int countryID, string imagePath)
        {

            bool success = false;
            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"INSERT INTO [Contacts]
                                        ([FirstName]
                                        ,[LastName]
                                        ,[Email]
                                        ,[Phone]
                                        ,[Address]
                                        ,[DateOfBirth]
                                        ,[CountryID]
                                        ,[ImagePath])
                                    VALUES
                                        (@firstname
                                        ,@lastname
                                        ,@email
                                        ,@phone
                                        ,@address
                                        ,@dateOfBirth
                                        ,@countryID
                                        ,@imagePath);  select scope_identity(); ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@firstname", firstName);
            command.Parameters.AddWithValue("@lastname", lastName);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@dateOfBirth", (object)dateOfBirth ?? DBNull.Value);  //both sides of ?? either the same type or one is base class of other , and casting to object is fine 
            command.Parameters.AddWithValue("@countryID", countryID);

            if(String.IsNullOrWhiteSpace(imagePath))
            command.Parameters.AddWithValue("@imagePath", DBNull.Value);
            else
                command.Parameters.AddWithValue("@imagePath", imagePath);

            int insertedID;

            try
            {
                connection.Open();
                Object obj = command.ExecuteScalar();

                if(obj != null && int.TryParse(obj.ToString(),out insertedID))
                {
                    success = true;
                    contactID = insertedID;
                }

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

        public static bool UpdateContact(int contactID, string firstname, string lastname, string email
            , string phone, string address, DateTime? dateOfBirth, int countryID, string imagePath)
        {
            bool success = false;

            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = @"
                            UPDATE [Contacts]
                               SET [FirstName] = @firstname
                                  ,[LastName] = @lastname
                                  ,[Email] = @email
                                  ,[Phone] = @phone
                                  ,[Address] = @address
                                  ,[DateOfBirth] = @dateOfbirth
                                  ,[CountryID] = @countryID
                                  ,[ImagePath] = @imagepath
                             WHERE contactID = @contactID
                            ";

            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@firstname", firstname);
            command.Parameters.AddWithValue("@lastname", lastname);
            command.Parameters.AddWithValue("@phone", phone);
            command.Parameters.AddWithValue("@email", email);
            command.Parameters.AddWithValue("@address", address);
            command.Parameters.AddWithValue("@dateofbirth", (object)dateOfBirth ?? DBNull.Value);
            command.Parameters.AddWithValue("@countryID", countryID);
            command.Parameters.AddWithValue("@imagePath", (string.IsNullOrWhiteSpace(imagePath) ? (object)DBNull.Value : imagePath));
            command.Parameters.AddWithValue("@contactID", contactID);



            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();

                if (rowsAffected > 0)
                    success = true;
                


            }catch
            {
                //add error log later 
            }
            finally
            {
                connection?.Close();
            }


            return success;

        }

        public static bool DeleteContact(int id)
        {
            bool success = false;

            if (id < 0)
             return false;


            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = "delete contacts where contactid = @contactid";
            SqlCommand command = new SqlCommand(query, connection);
            command.Parameters.AddWithValue("@contactid", id);
            int rowsAffected = -1;
            try
            {
                connection.Open();
                rowsAffected = command.ExecuteNonQuery();
                if(rowsAffected > 0)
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


        public static DataTable GetContactsList()
        {
            SqlConnection connection = DataAccessSettings.GetConnection();

            string query = "select * from contacts";
            SqlCommand command = new SqlCommand(query, connection);

            DataTable dt = new DataTable();
            SqlDataReader reader = null;
            try
            {
                connection.Open();
                 reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }

                
            }
            catch(Exception e)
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



        public static bool DoesContactExists(int id)
        {
            SqlConnection connection = DataAccessSettings.GetConnection();
            string query = @"select 1 from contacts where contactID = @contactID";

            SqlCommand command = new SqlCommand(query, connection);
            //command.Parameters.AddWithValue("@contactid", id);
            command.Parameters.Add("@contactid", SqlDbType.Int).Value = id; //same as above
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

    }
}
