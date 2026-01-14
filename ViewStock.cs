using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data.SqlClient;
namespace HomeAppliance
{
    public partial class ViewStock : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security = True");
        public ViewStock()
        {
            InitializeComponent();
        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        public void disp_data()
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("select * from AddProduct", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "AddProduct");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "AddProduct";
            con.Close();
        }
        private void ViewStock_Load(object sender, EventArgs e)
        {
            disp_data();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            LoginPage login = new LoginPage();
            login.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            AddProduct ob = new AddProduct();
            ob.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Mainform main = new Mainform();
            main.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click_1(object sender, EventArgs e)
        {

        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT * FROM AddProduct WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", textBox4.Text);

                SqlDataReader rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    textBox4.Text = rdr["Id"].ToString();
                    textBox1.Text = rdr["Name"].ToString();
                    textBox2.Text = rdr["Quantity"].ToString();
                    comboBox1.Text = rdr["Brand"].ToString();
                    textBox3.Text = rdr["Price"].ToString();
                }
                else
                {
                    MessageBox.Show("No record found with the given ID");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            con.Open();
            SqlCommand cmd1 = con.CreateCommand();
            cmd1.CommandType= CommandType.Text;
            cmd1.CommandText="select * from AddProduct where Id='"+textBox4.Text+"'";   // to search data
            cmd1.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd1);
            da.Fill(dt);
            dataGridView1.DataSource= dt;
            con.Close();


        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            AddProduct ob = new AddProduct();
            ob.Show();
            this.Hide();
        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            Mainform main = new Mainform();
            main.Show();
            this.Hide();
        }
    }
}
