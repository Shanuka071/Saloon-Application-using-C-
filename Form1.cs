using System.DirectoryServices;

namespace SaloonApplication2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            String username = textBox1.Text;
            String password = textBox2.Text;

            if(username=="shanuka"&& password == "shanuka071#")
            {
                
                Form8 form = new Form8();
                form.Show();
            }
            else
            {
                MessageBox.Show("Invalid Username or Password","Login failed");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            
        }
    }
}
