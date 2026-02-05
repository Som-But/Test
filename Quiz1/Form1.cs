using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Quiz1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Student studentinf = new Student();
            string studentid = textBox1.Text.Trim();
            MessageBox.Show(studentinf.getmessageId(studentid));

            string studentfirstname = textBox2.Text.Trim();
            MessageBox.Show(studentinf.getmessageFirstname(studentfirstname));

            string studentlastname = textBox3.Text.Trim();
            MessageBox.Show(studentinf.getMessageLastname(studentlastname));

            string studentgender = textBox4.Text.Trim();
            MessageBox.Show(studentinf.getmessageGender(studentgender));

            string studentdob = textBox5.Text.Trim();
            MessageBox.Show(studentinf.getmessagedob(studentdob));

            string studentpob = textBox6.Text.Trim();
            MessageBox.Show(studentinf.getmessagepob(studentpob));

            string studentaddress = textBox7.Text.Trim();
            MessageBox.Show(studentinf.getmessageaddress(studentaddress));

            string studenttelephone = textBox8.Text.Trim();
            MessageBox.Show(studentinf.getmessagetelephone(studenttelephone));

            string studentemail = textBox9.Text.Trim();
            MessageBox.Show(studentinf.getmessageemail(studentemail));

            string studentfaculty = textBox10.Text.Trim();
            MessageBox.Show(studentinf.getmessagefaculty(studentfaculty));

            string studentcoursefee = textBox11.Text.Trim();
            MessageBox.Show(studentinf.getmessagecoursefee(studentcoursefee));

        }
    }
}
