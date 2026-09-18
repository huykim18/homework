using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai5
{
    public class BasePlusCommissionEmployee : CommissionEmployee
    {
        public double BaseSalary { get; set; }

        public BasePlusCommissionEmployee(string firstName, string lastName, string ssn, double grossSales, double commissionRate, double baseSalary)
            : base(firstName, lastName, ssn, grossSales, commissionRate)
        {
            BaseSalary = baseSalary;
        }

        public override double Earnings()
        {
            return base.Earnings() + BaseSalary; // (commissionRate * grossSales) + baseSalary
        }

        public override string ToString()
        {
            // Viết lại chuỗi 
            return $"base salaried commission employee: {FirstName} {LastName}\nsocial security number: {SSN}\ngross sales: {GrossSales}; commission rate: {CommissionRate};\nbase salary: {BaseSalary}";
        }
    }
}
