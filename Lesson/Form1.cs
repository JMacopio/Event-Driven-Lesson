using Microsoft.Data.SqlClient;

namespace Lesson
{
    public partial class Form1 : Form
    {
        string connection = "Data Source=DESKTOP-ECKGUHL\\SQLEXPRESS;Initial Catalog=db_student;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public Form1()
        {
            InitializeComponent();
            LoadProduct();
        }

        private void LoadProduct()
        {
            SqlConnection connectionn = new SqlConnection(connection);
            connectionn.Open();

            SqlCommand command = new SqlCommand("SELECT ProductID, ProductName, CategoryName, Quantity, Price FROM tbl_product INNER JOIN tbl_Category ON tbl_Category.CategoryID  = tbl_product.CategoryID", connectionn);
            SqlDataReader reader = command.ExecuteReader();

            dataGridView1.Rows.Clear();
            while (reader.Read())
            {
                dataGridView1.Rows.Add(reader["ProductID"].ToString(),
                                       reader["ProductName"].ToString(),
                                       reader["CategoryName"].ToString(),
                                       reader["Quantity"].ToString(),
                                       reader["Price"].ToString(),
                                       "EDIT",
                                       "DELETE");
            }

            connectionn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            new Form2().ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            int productID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString());
            switch (e.ColumnIndex) 
            {
                case 5:
                    MessageBox.Show("Edit");
                    break;

                    case 6:
                    deleteProduct(productID);
                    LoadProduct();
                    break;
            }
        }

        private void deleteProduct(int ProductID)
        {
            SqlConnection connectionn = new SqlConnection(connection);
            connectionn.Open();
            SqlCommand command = new SqlCommand("DELETE FROM tbl_product WHERE ProductID = @ProductID", connectionn);
            command.Parameters.AddWithValue("@ProductID", ProductID);
            command.ExecuteNonQuery();
            MessageBox.Show("Product deleted successfully!");
            connectionn.Close();
        }
    }
}
