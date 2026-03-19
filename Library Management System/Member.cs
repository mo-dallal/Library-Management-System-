using System;
namespace LibrarySystem
{
    public abstract class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public Book[] BorrowedBooks { get; set; }
        public int BorrowIndex { get; set; }

        public Member(int id, string name, string phone)
        {
            Id = id;
            Name = name;
            Phone = phone;
            BorrowedBooks = new Book[5]; // max size (teacher limit)
            BorrowIndex = 0;
        }

        public void BorrowBook(Book book)
        {
            if (book.IsBorrowed)
            {
                Console.WriteLine($"Book '{book.Title}' is already borrowed.");
                return;
            }

            if (BorrowIndex >= GetMaxBorrowLimit())
            {
                Console.WriteLine($"{Name} has reached the max borrow limit of {GetMaxBorrowLimit()} books.");
                return;
            }

            book.IsBorrowed = true;
            BorrowedBooks[BorrowIndex] = book;
            BorrowIndex++;
            Console.WriteLine($"{Name} borrowed '{book.Title}' successfully.");
        }

        public void ReturnBook(Book book)
        {
            for (int i = 0; i < BorrowIndex; i++)
            {
                if (BorrowedBooks[i].Id == book.Id)
                {
                    book.IsBorrowed = false;
                    // Shift array
                    for (int j = i; j < BorrowIndex - 1; j++)
                        BorrowedBooks[j] = BorrowedBooks[j + 1];
                    BorrowedBooks[BorrowIndex - 1] = null;
                    BorrowIndex--;
                    Console.WriteLine($"{Name} returned '{book.Title}' successfully.");
                    return;
                }
            }
            Console.WriteLine($"Book '{book.Title}' not found in {Name}'s borrowed list.");
        }

        public abstract int GetMaxBorrowLimit();

        // Operator overloading: compare by number of borrowed books
        public static bool operator >(Member a, Member b) => a.BorrowIndex > b.BorrowIndex;
        public static bool operator <(Member a, Member b) => a.BorrowIndex < b.BorrowIndex;

        // Operator overloading: total borrowed books combined
        public static int operator +(Member a, Member b) => a.BorrowIndex + b.BorrowIndex;
    }
}