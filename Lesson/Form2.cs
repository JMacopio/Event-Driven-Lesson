using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

namespace Lesson
{
    public partial class Form2 : Form
    {
        string connectionString = "Data Source=DESKTOP-ECKGUHL\\SQLEXPRESS;Initial Catalog=db_student;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        int categoryID = 0;

        public Form2()
        {
            InitializeComponent();
            LoadCategory();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = new SqlCommand("INSERT INTO tbl_product(ProductID, ProductName, CategoryID, Quantity, Price) VALUES(@ProductID, @ProductName, @CategoryID, @Quantity, @Price)", connection);
            command.Parameters.AddWithValue("@ProductID", txtProductID.Text);
            command.Parameters.AddWithValue("@ProductName", txtProductName.Text);
            command.Parameters.AddWithValue("@CategoryID", categoryID);
            command.Parameters.AddWithValue("@Quantity", numQuantity.Value);
            command.Parameters.AddWithValue("@Price", txtPrice.Text);
            command.ExecuteNonQuery();

            MessageBox.Show("Product added successfully!");

            connection.Close();

            this.Close();
        }

        private void LoadCategory()
        {
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = new SqlCommand("SELECT CategoryName FROM tbl_Category", connection);
            SqlDataReader reader = command.ExecuteReader();

            cmbCategory.Items.Clear();

            while (reader.Read())
            {
                cmbCategory.Items.Add(reader["CategoryName"].ToString());
            }
            connection.Close();
        }

        private void cmbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlConnection connection = new SqlConnection(connectionString);
            connection.Open();

            SqlCommand command = new SqlCommand("SELECT CategoryID FROM tbl_Category WHERE CategoryName = @CategoryName", connection);
            command.Parameters.AddWithValue("@CategoryName", cmbCategory.Text);
            SqlDataReader reader = command.ExecuteReader();

            if (reader.Read())
            {
                categoryID = Convert.ToInt32(reader["CategoryID"].ToString());
                MessageBox.Show(categoryID.ToString());
            }
            connection.Close();
        }
    }
}
