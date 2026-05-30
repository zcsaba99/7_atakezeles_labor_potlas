using Microsoft.Data.SqlClient;
using System.Data;

namespace AdoExample
{
    internal class Program
    {
        private const string ConnString =
            @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=G6JQZ7;Integrated Security=True";

        private static void Main()
        {
            GetShippers();

            Console.WriteLine();

            DeleteShipper(1);

            Console.WriteLine();

            GetShippers();

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
        private static void GetShippers()
        {
            using var conn = new SqlConnection(ConnString);

            using var command = new SqlCommand(
                "SELECT ShipperID, CompanyName, Phone FROM Shippers",
                conn);

            conn.Open();

            Console.WriteLine("{0,-10}{1,-25}{2,-20}", "ShipperID", "CompanyName", "Phone");
            Console.WriteLine(new string('-', 60));

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                Console.WriteLine(
                    $"{reader["ShipperID"],-10}" +
                    $"{reader["CompanyName"],-25}" +
                    $"{reader["Phone"],-20}");
            }
        }

        private static void InsertShipper(string companyName, string phone)
        {
            using var conn = new SqlConnection(ConnString);

            using var command = new SqlCommand(
                "INSERT INTO Shippers(CompanyName, Phone) VALUES(@name, @phone)",
                conn);

            command.Parameters.AddWithValue("@name", companyName);
            command.Parameters.AddWithValue("@phone", phone);

            conn.Open();

            int affectedRows = command.ExecuteNonQuery();

            Console.WriteLine($"{affectedRows} rows affected");
        }

        private static void UpdateProduct(int productID, string productName, decimal price)
        {
            using var conn = new SqlConnection(ConnString);

            using var command = new SqlCommand("Product_Update", conn);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@ProductID", productID);
            command.Parameters.AddWithValue("@ProductName", productName);
            command.Parameters.AddWithValue("@UnitPrice", price);

            conn.Open();

            int affectedRows = command.ExecuteNonQuery();

            Console.WriteLine($"{affectedRows} rows affected");
        }

        private static void DeleteShipper(int shipperID)
        {
            using var conn = new SqlConnection(ConnString);

            using var command = new SqlCommand(
                "DELETE FROM Shippers WHERE ShipperID = @ShipperID",
                conn);

            command.Parameters.AddWithValue("@ShipperID", shipperID);

            conn.Open();

            int affectedRows = command.ExecuteNonQuery();

            Console.WriteLine($"{affectedRows} row(s) affected");
        }


    }
}