using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Models;

namespace WinFormsApp1.Controllers
{
    public class CustomerController
    {

        public void SaveCustomer(int id, string name, string lastName, List<Customer>ListOfCustomers)
        {      
            
            Customer customer1 = new Customer();
            customer1.Id = id;
            customer1.Name = name;
            customer1.LastName = lastName;
            ListOfCustomers.Add(customer1);
            Console.WriteLine("Customer saved successfully!");
            Console.WriteLine($"Hay {ListOfCustomers.Count} clientes");
        }
    }
}
