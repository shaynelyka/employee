using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace WindowsFormsApplication54
{
    public partial class Form1 : Form
    {
        private string _ImagePath = "";
        public Form1()
        {
            InitializeComponent();
            bttnsave.Click += bttnsave_Click;
            bttnUpload.Click += bttnUpload_Click;

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void bttnsave_Click(object sender, EventArgs e)
        {
            progressBar1.Value = 0;

            for (int i = 0; i <= 100; i++)
            {
                progressBar1.Value = i;
                progressBar1.Refresh();
                System.Threading.Thread.Sleep(10);
            }

            try
            {
                if (lblID.Text == "" || lblName.Text == "" || lblDept.Text == "")
                {
                    MessageBox.Show("Please Enter Your Information.");
                }

                string Name = lblName.Text;
                string Department = lblDept.Text;
                int ID = Convert.ToInt32(textBox1.Text);

                if (string.IsNullOrEmpty(_ImagePath))
                {
                    MessageBox.Show("Please upload a photo first.");
                }

                else
                {
                    tabPreview.Text = "Name " + Name + "\nDepartment: " + Department + "\nID: " + ID;
                    tabControl1.SelectedIndex = 1;
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show("Somthing went wrong: " + ex.Message + "\n"
                    + ex.StackTrace);
            }
        }

        private void bttnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openfiledialog = new OpenFileDialog();
            openfiledialog.Filter = "Image Files|* .jpg*; .jpeg*; .png*";

            if (openfiledialog.ShowDialog() == DialogResult.OK)
            {
                _ImagePath = openfiledialog.FileName;
                pictureBox1.Image = Image.FromFile(_ImagePath);
            }
        }

        private void txtbox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void bttnSave_Click_2(object sender, EventArgs e)
        {

        }

        private void bttnUpload_Click_2(object sender, EventArgs e)
        {

        }

      



    }
}

