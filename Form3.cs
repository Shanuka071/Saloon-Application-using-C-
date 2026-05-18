using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SaloonApplication2
{
    public partial class Form3 : Form
    {
        string connectionstring = "server=localhost;port=3306;uid=root;pwd=;database=personal_details;";
        public Form3()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                String Full_Name = textBox1.Text;
                String Initial_Name = textBox2.Text;
                DateTime Date_Of_Birth = dateTimePicker1.Value;
                String National_Idno = textBox4.Text;
                String Contact_Number = textBox5.Text;
                String Email = textBox6.Text;

                string query = "INSERT INTO personal_information(Full_Name,Initial_Name,Date_Of_Birth,National_Idno,Contact_Number,Email) VALUES(@Full_Name,@Initial_Name,@Date_Of_Birth,@National_Idno,@Contact_Number,@Email)";
                using (MySqlConnection connection = new MySqlConnection(connectionstring))
                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Full_Name", Full_Name);
                    command.Parameters.AddWithValue("@Initial_Name", Initial_Name);
                    command.Parameters.AddWithValue("@Date_Of_Birth", Date_Of_Birth);
                    command.Parameters.AddWithValue("@National_Idno", National_Idno);
                    command.Parameters.AddWithValue("@Contact_Number", Contact_Number);
                    command.Parameters.AddWithValue("@Email", Email);

                    connection.Open();
                    int rows = command.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Your details is successful", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Order Failed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error" + ex.Message);
            }
            string query2 = "SELECT*FROM personal_information";
            try
            {
                using (MySqlConnection connection = new MySqlConnection(connectionstring))
                {
                    connection.Open();
                    using (MySqlDataAdapter adapter = new MySqlDataAdapter(query2, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading Incident data: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            dateTimePicker1.Value = DateTime.Now;
            textBox4.Clear();
            textBox5.Clear();
            textBox6.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form8 form = new Form8();
            form.Show();
        }
    }
}
