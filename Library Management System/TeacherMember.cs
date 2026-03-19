using System;
namespace LibrarySystem
{
    public class TeacherMember : Member, IFineCalculator
    {
        public TeacherMember(int id, string name, string phone)
            : base(id, name, phone)
        {
        }

        public override int GetMaxBorrowLimit()
        {
            return 5;
        }

        public double CalculateFine(int daysLate)
        {
            // Teacher fine: 1.0 per day late
            return daysLate * 1.0;
        }
    }
}