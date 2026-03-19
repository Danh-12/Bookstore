namespace bookstore.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fixphoto : DbMigration
    {
        public override void Up()
        {
            Sql(@"
                UPDATE Products SET Images = '/Content/assets/img/The_Martian.jpg' WHERE ProductCode = 'BOOK008';
                UPDATE Products SET Images = '/Content/assets/img/Neuromancer.png' WHERE ProductCode = 'BOOK009';
                UPDATE Products SET Images = '/Content/assets/img/The_Lord_of_the_Rings.png' WHERE ProductCode = 'BOOK013';
                UPDATE Products SET Images = '/Content/assets/img/To_Kill_a_Mockingbird.png' WHERE ProductCode = 'BOOK019';
                UPDATE Products SET Images = '/Content/assets/img/The_Handmaid''s_Tale.png' WHERE ProductCode = 'BOOK024';
               ");
        }
        
        public override void Down()
        {
        }
    }
}
