using System;
using System.Collections.Generic;

namespace library_project.Models
{
    public class User
    {
        public Guid Id { get; set; }                 // Guid
        public string FullName { get; set; }        // string
        public string Email { get; set; }           // string
        public byte[] Avatar { get; set; }          // byte[] (binary)
        public DateTime CreatedAt { get; set; }     // DateTime
        public bool IsActive { get; set; }          // bool

        // Navigation 1-to-many: User -> Projects
        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
