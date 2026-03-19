using System;
namespace LibrarySystem
{
    public class StudentMember : Member, IFineCalculator
    {
        public StudentMember(int id, string name, string phone)
            : base(id, name, phone)
        {
        }

        public override int GetMaxBorrowLimit()
        {
            return 3;
        }

        public double CalculateFine(int daysLate)
        {
            // Student fine: 0.5 per day late
            return daysLate * 0.5;
        }
    }
}