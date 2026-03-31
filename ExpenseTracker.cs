namespace ExpenseTracker

{
    class ExpenseManager
{
    public Storage StorageManager {get;}
    public ExpenseManager()
    {
        StorageManager = new Storage();
    }

    public void addExpense(string Description, double Amount)
    {
        List<Expense> expenseList = StorageManager.OpenAndReadStorage();

        int newId = expenseList.Count > 0 ? expenseList.Max(e => e.Id) + 1 : 1;

        Expense newExpense = new Expense{
            Id= newId,
            Date= DateTime.Now,
            Description= Description,
            Amount= Amount
        };

        expenseList.Add(newExpense);

        StorageManager.CloseAndUpdateStorage(expenseList);

        System.Console.WriteLine("Expense added successfully");
    }

    public void listExpense()
    {
        List<Expense> expenseList = StorageManager.OpenAndReadStorage();

        System.Console.WriteLine("Id:\tDate:\t\t Description:\t\tAmount:");

        foreach (Expense e in expenseList)
        {
            System.Console.WriteLine($"{e.Id}\t{e.Date}\t{e.Description}\t\t{e.Amount}");
        }
    }


    public void updateExpense(int id, string description)
    {
        List<Expense> expenseList = StorageManager.OpenAndReadStorage();

        var expense = expenseList.Find(e => e.Id == id);

        if (expense == null)
        {
            System.Console.WriteLine("Expense not found");
            return;
        }

        expense.Description = description;

        StorageManager.CloseAndUpdateStorage(expenseList);
    }

    public void updateExpense(int id, double amount)
    {
        List<Expense> expenseList = StorageManager.OpenAndReadStorage();

        var expense = expenseList.Find(e => e.Id == id);

        if (expense == null)
        {
            System.Console.WriteLine("Expense not found");
            return;
        }

        expense.Amount = amount;

        StorageManager.CloseAndUpdateStorage(expenseList);
    }

    public void updateExpense(int id, string description, double amount)
    {
        List<Expense> expenseList = StorageManager.OpenAndReadStorage();

        var expense = expenseList.Find(e => e.Id == id);

        if (expense == null)
        {
            System.Console.WriteLine("Expense not found");
            return;
        }

        expense.Description = description;

        expense.Amount = amount;

        StorageManager.CloseAndUpdateStorage(expenseList);
    }

    public double summaryExpense()
    {
        List<Expense> expenseList = StorageManager.OpenAndReadStorage();

        double totalAmount = 0;

        foreach (Expense e in expenseList)
        {
            totalAmount += e.Amount;
        }

        return totalAmount;
    }

    public void deleteExpense(int id)
    {
        List<Expense> expenseList = StorageManager.OpenAndReadStorage();

        var expense = expenseList.Find(e => e.Id == id);

        if (expense == null)
        {
            System.Console.WriteLine("Expense not found");
            return;
        }

        expenseList.Remove(expense);

        StorageManager.CloseAndUpdateStorage(expenseList);

        System.Console.WriteLine("Expense delete successfully");
    }
}

}
