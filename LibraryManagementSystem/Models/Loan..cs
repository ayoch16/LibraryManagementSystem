using LibraryManagementSystem.Enums;
using System;

namespace LibraryManagementSystem.Models
{
    enum LoanStatus
    {
        Borrowed,
        Returned,
        Overdue
    }

    public class Loan
    {
        public int Id { get; set; }

        
        public int BookId { get; set; }
        public Book Book { get; set; }

        public int MemberId { get; set; }
        public Member Member { get; set; }

        // التواريخ
        public DateTime LoanDate { get; set; }      
        public DateTime DueDate { get; set; }       
        public DateTime? ReturnDate { get; set; }  

        // Status
        public LoanStatus Status { get; set; }
    }
}
