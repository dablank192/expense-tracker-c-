using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using CommandLine;


namespace ExpenseTracker
{
    [Verb("add", HelpText= "Add a expense")]
    public class AddOptions
    {
        [Option('d', "description", Required = true, HelpText = "description of the expense")]
        public string Description { get; set; } = string.Empty;

        [Option('a', "amount", Required = true, HelpText = "amount that you spent")]
        public double Amount { get; set; }
    }

    [Verb("list", HelpText = "Hiển thị tất cả danh sách chi phí.")]
    public class ListOptions
    {
        
    }

    [Verb("delete", HelpText = "Xóa chi phí")]
    public class DeleteOptions
    {
        [Option('i', "id", Required = true, HelpText = "ID của chi phí cần xóa.")]
            public int Id { get; set; }
    }

    [Verb("summary", HelpText = "Xem tổng chi phí.")]
    public class SummaryOptions
    {
    }

    [Verb("update", HelpText = "Cập nhật thông tin chi phí.")]
    public class UpdateOptions
    {
        [Option('i', "id", Required = true, HelpText = "ID của chi phí cần cập nhật.")]
        public int Id { get; set; }

        // Required = false và dùng string? (nullable)
        [Option('d', "description", Required = false, HelpText = "Mô tả mới.")]
        public string? Description { get; set; } = string.Empty;

        // Required = false và dùng double? (nullable double)
        [Option('a', "amount", Required = false, HelpText = "Số tiền mới.")]
        public double? Amount { get; set; } 
    }
}

