namespace Application
{
    public class UserInterface
    {
        public static void Initialize()
        {
            Console.WriteLine("=================================");
            Console.WriteLine("     PERSONAL EXPENSE TRACKER    ");
            Console.WriteLine("=================================" + "\n");
            Console.WriteLine("1. Add expense");
            Console.WriteLine("2. View all expenses");
            Console.WriteLine("3. Show total expenses");
            Console.WriteLine("4. Show average expense");
            Console.WriteLine("5. Show highest expense");
            Console.WriteLine("6. Show expenses by category");
            Console.WriteLine("7. Exit" + "\n");
            Console.Write("Choose an option: ");
        }
    }
}