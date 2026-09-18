using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai5
{
    public abstract class Employee
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string SSN { get; set; } // Social Security Number

        public Employee(string firstName, string lastName, string ssn)
        {
            FirstName = firstName;
            LastName = lastName;
            SSN = ssn;
        }

        // Phương thức trừu tượng tính lương
        public abstract double Earnings();

        // Ghi đè ToString 
        public override string ToString()
        {
            return $"{FirstName} {LastName}\nsocial security number: {SSN}";
        }

        // Định danh duy nhất nhân viên dựa trên số SSN
        public override bool Equals(object obj)
        {
            if (obj == null || this.GetType() != obj.GetType())
            {
                return false;
            }

            Employee other = (Employee)obj;
            return this.SSN == other.SSN;
        }

        public override int GetHashCode()
        {
            return SSN != null ? SSN.GetHashCode() : 0;
        }
    }
}
