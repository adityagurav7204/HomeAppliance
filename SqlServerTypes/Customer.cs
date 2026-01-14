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
using System.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace HomeAppliance
{
    public partial class Customer : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security=True;Connect Timeout=30");
        public Customer()
        {
            InitializeComponent();
        }
        public void disp_data()
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("select * from Customer", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "customer");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "customer";
            con.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "INSERT INTO Customer VALUES('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "')";
                cmd.ExecuteNonQuery();
                MessageBox.Show("Record inserted successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
            disp_data();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "DELETE FROM Customer WHERE Id = @Id";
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
            textBox4.Text = "";
            textBox5.Text = "";
            disp_data();
           
        }

        private void button4_Click(object sender, EventArgs e)
        {
  
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT * FROM Customer WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", textBox1.Text);

                SqlDataReader rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    textBox1.Text = rdr["Id"].ToString();
                    textBox2.Text = rdr["Name"].ToString();
                    textBox3.Text = rdr["Contact"].ToString();
                    textBox4.Text = rdr["Address"].ToString();
                    textBox5.Text = rdr["Email"].ToString();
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
            cmd1.CommandText="select * from Customer where Id='"+textBox1.Text+"'";   // to search data
            cmd1.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd1);
            da.Fill(dt);
            dataGridView1.DataSource= dt;
            con.Close();

        }

        private void Customer_Load(object sender, EventArgs e)
        {
            
            disp_data(); 
        }

    }
}