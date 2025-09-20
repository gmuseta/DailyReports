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

namespace DailyReports
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbFacility.Text) || string.IsNullOrEmpty(txtTested.Text) || string.IsNullOrEmpty(txtPositive.Text) || string.IsNullOrEmpty(txtART.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SqlConnection con = new SqlConnection("Data Source=YG;Initial Catalog=REPORTING;Integrated Security=True");
            SqlCommand cmd = new SqlCommand(@"insert into [dbo].[DailyJobs]
 	([Facility],
    [Date],
 	[Tested],
 	[Positive],
 	[ART])
values

('" +cmbFacility.SelectedItem.ToString()+ "','" +txtTested.Text +"','" +txtPositive.Text+ "','"+txtART.Text+ "')", con);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
            MessageBox.Show("Data Submitted Successfully");


        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            foreach (Control control in this.Controls)
            {
                if (control is TextBox)
                {
                    TextBox textBox =
                    (TextBox)control;
                    textBox.Clear();// or
                    textBox.Text = "";
                    cmbFacility.SelectedItem = null;
                }
            }

        }
    }
}