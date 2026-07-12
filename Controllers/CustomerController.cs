using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1.Controllers
{
    public class CustomerController
    {
        private readonly DatabaseContext _db = new DatabaseContext();

        public void SaveCustomer(int id, string name, string lastName, List<Customer>ListOfCustomers)
        {      
            
            Customer customer1 = new Customer();
            customer1.Id = id;
            customer1.Name = name;
            customer1.LastName = lastName;
            ListOfCustomers.Add(customer1);
            Console.WriteLine("Customer saved successfully!");
            Console.WriteLine($"Hay {ListOfCustomers.Count} clientes");
            using var conn = _db.GetConnection();
            conn.Open();

            string query = "INSERT INTO Customers  (Id, Name, LastName) VALUES (@Id, @Name, @LastName)";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@LastName", lastName);
            cmd.ExecuteNonQuery();
        }
    }
}
