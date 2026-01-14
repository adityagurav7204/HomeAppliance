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
using System.Runtime.Remoting.Contexts;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HomeAppliance
{
    public partial class AddProduct : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security = True");
        public AddProduct()
        {
            InitializeComponent();
            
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
        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void AddProduct_Load(object sender, EventArgs e)
        {
            disp_data();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            LoginPage login = new LoginPage();
            login.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Mainform back = new Mainform();
            back.Show();
            this.Hide();
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
                try
                {
                    con.Open();
                    SqlCommand cmd = con.CreateCommand();
                    cmd.CommandType = CommandType.Text;
                    cmd.CommandText = "INSERT INTO AddProduct VALUES (@Id, @Name, @Quantity, @Brand, @Category, @Price)";
                    cmd.Parameters.AddWithValue("@Id", textBox1.Text);
                    cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                    cmd.Parameters.AddWithValue("@Quantity", textBox3.Text);
                    cmd.Parameters.AddWithValue("@Brand", comboBox4.Text);
                    cmd.Parameters.AddWithValue("@Category", comboBox5.Text);
                    cmd.Parameters.AddWithValue("@Price", textBox6.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Record inserted successfully");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
                finally
                {
                    con.Close();
                }

            textBox1.Text="";   //to blank text box after inserting data
            textBox2.Text="";
            textBox3.Text="";
            comboBox4.Text="";
            comboBox5.Text="";
            textBox6.Text="";
            disp_data();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "UPDATE AddProduct SET Name = @Name, Quantity = @Quantity, Brand = @Brand, Category = @Category, Price = @Price WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", textBox1.Text);
                cmd.Parameters.AddWithValue("@Name", textBox2.Text);
                cmd.Parameters.AddWithValue("@Quantity", textBox3.Text);
                cmd.Parameters.AddWithValue("@Brand", comboBox4.Text);
                cmd.Parameters.AddWithValue("@Category", comboBox5.Text);
                cmd.Parameters.AddWithValue("@Price", textBox6.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Record updated successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            textBox1.Text="";   //to blank text box after inserting data
            textBox2.Text="";
            textBox3.Text="";
            comboBox4.Text="";
            comboBox5.Text="";
            textBox6.Text="";
            disp_data();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "DELETE FROM AddProduct WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", textBox1.Text);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Record deleted successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                con.Close();
            }
            textBox1.Text = "";   //to blank text box after deleting data
            textBox2.Text = "";
            textBox3.Text = "";
            comboBox4.Text = "";
            comboBox5.Text = "";
            textBox6.Text = "";
            disp_data();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT * FROM AddProduct WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", textBox1.Text);

                SqlDataReader rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    textBox2.Text = rdr["Name"].ToString();
                    textBox3.Text = rdr["Quantity"].ToString();
                    comboBox4.Text = rdr["Brand"].ToString();
                    comboBox5.Text = rdr["Category"].ToString();
                    textBox6.Text = rdr["Price"].ToString();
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
            disp_data();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
 }

