namespace bookstore.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class addphoto : DbMigration
    {
        public override void Up()
        {
            // Cập nhật đường dẫn ảnh cho các sách
            Sql(@"
                UPDATE Products SET Images = '/Content/assets/img/Foundation.jpg' WHERE ProductCode = 'BOOK007';
                UPDATE Products SET Images = '/Content/assets/img/The_Martian.jpg' WHERE ProductCode = 'BOOK008';
                UPDATE Products SET Images = '/Content/assets/img/Neuromancer.jpg' WHERE ProductCode = 'BOOK009';
                UPDATE Products SET Images = '/Content/assets/img/The_Lord_of_the_Rings.jpg' WHERE ProductCode = 'BOOK013';
                UPDATE Products SET Images = '/Content/assets/img/The_Left_Hand_of_Darkness.jpg' WHERE ProductCode = 'BOOK010';
                UPDATE Products SET Images = '/Content/assets/img/Snow_Crash.jpg' WHERE ProductCode = 'BOOK011';
                UPDATE Products SET Images = '/Content/assets/img/Hyperion.jpg' WHERE ProductCode = 'BOOK012';
                UPDATE Products SET Images = '/Content/assets/img/A_Game_of_Thrones.jpg' WHERE ProductCode = 'BOOK014';
                UPDATE Products SET Images = '/Content/assets/img/The_Name_of_the_Wind.jpg' WHERE ProductCode = 'BOOK015';
                UPDATE Products SET Images = '/Content/assets/img/Mistborn.jpg' WHERE ProductCode = 'BOOK016';
                UPDATE Products SET Images = '/Content/assets/img/The_Wheel_of_Time.jpg' WHERE ProductCode = 'BOOK017';
                UPDATE Products SET Images = '/Content/assets/img/The_Way_of_Kings.jpg' WHERE ProductCode = 'BOOK018';
                UPDATE Products SET Images = '/Content/assets/img/To_Kill_a_Mockingbird.jpg' WHERE ProductCode = 'BOOK019';
                UPDATE Products SET Images = '/Content/assets/img/The_Great_Gatsby.jpg' WHERE ProductCode = 'BOOK020';
                UPDATE Products SET Images = '/Content/assets/img/Pride_and_Prejudice.jpg' WHERE ProductCode = 'BOOK021';
                UPDATE Products SET Images = '/Content/assets/img/The_Catcher_in_the_Rye.jpg' WHERE ProductCode = 'BOOK022';
                UPDATE Products SET Images = '/Content/assets/img/The_Kite_Runner.jpg' WHERE ProductCode = 'BOOK023';
                UPDATE Products SET Images = '/Content/assets/img/The_Handmaid''s_Tale.jpg' WHERE ProductCode = 'BOOK024';
                UPDATE Products SET Images = '/Content/assets/img/The_Shining.jpg' WHERE ProductCode = 'BOOK025';
                UPDATE Products SET Images = '/Content/assets/img/It.jpg' WHERE ProductCode = 'BOOK026';
                UPDATE Products SET Images = '/Content/assets/img/The_Call_of_Cthulhu.jpg' WHERE ProductCode = 'BOOK027';
                UPDATE Products SET Images = '/Content/assets/img/House_of_Leaves.jpg' WHERE ProductCode = 'BOOK028';
                UPDATE Products SET Images = '/Content/assets/img/The_Haunting_of_Hill_House.jpg' WHERE ProductCode = 'BOOK029';
                UPDATE Products SET Images = '/Content/assets/img/The_Exorcist.jpg' WHERE ProductCode = 'BOOK030';
                UPDATE Products SET Images = '/Content/assets/img/The_Murder_of_Roger_Ackroyd.jpg' WHERE ProductCode = 'BOOK031';
                UPDATE Products SET Images = '/Content/assets/img/The_Big_Sleep.jpg' WHERE ProductCode = 'BOOK032';
                UPDATE Products SET Images = '/Content/assets/img/Gone_Girl.jpg' WHERE ProductCode = 'BOOK033';
                UPDATE Products SET Images = '/Content/assets/img/The_Girl_with_the_Dragon_Tattoo.jpg' WHERE ProductCode = 'BOOK034';
                UPDATE Products SET Images = '/Content/assets/img/The_Hound_of_the_Baskervilles.jpg' WHERE ProductCode = 'BOOK035';
                UPDATE Products SET Images = '/Content/assets/img/In_the_Woods.jpg' WHERE ProductCode = 'BOOK036';
                UPDATE Products SET Images = '/Content/assets/img/War_and_Peace.jpg' WHERE ProductCode = 'BOOK037';
                UPDATE Products SET Images = '/Content/assets/img/Anna_Karenina.jpg' WHERE ProductCode = 'BOOK038';
                UPDATE Products SET Images = '/Content/assets/img/Don_Quixote.jpg' WHERE ProductCode = 'BOOK039';
                UPDATE Products SET Images = '/Content/assets/img/The_Brothers_Karamazov.jpg' WHERE ProductCode = 'BOOK040';
            ");
        }
        
        public override void Down()
        {
        }
    }
}
