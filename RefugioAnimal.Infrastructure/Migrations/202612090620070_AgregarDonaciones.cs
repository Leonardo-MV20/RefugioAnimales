namespace RefugioAnimal.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgregarDonaciones : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Donaciones",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        AdoptanteId = c.Guid(),
                        Fecha = c.DateTime(nullable: false),
                        Tipo = c.String(nullable: false, maxLength: 30),
                        Monto = c.Decimal(precision: 18, scale: 2),
                        Descripcion = c.String(maxLength: 500),
                        Observaciones = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Adoptantes", t => t.AdoptanteId)
                .Index(t => t.AdoptanteId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Donaciones", "AdoptanteId", "dbo.Adoptantes");
            DropIndex("dbo.Donaciones", new[] { "AdoptanteId" });
            DropTable("dbo.Donaciones");
        }
    }
}
