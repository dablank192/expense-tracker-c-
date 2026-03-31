namespace ExpenseTracker 
{
    public class Expense
    {
        public int Id {get; set;}
        public DateTime Date {get; set;}
        public string Description {get; set;} = string.Empty;
        public double Amount {get; set;}
    }

}

