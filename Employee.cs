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

namespace HomeAppliance
{
    public partial class Employee : Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security=True;Connect Timeout=30");
        public Employee()
        {
            InitializeComponent();
        }
        public void disp_data()
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("select * from Employee", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Employee");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Employee";
            con.Close();
        }


        private void textBox5_TextChanged(object sender, EventArgs e)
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

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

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
                cmd.CommandText = "INSERT INTO Employee VALUES('" + textBox1.Text + "','" + textBox2.Text + "','" + textBox3.Text + "','" + textBox4.Text + "','" + textBox5.Text + "')";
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

        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "SELECT * FROM Employee WHERE Id = @Id";
                cmd.Parameters.AddWithValue("@Id", textBox1.Text);

                SqlDataReader rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    textBox1.Text = rdr["Id"].ToString();
                    textBox2.Text = rdr["Name"].ToString();
                    textBox3.Text = rdr["Role"].ToString();
                    textBox4.Text = rdr["Contact"].ToString();
                    textBox5.Text = rdr["Salary"].ToString();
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
            cmd1.CommandText="select * from Employee where Id='"+textBox1.Text+"'";   // to search data
            cmd1.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd1);
            da.Fill(dt);
            dataGridView1.DataSource= dt;
            con.Close();


        }

        private void button2_Click(object sender, EventArgs e)
        {

            try
            {
                con.Open();
                SqlCommand cmd = con.CreateCommand();
                cmd.CommandType = CommandType.Text;
                cmd.CommandText = "DELETE FROM Employee WHERE Id = @Id";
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

        private void Employee_Load(object sender, EventArgs e)
        {
            disp_data();

           
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

       
    }
}
