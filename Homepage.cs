using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HomeAppliance
{
    public partial class Homepage : Form
    {
        public Homepage()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private async void progressBar1_Click(object sender, EventArgs e)
        {
            progressBar1.Minimum = 0;
            progressBar1.Maximum = 100;
            progressBar1.Value = 0;

            try
            {
                // Simulate a lengthy operation
                for (int i = 0; i <= 100; i++)
                {
                    // Perform some task here
                    await Task.Delay(50); // Simulate a delay (replace this with your actual operation)

                    // Update the progress bar value
                    progressBar1.Value = i;

                    // Optionally refresh the progress bar to display updates immediately
                    progressBar1.Refresh();
                }

                Mainform Hp = new Mainform();
                Hp.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
    }
}
