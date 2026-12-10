namespace RefugioAnimal.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgregarArticulosInventario : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ArticulosInventario",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        Nombre = c.String(nullable: false, maxLength: 150),
                        Categoria = c.String(nullable: false, maxLength: 80),
                        UnidadMedida = c.String(nullable: false, maxLength: 30),
                        StockActual = c.Decimal(nullable: false, precision: 18, scale: 2),
                        StockMinimo = c.Decimal(nullable: false, precision: 18, scale: 2),
                        EstaActivo = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.Id);
            
        }
        
        public override void Down()
        {
            DropTable("dbo.ArticulosInventario");
        }
    }
}
