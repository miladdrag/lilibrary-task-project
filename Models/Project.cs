using System;
using System.Collections.Generic;

namespace library_project.Models
{
    public class Project
    {
        public int Id { get; set; }                 // int PK
        public string Title { get; set; }           // string
        public string Description { get; set; }     // string
        public decimal Budget { get; set; }         // decimal
        public DateTime CreatedOn { get; set; }     // DateTime

        // FK to User (one-to-many)
        public Guid OwnerId { get; set; }
        public virtual User Owner { get; set; }

        // One-to-many: Project -> Tasks
        public virtual ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();

        // Many-to-many: Project <-> Tag
        public virtual ICollection<Tag> Tags { get; set; } = new List<Tag>();
    }
}
