using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;

namespace WagesApp
{
    public class Program
    {
        //global variables

        //constants
        public const decimal PAYRATE = 22.0M;
        public static readonly IReadOnlyCollection<decimal> TAXRATES = new List<decimal> { 0.075m, 0.08m }.AsReadOnly();
        public static readonly int BONUS = 5, BONUSCONDITION = 30;
        public static string payslips = "";
        public static string topEmployee = "";
        public static int employeeCount = 0, topHoursWorked = -1;
        public static decimal totalWages = 0.0m;
        static void Main(string[] args)
        {
            //display app title screen
            Console.WriteLine(" /$$      /$$                                                /$$$$$$                     \r\n| $$  /$ | $$                                               /$$__  $$                    \r\n| $$ /$$$| $$  /$$$$$$   /$$$$$$   /$$$$$$   /$$$$$$$      | $$  \\ $$  /$$$$$$   /$$$$$$ \r\n| $$/$$ $$ $$ |____  $$ /$$__  $$ /$$__  $$ /$$_____/      | $$$$$$$$ /$$__  $$ /$$__  $$\r\n| $$$$_  $$$$  /$$$$$$$| $$  \\ $$| $$$$$$$$|  $$$$$$       | $$__  $$| $$  \\ $$| $$  \\ $$\r\n| $$$/ \\  $$$ /$$__  $$| $$  | $$| $$_____/ \\____  $$      | $$  | $$| $$  | $$| $$  | $$\r\n| $$/   \\  $$|  $$$$$$$|  $$$$$$$|  $$$$$$$ /$$$$$$$/      | $$  | $$| $$$$$$$/| $$$$$$$/\r\n|__/     \\__/ \\_______/ \\____  $$ \\_______/|_______/       |__/  |__/| $$____/ | $$____/ \r\n                        /$$  \\ $$                                    | $$      | $$      \r\n                       |  $$$$$$/                                    | $$      | $$      \r\n                        \\______/                                     |__/      |__/      ");
            Console.WriteLine("The Landscaping Weekly Pay Calculator is a simple and reliable program designed to help the team manager quickly calculate each part-time worker’s weekly pay. The user enters the worker’s name and the number of hours worked, and the program automatically applies the company’s pay rules. Workers earn $22.00 per hour, receive a 5-hour bonus if they work more than 30 hours, and are taxed at 7.5% if they earn less than $450 or 8% if they earn $450 or more. The program calculates bonus hours, gross pay, tax rate, tax amount, and final net pay, then produces a clear and easy-to-read payslip, with the option to include a summary of all workers processed.");
            //repeat OneEmployee() until all employee pay slips have been generated 
            char continueInput = 'y';
            while (continueInput == 'y')
            {
                Console.WriteLine(OneEmployee());
                Console.WriteLine("\n\n Do you want to add another employee? (Y/N)");
                continueInput = Console.ReadLine()[0];

            }
            Console.WriteLine(payslips);
            Console.WriteLine("\n\n ------------Payroll Summary------------");
            Console.WriteLine($"Total Employees processed: {topEmployee}");
            Console.WriteLine($"Total Wages Payed: {totalWages}");
            Console.WriteLine($"Top Employee: {topEmployee} working {topHoursWorked} hours worked");
            Console.WriteLine("---------------------------------------");

        }
        public static string OneEmployee()
        {
            //declare local variables
            int id;
            string name, lastName;
            List<int> hourWorked = new List<int> ();
            List<string> DAYSOFWEEK = new List<string> { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday" };
            DAYSOFWEEK.AsReadOnly();
            List<string> QUESTIONS = new List<string> { "Enter Employee ID:", "Enter the Employee's name", "Enter Employee's last name" };
            int[] IDMINMAX = new int[] { 0, 5000 };
            int[] HOURSMINMAX = new int[] { 0, 24 };
            //Capture employee data
            //recieve employee ID

            id = CheckInt(QUESTIONS[0], IDMINMAX[0], IDMINMAX[1]);

            //recieve employee name
            name = CheckName(QUESTIONS[1]);

            //recieve employee last name
            lastName = CheckName(QUESTIONS[2]);

            //recieve hours worked 
            foreach (string day in DAYSOFWEEK)
            {
                
                hourWorked.Add(CheckInt($"Enter hours worked {day}:", HOURSMINMAX[0], HOURSMINMAX[1]));
            }

            payslips += GeneratePaySlip(id, name, lastName, hourWorked);
            //icrease employee counter
            employeeCount++;
            //add gross wages to total wages
            totalWages += (CalculateWeeklyPay(hourWorked) + CalculateBonus(hourWorked));
            //check if hours worked is greater than current top hours worked if so -> update top employee and top hours worked
            if (hourWorked.Sum()> topHoursWorked)
            {
                topEmployee= $"{name } {lastName}";
                topHoursWorked = hourWorked.Sum();
            }

           return "Employee Processed";
        }
        //Calculate weekly pay
        static decimal CalculateWeeklyPay(List<int> hoursWorked)
        {
            decimal weeklyPay = 0m;

            //calculate total hours worked 
            int totalHours = hoursWorked.Sum();
            weeklyPay = totalHours * PAYRATE;



            return weeklyPay;
        }
        //Calculate bonus
        static decimal CalculateBonus(List<int> hoursWorked)
        {
            decimal bonus = 0m;

            if (hoursWorked.Sum() >= BONUSCONDITION)
            {
                return BONUS * PAYRATE;

            }

            return bonus;
        }
        //Calculate tax

        static decimal CalcualteTax(List<int> hoursWorked)
        {
            decimal tax = 0;

            if(CalculateWeeklyPay(hoursWorked)+ CalculateBonus(hoursWorked) <450)
            {
                tax = (CalculateWeeklyPay(hoursWorked) + CalculateBonus(hoursWorked)) * TAXRATES.ElementAt(0);
            }
            else
            {
                tax = (CalculateWeeklyPay(hoursWorked) + CalculateBonus(hoursWorked)) * TAXRATES.ElementAt(1);
            }


                return tax; 


        }
        private static string GeneratePaySlip(int id, string name, string lastname, List<int> hoursWorked)
        {
            string payslip = "";

            payslip += "-----------PaySlip-----------\n";
            payslip += $"Employee ID: {id}\n";
            payslip += $"Employee Name: {name}{lastname}\n";
            payslip += $"Hours Worked: {hoursWorked.Sum()}\n";
            payslip += $"Gross Income: {(CalculateWeeklyPay(hoursWorked) + CalculateBonus(hoursWorked)):C}\n";
            payslip += $"Tax: {CalcualteTax(hoursWorked):C}\n";
            payslip += $"Net Income: {(CalculateWeeklyPay(hoursWorked) + CalculateBonus(hoursWorked) - CalcualteTax(hoursWorked)):C}\n";
            payslip += "-----------------------------\n\n";



            return payslip;
        }
        //check if a name is lowercase and convert to title case
        static string CheckName(string question)
        {
            Console.WriteLine(question);

            string nameInput = Console.ReadLine();

            nameInput = nameInput[0].ToString().ToUpper() + nameInput.Substring(1);

            return nameInput;
        }
        //check if user input is a number between a min and a max
        static int CheckInt(string question, int min, int max)
        {
            while (true)
            {
                Console.WriteLine(question);
                int userInput = Convert.ToInt32(Console.ReadLine());

                //check if user input is between min and max value
                if (userInput >= min && userInput <= max)
                {
                    return userInput;
                }
                else
                {
                    Console.WriteLine($"Please enter a number between {min} and {max}");
                }


            }





        }
    }
}
