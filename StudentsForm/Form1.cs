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

namespace StudentsForm
{
    public partial class Form1 : Form
    {
        string cs = @"Data Source=Aqsa\SQLEXPRESS; Initial Catalog=StudentDB; Integrated Security=True;";

        public Form1()
        {
            InitializeComponent();
        }
        void LoadData()
        {
            SqlConnection con = new SqlConnection(cs);
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Students", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }


        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtName.Text == "" || txtFather.Text == "" || txtCNIC.Text == "" ||
                cmbGender.Text == "" || txtAddress.Text == "" || cmbDegree.Text == "" ||
                txtMatric.Text == "" || txtInter.Text == "")
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            float matric, inter;

            if (!float.TryParse(txtMatric.Text, out matric))
            {
                MessageBox.Show("Enter valid Matric Grade (numbers only)");
                return;
            }

            if (!float.TryParse(txtInter.Text, out inter))
            {
                MessageBox.Show("Enter valid Inter Grade (numbers only)");
                return;
            }

            SqlConnection con = new SqlConnection(cs);

            string query = "INSERT INTO Students (Name, FatherName, CNIC, Gender, DOB, Address, DegreeProgram, MatricGrade, InterGrade) " +
                           "VALUES (@Name, @FatherName, @CNIC, @Gender, @DOB, @Address, @DegreeProgram, @MatricGrade, @InterGrade)";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@FatherName", txtFather.Text);
            cmd.Parameters.AddWithValue("@CNIC", txtCNIC.Text);
            cmd.Parameters.AddWithValue("@Gender", cmbGender.Text);
            cmd.Parameters.AddWithValue("@DOB", dtpDOB.Value.Date);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
            cmd.Parameters.AddWithValue("@DegreeProgram", cmbDegree.Text);

            // 🔥 Final correct parameters
            cmd.Parameters.AddWithValue("@MatricGrade", matric);
            cmd.Parameters.AddWithValue("@InterGrade", inter);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Student Added Successfully!");
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadData();
        }
            private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadData();
        }
            private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtRegId.Text == "")
            {
                MessageBox.Show("Enter RegId to update record!");
                return;
            }

            SqlConnection con = new SqlConnection(cs);

            string query = "UPDATE Students SET Name=@Name, Address=@Address, MatricGrade=@MatricGrade, InterGrade=@InterGrade " +
                           "WHERE RegId=@RegId";

            SqlCommand cmd = new SqlCommand(query, con);

            cmd.Parameters.AddWithValue("@RegId", txtRegId.Text);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
            cmd.Parameters.AddWithValue("@MatricGrade", float.Parse(txtMatric.Text));
            cmd.Parameters.AddWithValue("@InterGrade", float.Parse(txtInter.Text));


            con.Open();
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            if (rows > 0)
                MessageBox.Show("Record Updated!");
            else
                MessageBox.Show("Invalid RegId!");
        }
            private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtRegId.Text == "")
            {
                MessageBox.Show("Enter RegId to delete record!");
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure?", "Confirm Delete", MessageBoxButtons.YesNo);

            if (dr == DialogResult.Yes)
            {
                SqlConnection con = new SqlConnection(cs);
                SqlCommand cmd = new SqlCommand("DELETE FROM Students WHERE RegId=@RegId", con);

                cmd.Parameters.AddWithValue("@RegId", txtRegId.Text);

                con.Open();
                int rows = cmd.ExecuteNonQuery();
                con.Close();

                if (rows > 0)
                    MessageBox.Show("Record Deleted!");
                else
                    MessageBox.Show("Invalid RegId!");
            }
        }

        private void dtpDOB_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}





