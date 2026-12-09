namespace RefugioAnimal.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgregarUsuarioAdoptante : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Adoptantes", "ApplicationUserId", c => c.String(maxLength: 128));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Adoptantes", "ApplicationUserId");
        }
    }
}
