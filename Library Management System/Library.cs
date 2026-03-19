using System;
namespace LibrarySystem
{
    public class Library
    {
        public Book[] Books { get; set; }
        public Member[] Members { get; set; }
        public Transaction[] Transactions { get; set; }

        private int _bookIndex = 0;
        private int _memberIndex = 0;
        private int _transactionIndex = 0;
        private int _transactionIdCounter = 1;
        
        public static int TotalBorrowedBooks { get; private set; } = 0;

        public Library(int bookCapacity, int memberCapacity, int transactionCapacity)
        {
            Books = new Book[bookCapacity];
            Members = new Member[memberCapacity];
            Transactions = new Transaction[transactionCapacity];
        }

        public void AddBook(Book book)
        {
            if (_bookIndex >= Books.Length)
            {
                Console.WriteLine("Library is full. Cannot add more books.");
                return;
            }
            Books[_bookIndex++] = book;
            Console.WriteLine($"Book '{book.Title}' added to library.");
        }

        public void AddMember(Member member)
        {
            if (_memberIndex >= Members.Length)
            {
                Console.WriteLine("Member list is full.");
                return;
            }
            Members[_memberIndex++] = member;
            Console.WriteLine($"Member '{member.Name}' added to library.");
        }

        public void BorrowBook(int memberId, int bookId)
        {
            Member member = FindMember(memberId);
            Book book = FindBook(bookId);

            if (member == null)
            {
                Console.WriteLine($"Member with ID {memberId} not found.");
                return;
            }
            if (book == null)
            {
                Console.WriteLine($"Book with ID {bookId} not found.");
                return;
            }

            int prevIndex = member.BorrowIndex;
            member.BorrowBook(book);

            // Only record transaction if borrow was successful
            if (member.BorrowIndex > prevIndex)
            {
                TotalBorrowedBooks++;
                AddTransaction(new Transaction(_transactionIdCounter++, book.Title, member.Name, TransactionType.Borrow));
            }
        }

        public void ReturnBook(int memberId, int bookId, int daysLate)
        {
            Member member = FindMember(memberId);
            Book book = FindBook(bookId);

            if (member == null)
            {
                Console.WriteLine($"Member with ID {memberId} not found.");
                return;
            }
            if (book == null)
            {
                Console.WriteLine($"Book with ID {bookId} not found.");
                return;
            }

            int prevIndex = member.BorrowIndex;
            member.ReturnBook(book);

            // Only record if return was successful
            if (member.BorrowIndex < prevIndex)
            {
                TotalBorrowedBooks--;
                AddTransaction(new Transaction(_transactionIdCounter++, book.Title, member.Name, TransactionType.Return));

                // Calculate fine if applicable
                if (daysLate > 0 && member is IFineCalculator fineCalc)
                {
                    double fine = fineCalc.CalculateFine(daysLate);
                    Console.WriteLine($"Late return fine for {member.Name}: ${fine:F2} ({daysLate} days late)");
                }
            }
        }

        public void PrintTransactions()
        {
            if (_transactionIndex == 0)
            {
                Console.WriteLine("No transactions yet.");
                return;
            }

            Console.WriteLine("\n===== Transactions =====");
            for (int i = 0; i < _transactionIndex; i++)
                Transactions[i].Display();
        }

        private void AddTransaction(Transaction t)
        {
            if (_transactionIndex < Transactions.Length)
                Transactions[_transactionIndex++] = t;
        }

        private Member FindMember(int id)
        {
            for (int i = 0; i < _memberIndex; i++)
                if (Members[i].Id == id) return Members[i];
            return null;
        }

        private Book FindBook(int id)
        {
            for (int i = 0; i < _bookIndex; i++)
                if (Books[i].Id == id) return Books[i];
            return null;
        }
    }
}