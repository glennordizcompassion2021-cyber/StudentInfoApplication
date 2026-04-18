using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentInfoApplication
{
    internal class Student
    {

        private string studentID;
        private string firstName;
        private string lastName;

        
        public Student()
        {
            studentID = "";
            firstName = "";

            lastName = "";
        }

      
        public Student(string id, string fname, string lname)
        {
            studentID = id;
            firstName = fname;
            lastName = lname;
        }


        public string StudentID
        {
            get { return studentID; }
            set { studentID = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }

        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

    }
}
