# library-project

Small .NET Framework (4.6.1) ConsoleApp + EF6 exercise.

Features:
- 4 POCO classes: User, Project, TaskItem, Tag
- Datatypes: Guid, int, string, DateTime, decimal, bool, enum, byte[]
- Relations: User (1) -> Project (many), Project (1) -> TaskItem (many), Project <-> Tag (many-to-many)
- EF6 Code First + Migrations
- DB name: `library-project`

## Setup

1. Open solution in Visual Studio 2015 (or newer).
2. Install EntityFramework 6.4.4 via NuGet:
