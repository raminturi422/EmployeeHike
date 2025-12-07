using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeHike
{
    internal class Program
    {
        class employee
        {
            public int eid;
            public string ename;
            public double esalary;
            static string CompanyName;
            static string CompanyLocation;
            static int CompanyNumber;
            static employee()
            {
                CompanyName = "TechCorp";
                CompanyLocation = "Hyderbad";
                CompanyNumber = 987654321;
            }
            public employee(int eid, string ename, double esalary)
            {
                this.eid = eid;
                this.ename = ename;
                this.esalary = esalary;
            }
            public void display()
            {
                Console.WriteLine("Employee ID: " + eid);
                Console.WriteLine("Employee Name: " + ename);
                Console.WriteLine("Employee Salry: " + esalary);
            }
            public static  void DisplayCompanyInfo()
            {
                Console.WriteLine("Company Name: " + CompanyName);
                Console.WriteLine("Company Location: " + CompanyLocation);
                Console.WriteLine("Company Number: " + CompanyNumber);
            }
            public void SalaryHike(double percentage)
            {
                esalary += (esalary * percentage) / 100;
                Console.WriteLine("New Salary after " + percentage + "% hike is: " + esalary);
            }

        }
        static void Main(string[] args)
        {
            employee emp = new employee(101, "Ram", 50000);
            employee emp2 = new employee(102, "Shyam", 60000);
            emp.display();
            emp.SalaryHike(10);
            emp2.display();
            emp2.SalaryHike(15);
            employee.DisplayCompanyInfo();
            Console.ReadLine();
        }
    }
}
