using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentInfoApplication
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

      

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
           
        {
            
            Student student = new Student(
                txtStudentID.Text,
                txtFirstName.Text,
                txtLastName.Text
            );

            
            lstStudentID.Items.Add(student.StudentID);
            lstFirstName.Items.Add(student.FirstName);
            lstLastName.Items.Add(student.LastName);

            txtStudentID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
        }
    }
    }
}
