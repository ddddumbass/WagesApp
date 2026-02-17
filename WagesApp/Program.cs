namespace WagesApp
{
    public class Program
    {
        //global variables

        //constants
        public const decimal PAYRATE = 22.0M;
        public static readonly IReadOnlyCollection <decimal> TAXRATES = new List<decimal> { 0.075m, 0.08m}.AsReadOnly();
        public static readonly int BONUS = 5, BONUSCONDITION = 30;
        static void Main(string[] args)
        {
            //display app title screen
            Console.WriteLine(" /$$      /$$                                                /$$$$$$                     \r\n| $$  /$ | $$                                               /$$__  $$                    \r\n| $$ /$$$| $$  /$$$$$$   /$$$$$$   /$$$$$$   /$$$$$$$      | $$  \\ $$  /$$$$$$   /$$$$$$ \r\n| $$/$$ $$ $$ |____  $$ /$$__  $$ /$$__  $$ /$$_____/      | $$$$$$$$ /$$__  $$ /$$__  $$\r\n| $$$$_  $$$$  /$$$$$$$| $$  \\ $$| $$$$$$$$|  $$$$$$       | $$__  $$| $$  \\ $$| $$  \\ $$\r\n| $$$/ \\  $$$ /$$__  $$| $$  | $$| $$_____/ \\____  $$      | $$  | $$| $$  | $$| $$  | $$\r\n| $$/   \\  $$|  $$$$$$$|  $$$$$$$|  $$$$$$$ /$$$$$$$/      | $$  | $$| $$$$$$$/| $$$$$$$/\r\n|__/     \\__/ \\_______/ \\____  $$ \\_______/|_______/       |__/  |__/| $$____/ | $$____/ \r\n                        /$$  \\ $$                                    | $$      | $$      \r\n                       |  $$$$$$/                                    | $$      | $$      \r\n                        \\______/                                     |__/      |__/      ");
            Console.WriteLine("The Landscaping Weekly Pay Calculator is a simple and reliable program designed to help the team manager quickly calculate each part-time worker’s weekly pay. The user enters the worker’s name and the number of hours worked, and the program automatically applies the company’s pay rules. Workers earn $22.00 per hour, receive a 5-hour bonus if they work more than 30 hours, and are taxed at 7.5% if they earn less than $450 or 8% if they earn $450 or more. The program calculates bonus hours, gross pay, tax rate, tax amount, and final net pay, then produces a clear and easy-to-read payslip, with the option to include a summary of all workers processed.");
            //repeat OneEmployee() until all employee pay slips have been generated 
        
        
        }
    }
}
