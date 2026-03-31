using System.Runtime.InteropServices;
using CommandLine;


namespace ExpenseTracker
{
    public class Program
{
    public static void Main(string[] args)
    {
        var manager = new ExpenseManager();

        Parser.Default.ParseArguments<AddOptions, ListOptions, UpdateOptions, SummaryOptions, DeleteOptions>(args)
            .WithParsed<AddOptions>(opt =>
            {
                manager.addExpense(opt.Description, opt.Amount);
            })
            .WithParsed<ListOptions>(opt =>
            {
                manager.listExpense();
            })
            .WithParsed<SummaryOptions>(opt =>
            {
                double total = manager.summaryExpense();

                System.Console.WriteLine($"Total Expense: {total}");
            })
            .WithParsed<DeleteOptions>(opt =>
            {
                manager.deleteExpense(opt.Id);
            })
            .WithParsed<UpdateOptions>(opt =>
            {
                if (opt.Description != null && opt.Amount != null)
                {
                    manager.updateExpense(opt.Id, opt.Description, opt.Amount.Value);
                    System.Console.WriteLine("Expense Updated");
                }
                else if (opt.Description != null)
                {
                    manager.updateExpense(opt.Id, opt.Description);
                    System.Console.WriteLine("Description updated");
                }
                else if (opt.Amount != null)
                {
                    manager.updateExpense(opt.Id, opt.Amount.Value);
                    System.Console.WriteLine("Money Updated");
                }
                else
                {
                    System.Console.WriteLine("Error: You have to provided --description or --amount to update the expense.");
                }
            });

    }
}    
}

