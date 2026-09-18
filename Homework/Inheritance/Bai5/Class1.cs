using System;
using System.Collections.Generic;
using System.Text;

namespace Homework.Inheritance.Bai5
{
    internal class Class1
    {
        static void Main(string[] args)
        {
            // Tạo mảng/danh sách các đối tượng Employee đa hình
            List<Employee> employees = new List<Employee>
            {
                new SalariedEmployee("John", "Smith", "111-11-111", 800.00),
                new HourlyEmployee("Karen", "Price", "222-22-222", 16.75, 40),
                new HourlyEmployee("Jack", "Overtime", "333-33-333", 20.00, 45), // Test số giờ > 40
                new CommissionEmployee("Sue", "Jones", "444-44-444", 10000, .06),
                new BasePlusCommissionEmployee("Bob", "Lewis", "555-55-555", 5000, .04, 300)
            };

            Console.WriteLine("SALARY EMPLOYEES\n");

            foreach (var currentEmployee in employees)
            {
                // In thông tin sử dụng đa hình của hàm ToString()
                Console.WriteLine(currentEmployee);

                // In lương tính được sử dụng đa hình của hàm Earnings()
                Console.WriteLine($"earned: {currentEmployee.Earnings():C}\n");
                // :C sẽ định dạng theo tiền tệ (Currency) của hệ thống
            }

            Console.ReadLine();
        }
    }
}
