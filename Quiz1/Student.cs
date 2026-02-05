using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Quiz1
{
    internal class Student
    {
        public string getmessageId(string Id)
        {
            return " Student" + Id;
        }
        public string getmessageFirstname(string Firstname)
        {
            return "FirstName :" + Firstname;
        }
        public string getMessageLastname(string Lastname)
        {
            return "LastName :" + Lastname;
        }
        public string getmessageGender(string gender)
        {
            return "Gender :" + gender;
        }
        public string getmessagedob(string dob)
        {
            return "DOB :" + dob;
        }
        public string getmessagepob(string pob)
        {
            return "POB :" + pob;
        }
        public string getmessageaddress(string address)
        {
            return "Address :" + address;
        }
        public string getmessagetelephone(string telephone)
        {
            return "Telephone :" + telephone;
        }
        public string getmessageemail(string email)
        {
            return "Email :" + email;
        }
        public string getmessagefaculty(string faculty)
        {
            return "Faculty :" + faculty;
        }
        public string getmessagecoursefee(string coursefee)
        {
            return "CourseFee :" + coursefee;
        }
        public string fullname(string fullname ,int age)
        {
            string themessage;
            themessage = "FullName :" + fullname + "/n";
            themessage = "I'm " + age + " year old";
            return (themessage);
        }
        public string getmessage1(string getDiscount, string TotalFee)
        {
            return " GetDiscount : " + getDiscount + "The TotalFee is ";
        }
        private string StudentID;
        private string FirstName;
        private string LastName;
        private string Gender;
        private string DOB;
        private string POB;
        private string Address;
        private string Telephone;
        private string Email;
        private string Faculty;
        private string CourseFee;

        public string studentid
        {
            get { return StudentID; }
            set { StudentID = getmessageId(value); }
        }
        public string studentname
        {
            get { return  FirstName; }
            set { FirstName = getmessageFirstname(value); }
        }
        public string studentlastname
        {
            get { return LastName; }
            set { LastName=getMessageLastname(value); }
        }
        public string studentgender
        {
            get { return Gender; }
            set {  Gender = getmessageGender(value); }
        }
        public string studentdob
        {
            get { return DOB; }
            set {  DOB = getmessagedob(value); }
        }
        public string studentpob
        {
            get { return POB; }
            set { POB = getmessagepob(value); }
        }
        public string studentaddress
        {
            get { return Address; }
            set {  Address = getmessageaddress(value); }
        }
        public string studenttelephone
        {
            get { return Telephone; }
            set { Telephone = getmessagetelephone(value); }
        }
        public string studentemail
        {
            get { return Email; }
            set { Email = getmessageemail(value); }
        }
        public string studentfaculty
        {
            get { return Faculty; }
            set { Faculty= getmessagefaculty(value); }
        }
        public string studentcoursefee
        {
            get { return CourseFee; }
            set { CourseFee= getmessagecoursefee(value); }


        }

    }
}
