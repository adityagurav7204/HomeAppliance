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

namespace HomeAppliance
{
    public partial class crud : Form
    {
        //SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True");

        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB; AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security = True");
        // Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security=True;Connect Timeout=30;Encrypt=True
        public crud()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void crud_Load(object sender, EventArgs e)
        {
            disp_data();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            /*   con.Open();
               SqlCommand cmd = new SqlCommand("INSERT INTO Enter VALUES(@Name,@City,@Country)",con);
               cmd.Parameters.AddWithValue("@Name",textBox1.Text);
               cmd.Parameters.AddWithValue("@City",textBox2.Text);
               cmd.Parameters.AddWithValue("@Country",textBox3.Text);

               cmd.ExecuteNonQuery();
               MessageBox.Show("record inserted successfully");
               con.Close();
            */

            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType= CommandType.Text;
            cmd.CommandText="insert into Enter Values('"+textBox1.Text+"','"+textBox2.Text+"','"+textBox3.Text+"')";
            cmd.ExecuteNonQuery();
            MessageBox.Show("record inserted successfully");
            con.Close();

            textBox1.Text="";   //to blank text box after inserting data
            textBox2.Text="";
            textBox3.Text="";
            disp_data();
        }

        public void disp_data()   // datagridview method
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType= CommandType.Text;
            cmd.CommandText="select * from Enter";
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource= dt;
            con.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType= CommandType.Text;
            cmd.CommandText="update Enter set name='"+textBox2.Text+"'  where name='"+textBox1.Text+"'";
            cmd.ExecuteNonQuery();
            MessageBox.Show("record updated successfully");
            con.Close();
            disp_data();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType= CommandType.Text;
            cmd.CommandText="delete from Enter  where name='"+textBox1.Text+"'";
            cmd.ExecuteNonQuery();
            MessageBox.Show("record deleted successfully");
            con.Close();
            disp_data();     // to display data
        }

        private void button4_Click(object sender, EventArgs e)
        {
            disp_data();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = con.CreateCommand();
            cmd.CommandType= CommandType.Text;
            cmd.CommandText="select * from Enter where name='"+textBox1.Text+"'";   // to search data
            cmd.ExecuteNonQuery();
            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);
            dataGridView1.DataSource= dt;
            con.Close();
        }
    }
}
