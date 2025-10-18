using System;

namespace library_project.Models
{
    public enum PriorityLevel { Low = 0, Medium = 1, High = 2 }

    public class TaskItem
    {
        public int Id { get; set; }                 // int
        public string Title { get; set; }           // string
        public string Details { get; set; }         // string
        public DateTime? DueDate { get; set; }      // nullable DateTime
        public decimal EstimatedHours { get; set; } // decimal
        public PriorityLevel Priority { get; set; } // enum
        public bool Done { get; set; }              // bool

        // FK to Project (one-to-many)
        public int ProjectId { get; set; }
        public virtual Project Project { get; set; }

        public byte[] Attachment { get; set; }      // byte[] (file-like)
    }
}
