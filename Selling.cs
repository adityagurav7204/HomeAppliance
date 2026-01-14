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

namespace HomeAppliance
{
    public partial class Selling : Form
    {
        public Selling()
        {
            InitializeComponent();

           
        }
        SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security=True;Connect Timeout=30");
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

         public void disp_data()
        {
            con.Open();
            SqlDataAdapter da = new SqlDataAdapter("select * from Selling", con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Selling");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Selling";
            con.Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            Mainform back = new Mainform();
            back.Show();
            this.Hide();

        }

        private void label2_Click(object sender, EventArgs e)
        {
            LoginPage login = new LoginPage();
            login.Show();
            this.Hide();
        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            con.Close();
            con.Open();
            string query = "insert into Selling (Id,Name,Quantity,Price,Total) values('" + textBox1.Text + "','" + textBox02.Text + "',N'" + textBox03.Text + "','" + textBox04.Text + "','" + textBox05.Text + "')";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Data insert successfully!");
            con.Close();
            disp_data();
            fSupdate();
            textBox01.Focus();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox04_TextChanged(object sender, EventArgs e)
        {
            try
            {
                double totalrate;
                totalrate = (double.Parse(textBox03.Text) * double.Parse(textBox04.Text));
                textBox05.Text = Convert.ToString(totalrate);
            }
            catch (Exception)
            {
            }
        }

        //fetch old quantity & store into qq;
        int total1;
        int qq;
        void fSupdate()
        {

            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\adityagurav\Documents\sample.mdf;Integrated Security=True;Connect Timeout=30");

            con.Close();
            con.Open();
            SqlDataAdapter sda = new SqlDataAdapter("select Quantity from AddProduct where Id = '" + textBox01.Text + "'", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            qq = Convert.ToInt32(dt.Rows[0][0].ToString());
            con.Close();

            ////new quantity
            //con.Close();
            //con.Open();
            //SqlDataAdapter daa = new SqlDataAdapter("select Quantity from Selling where new_id ='" + textBox01.Text + "'", con);
            //DataTable dkk = new DataTable();
            //daa.Fill(dkk);
            //total1 = Convert.ToInt32(dkk.Rows[0][0].ToString());
            //con.Close();

            //new quantity - old quantity into quant & update
            int quant;
            quant = qq - total1;
            string quantt = quant.ToString();

            con.Close();
            con.Open();
            string Que = "update AddProduct set Quantity='" + quantt + "' where Id ='" + textBox01.Text + "'";
            SqlCommand ckd = new SqlCommand(Que, con);
            ckd.ExecuteNonQuery();
            con.Close();
            disp_data();
        }


        //string bal;
        //private void textBox02_TextChanged(object sender, EventArgs e)
        //{
        //    try
        //    {
        //        if (con.State == ConnectionState.Closed)
        //        {
        //            con.Open();

        //        }
        //        SqlDataAdapter sda = new SqlDataAdapter("select Name from AddProduct where Id = " + textBox01.Text + "", con);
        //        DataTable dt = new DataTable();
        //        sda.Fill(dt);
        //        bal = dt.Rows[0][0].ToString();
        //        textBox02.Text = bal;
        //        con.Close();
        //    }
        //    catch (Exception)
        //    {
        //        //MessageBox.Show("Error!");

        //    }
        //}

        string bal;
        private void textBox02_TextChanged_1(object sender, EventArgs e)
        {
            //try
            //{
            //    if (con.State == ConnectionState.Closed)
            //    {
            //        con.Open();

            //    }
            //    SqlDataAdapter sda = new SqlDataAdapter("select Name from AddProduct where Id = " + textBox01.Text + "", con);
            //    DataTable dt = new DataTable();
            //    sda.Fill(dt);
            //    bal = dt.Rows[0][0].ToString();
            //    textBox02.Text = bal;
            //    con.Close();
            //}
            //catch (Exception)
            //{
            //    //MessageBox.Show("Error!");

            //}
        }

        //auto increment
        int id;
        void getid()
        {
            int a;
            textBox1.Focus();

            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            SqlDataAdapter sda = new SqlDataAdapter("select max(Id) from Selling ", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            try
            {
                id = Convert.ToInt32(dt.Rows[0][0].ToString());
            }
            catch (Exception)
            {
                a = 1;
            }
            con.Close();
            a = id + 1;
            textBox1.Text = Convert.ToString(a);
        }

        private void textBox02_Leave(object sender, EventArgs e)
        {

                if (con.State == ConnectionState.Closed)
                {
                    con.Open();

                }
                SqlDataAdapter sda = new SqlDataAdapter("select Name from AddProduct where Id = " + textBox01.Text + "", con);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                bal = dt.Rows[0][0].ToString();
                textBox02.Text = bal;
                con.Close();
            
         
        }
        String price;
        private void textBox04_Leave(object sender, EventArgs e)
        {
            if (con.State == ConnectionState.Closed)
            {
                con.Open();

            }
            SqlDataAdapter sda = new SqlDataAdapter("select Price from AddProduct where Id = " + textBox01.Text + "", con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            price = dt.Rows[0][0].ToString();
            textBox04.Text = price;
            con.Close();
        }

        private void Selling_Load(object sender, EventArgs e)
        {
            disp_data();
            getid();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox01.Clear();
            textBox02.Clear();
            textBox03.Clear();
            textBox04.Clear();
            textBox05.Clear();
            getid();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
