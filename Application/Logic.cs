using System;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography;
using System.Text;
namespace Application
{
    public class Logic
    {
        decimal[] Amounts = new decimal[50];
        string[] Categories = new string[50];
        string[] Descriptions = new string[50];
        int num_of_expenses = 0;

        public void AddExpense()
        {
            decimal amount;
            string temp_amount, category,description;
            do
            {
                if(num_of_expenses >= 50)
                {
                    Console.WriteLine("Maximum number of expenses has been reached, please reset application");
                    return;
                }
                Console.Write("Please Enter the Amount: ");
                temp_amount = Console.ReadLine();
                if ((decimal.TryParse(temp_amount, out amount) && amount > 0m))
                {
                    break;
                }
                Console.WriteLine("Please Enter a valid decimal number");
            } while (true);
            do
            {
                Console.Write("Please Enter the Category: ");
                category = Console.ReadLine();
                if (category != null && category.Length != 0 && category.All(char.IsLetter))
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(char.ToUpper(category[0]) + category.Substring(1).ToLower());
                    category= sb.ToString();
                    break;
                }
                Console.WriteLine("Please a valid category name");
            } while (true);
            do
            {
                Console.Write("Please Enter the Description: ");
                description = Console.ReadLine();
                if (description != null && description.Length != 0 && description.All(char.IsLetter))
                {
                    StringBuilder sb2 = new StringBuilder();
                    sb2.Append(char.ToUpper(description[0]) + description.Substring(1).ToLower());
                    description = sb2.ToString();
                    break;
                }
                Console.WriteLine("Please a valid description");
            } while (true);
            Amounts[num_of_expenses] = amount;
            Categories[num_of_expenses] = category;
            Descriptions[num_of_expenses] = description;
            num_of_expenses++;
            Console.WriteLine("Expense Added Successfully!");
        }
        public void ShowExpenses()
        {
            if (num_of_expenses == 0)
            {
                Console.WriteLine("No expenses recorded.");
            }
            else
            {
                Console.WriteLine("#  ->   Amount   /   Category   /   Description");
                Console.WriteLine("------------------------------------------------------------");
                for (int num = 0; num < num_of_expenses; num++)
                {
                    Console.WriteLine($"{num+1}  ->   {Amounts[num].ToString("C2")}    /   {Categories[num]}   /   {Descriptions[num]}");
                }
                Console.WriteLine("------------------------------------------------------------");
            }
        }
        public void TotalExpenses()
        {
            decimal tot = calculateTotal();
            Console.WriteLine($"Total Expenses = {tot.ToString("C2")}");
        }
        public void AverageExpense()
        {
            if (num_of_expenses < 1)
            {
                Console.WriteLine("Not enough Expenses, Add more first");
                return;
            }
            decimal avg = calculateTotal()/num_of_expenses;
            Console.WriteLine($"Average Expense = {avg.ToString("C2")}");
        }
        public void HighestExpense()
        {
            if (num_of_expenses < 1)
            {
                Console.WriteLine("Not enough Expenses, Add more first");
                return;
            }
            decimal max = 0m;
            int counter = 0;
            int index = 0;
            foreach (var value in Amounts)
            {
                if(value > max)
                {
                    max = value;
                    index = counter;
                }
                counter++;
            }
            Console.WriteLine("====== Highest Expense so far ======");
            Console.WriteLine($"Amount: {max.ToString("C2")}");
            Console.WriteLine($"Category: {Categories[index]}");
            Console.WriteLine($"Description: {Descriptions[index]}");
        }
        public void SearchExpense()
        {
            string choice = null;
            do
            {
                Console.Write("Enter Caregory Name: ");
                choice = Console.ReadLine();
                if (choice != null && choice.Length != 0 && choice.All(char.IsLetter))
                {
                    StringBuilder sb3 = new StringBuilder();
                    sb3.Append(char.ToUpper(choice[0]) + choice.Substring(1).ToLower());
                    choice = sb3.ToString();
                    break;
                }
                Console.WriteLine("Please a valid category name");
            } while (true);
            int cnt =0,itterator = 0;
            decimal cumulative = 0;
            foreach(var cat in Categories)
            {
                if(cat == choice)
                {
                    cnt++;
                    cumulative += Amounts[itterator];
                }
                itterator++;
            }
            if (cnt == 0)
            {
                Console.WriteLine("Category Not Found, Check the name");
                return;
            }
            Console.WriteLine($"====== Category: {choice} =======");
            Console.WriteLine($"Number of Expenses: {cnt} ");
            Console.WriteLine($"Total Spent: {cumulative.ToString("C2")} ");
            Console.WriteLine($"Average: {(cumulative/cnt).ToString("C2")} ");

        }
        //Helper Function
        public decimal calculateTotal()
        {
            decimal total = 0m;
            for (int indx = 0; indx <= num_of_expenses;indx++)
            {
                total += Amounts[indx];
            }
            return total;
        }
    }
}
