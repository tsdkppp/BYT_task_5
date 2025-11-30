using System.Collections.Generic;

namespace DesignPattern.Adapter
{
    public class EmployeeAdapter : ITarget
    {
        private readonly BillingSystem thirdPartyBillingSystem = new();

        public void ProcessCompanySalary(string[,] employeesArray)
        {
            string employeeName = null;
            decimal employeeSalary = 0;
            
            //convert the string array data into a List<Employee>
            List<Employee> employeeList = new List<Employee>();
            
            //loop through the 2d array and extract employee data
            for (int i = 0; i < employeesArray.GetLength(0); i++)
            {
                //basic validation and parsing (assuming the data is well-formed)
                if (int.TryParse(employeesArray[i, 0], out int id) &&
                    decimal.TryParse(employeesArray[i, 3], out decimal salary))
                {
                    employeeList.Add(new Employee(
                        id: id,
                        name: employeesArray[i, 1],
                        designation: employeesArray[i, 2],
                        salary: salary
                    ));
                    
                    employeeName = employeesArray[i, 1];
                    employeeSalary = salary;
                }
                else
                {
                    Console.WriteLine($"Skipping invalid employee data at row {i + 1}");
                }
            }

            Console.WriteLine("Adapter converted Array to List of Employees");
            Console.WriteLine("Calling Third Party Billing System API to process salaries");
            
            thirdPartyBillingSystem.ProcessSalary(employeeList);
        }
    }
}