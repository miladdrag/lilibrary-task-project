using System.Collections.Generic;

namespace library_project.Models
{
    public class Tag
    {
        public int Id { get; set; }                 // int
        public string Name { get; set; }            // string

        // Many-to-many navigation
        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
