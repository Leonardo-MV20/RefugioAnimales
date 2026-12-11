namespace RefugioAnimal.Infrastructure.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AgregarMovimientosInventario : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.MovimientosInventario",
                c => new
                    {
                        Id = c.Guid(nullable: false),
                        ArticuloInventarioId = c.Guid(nullable: false),
                        Fecha = c.DateTime(nullable: false),
                        TipoMovimiento = c.String(nullable: false, maxLength: 30),
                        Cantidad = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Motivo = c.String(maxLength: 250),
                        Observaciones = c.String(maxLength: 500),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.ArticulosInventario", t => t.ArticuloInventarioId)
                .Index(t => t.ArticuloInventarioId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.MovimientosInventario", "ArticuloInventarioId", "dbo.ArticulosInventario");
            DropIndex("dbo.MovimientosInventario", new[] { "ArticuloInventarioId" });
            DropTable("dbo.MovimientosInventario");
        }
    }
}
