using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Controllers;

namespace WinFormsApp1.Views
{
    public partial class Customer : Form
    {
        List<Models.Customer> ListOfCustomers;
        public Customer()
        {
            ListOfCustomers = new List<Models.Customer>();
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txt_id.Text, out int id))
            {
                MessageBox.Show("Ingrese un Id valido.");
                return;
            }

            CustomerController controller = new CustomerController();
            controller.SaveCustomer(id, txt_name.Text, txt_lastName.Text, ListOfCustomers);

            //dataGrid.DataSource = null;
            //dataGrid.DataSource = ListOfCustomers.ToList();
           
            txt_id.Clear();
            txt_name.Clear();
            txt_lastName.Clear();
            txt_id.Focus();

            MessageBox.Show("Customer saved successfully!");
        }
    }
}
