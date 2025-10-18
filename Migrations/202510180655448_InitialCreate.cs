using System;
using System.Data.Entity.Migrations;

namespace library_project.Migrations
{
    public partial class InitialCreate : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.User",
                c => new
                {
                    Id = c.Guid(nullable: false),
                    FullName = c.String(),
                    Email = c.String(),
                    Avatar = c.Binary(),
                    CreatedAt = c.DateTime(nullable: false),
                    IsActive = c.Boolean(nullable: false),
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.Project",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Title = c.String(),
                    Description = c.String(),
                    Budget = c.Decimal(nullable: false, precision: 18, scale: 2),
                    CreatedOn = c.DateTime(nullable: false),
                    OwnerId = c.Guid(nullable: false),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.User", t => t.OwnerId, cascadeDelete: true)
                .Index(t => t.OwnerId);

            CreateTable(
                "dbo.TaskItem",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Title = c.String(),
                    Details = c.String(),
                    DueDate = c.DateTime(),
                    EstimatedHours = c.Decimal(nullable: false, precision: 18, scale: 2),
                    Priority = c.Int(nullable: false),
                    Done = c.Boolean(nullable: false),
                    ProjectId = c.Int(nullable: false),
                    Attachment = c.Binary(),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Project", t => t.ProjectId, cascadeDelete: true)
                .Index(t => t.ProjectId);

            CreateTable(
                "dbo.Tag",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    Name = c.String(),
                })
                .PrimaryKey(t => t.Id);

            CreateTable(
                "dbo.ProjectTag",
                c => new
                {
                    ProjectId = c.Int(nullable: false),
                    TagId = c.Int(nullable: false),
                })
                .PrimaryKey(t => new { t.ProjectId, t.TagId })
                .ForeignKey("dbo.Project", t => t.ProjectId, cascadeDelete: true)
                .ForeignKey("dbo.Tag", t => t.TagId, cascadeDelete: true)
                .Index(t => t.ProjectId)
                .Index(t => t.TagId);
        }

        public override void Down()
        {
            DropForeignKey("dbo.ProjectTag", "TagId", "dbo.Tag");
            DropForeignKey("dbo.ProjectTag", "ProjectId", "dbo.Project");
            DropForeignKey("dbo.TaskItem", "ProjectId", "dbo.Project");
            DropForeignKey("dbo.Project", "OwnerId", "dbo.User");
            DropIndex("dbo.ProjectTag", new[] { "TagId" });
            DropIndex("dbo.ProjectTag", new[] { "ProjectId" });
            DropIndex("dbo.TaskItem", new[] { "ProjectId" });
            DropIndex("dbo.Project", new[] { "OwnerId" });
            DropTable("dbo.ProjectTag");
            DropTable("dbo.Tag");
            DropTable("dbo.TaskItem");
            DropTable("dbo.Project");
            DropTable("dbo.User");
        }
    }
}
