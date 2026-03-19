namespace bookstore.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class web : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Orders", "ShippingDistrict", c => c.String(nullable: false, maxLength: 100));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Orders", "ShippingDistrict", c => c.String(maxLength: 100));
        }
    }
}
