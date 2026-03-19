using System;

namespace LibrarySystem
{
    public enum TransactionType
    {
        Borrow,
        Return
    }

    public class Transaction
    {
        public int Id { get; set; }
        public string BookTitle { get; set; }
        public string MemberName { get; set; }
        public DateTime Date { get; set; }
        public TransactionType Type { get; set; }

        public Transaction(int id, string bookTitle, string memberName, TransactionType type)
        {
            Id = id;
            BookTitle = bookTitle;
            MemberName = memberName;
            Date = DateTime.Now;
            Type = type;
        }

        public void Display()
        {
            Console.WriteLine($"[Transaction #{Id}] {Type} | Book: {BookTitle} | Member: {MemberName} | Date: {Date:yyyy-MM-dd HH:mm}");
        }
    }
}