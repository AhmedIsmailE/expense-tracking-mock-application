namespace Application
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool flag = true;
            string input;
            int command;
            Logic process = new Logic();
            while (flag)
            {
                UserInterface.Initialize();
                input = Console.ReadLine();
                if(Valid(input))
                {
                    Console.WriteLine("Please Enter A valid number from above");
                    continue;
                }
                command = int.Parse(input);
                
                switch (command)
                {
                    case 1:
                        process.AddExpense();
                        break;
                    case 2:
                        process.ShowExpenses();
                        break;
                    case 3:
                        process.TotalExpenses();
                        break;
                    case 4:
                        process.AverageExpense();
                        break;
                    case 5:
                        process.HighestExpense();
                        break;
                    case 6:
                        process.SearchExpense();
                        break;
                    case 7:
                        Console.WriteLine("Thanks for using our application!");
                        flag = false;
                        break;
                }
            }
            


        }
        public static bool Valid(string check)
        {
            return (check == null ||
                !(int.TryParse(check, out int choice)) ||
                (choice > 7 || choice <= 0 ));
        }
    }
}
