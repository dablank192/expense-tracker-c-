using System.Text.Json;

namespace ExpenseTracker;

public class Storage
{   
    public string filePath {get;}

    public Storage(string fileName = "expense.json")
    {
        string directory = AppContext.BaseDirectory;

        filePath = Path.Combine(directory, fileName);

        OpenConnect();
    }

    public void OpenConnect()
    {
        if (!File.Exists(filePath))
        {
            File.WriteAllText(filePath, "[]");
        }
    }

    public List<Expense> OpenAndReadStorage()
    {
        string jsonstring = File.ReadAllText(filePath);

        List<Expense> listedExpense = JsonSerializer.Deserialize<List<Expense>>(jsonstring);

        return listedExpense;
    }

    public void CloseAndUpdateStorage(List<Expense> expense)
    {
        var option = new JsonSerializerOptions{WriteIndented = true};

        string updateJson = JsonSerializer.Serialize(expense, option);

        File.WriteAllText(filePath, option);
    }
}