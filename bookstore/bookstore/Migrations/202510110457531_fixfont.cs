namespace bookstore.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class fixfont : DbMigration
    {
        public override void Up()
        {
            Sql(@"
                UPDATE Products SET Description = N'Kiệt tác khoa học viễn tưởng về sa mạc Arrakis, gia tộc Atreides và gia vị melange. Cuốn sách đã định hình thể loại khoa học viễn tưởng hiện đại.' WHERE ProductCode = 'BOOK001';
                
                UPDATE Products SET Description = N'Khoa học, lịch sử và cuộc chơi giữa các nền văn minh. Tác phẩm đoạt giải Hugo đầu tiên của tác giả châu Á.' WHERE ProductCode = 'BOOK002';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu đến Núi Cô Độc cùng Bilbo và nhóm lùn. Câu chuyện về hành trình đầy thử thách và những cuộc gặp gỡ kỳ diệu.' WHERE ProductCode = 'BOOK003';
                
                UPDATE Products SET Description = N'Phản địa đàng về kiểm soát tư tưởng và giám sát toàn diện trong xã hội tương lai. Tác phẩm cảnh báo về sự nguy hiểm của chế độ độc tài.' WHERE ProductCode = 'BOOK004';
                
                UPDATE Products SET Description = N'Tình người giữa chiến tranh và cuốn sách bị đánh cắp bởi Liesel. Câu chuyện cảm động về sức mạnh của tình yêu và hy vọng.' WHERE ProductCode = 'BOOK005';
                
                UPDATE Products SET Description = N'Hiện thực huyền ảo về gia tộc Buendía ở Macondo. Kiệt tác văn học Mỹ Latinh với những câu chuyện đầy ma thuật và bi kịch.' WHERE ProductCode = 'BOOK006';
                
                UPDATE Products SET Description = N'Bộ ba Foundation - tác phẩm kinh điển về tâm lý học lịch sử và sự sụp đổ của đế chế.' WHERE ProductCode = 'BOOK007';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu không gian với những sinh vật ngoài hành tinh và công nghệ tiên tiến.' WHERE ProductCode = 'BOOK008';
                
                UPDATE Products SET Description = N'Tiểu thuyết giả tưởng về thế giới phép thuật và cuộc chiến giữa thiện và ác.' WHERE ProductCode = 'BOOK009';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Harry Potter trong năm học đầu tiên tại Hogwarts.' WHERE ProductCode = 'BOOK010';
                
                UPDATE Products SET Description = N'Cuộc chiến giữa các gia tộc phép thuật và sự trở lại của Voldemort.' WHERE ProductCode = 'BOOK011';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu cuối cùng của Harry Potter trong cuộc chiến với Voldemort.' WHERE ProductCode = 'BOOK012';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc cách mạng và sự đàn áp trong xã hội tương lai.' WHERE ProductCode = 'BOOK013';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Dorothy trong vùng đất Oz đầy màu sắc và phép thuật.' WHERE ProductCode = 'BOOK014';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc chiến tranh và hòa bình trong thời kỳ Napoleon.' WHERE ProductCode = 'BOOK015';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Alice trong thế giới kỳ lạ dưới lòng đất.' WHERE ProductCode = 'BOOK016';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc cách mạng và sự đàn áp trong xã hội tương lai.' WHERE ProductCode = 'BOOK017';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Bilbo Baggins trong cuộc hành trình đến Erebor.' WHERE ProductCode = 'BOOK018';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Frodo Baggins trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK019';
                
                UPDATE Products SET Description = N'Cuộc chiến cuối cùng trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK020';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Frodo Baggins trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK021';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc cách mạng và sự đàn áp trong xã hội tương lai.' WHERE ProductCode = 'BOOK022';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Dorothy trong vùng đất Oz đầy màu sắc và phép thuật.' WHERE ProductCode = 'BOOK023';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc chiến tranh và hòa bình trong thời kỳ Napoleon.' WHERE ProductCode = 'BOOK024';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Alice trong thế giới kỳ lạ dưới lòng đất.' WHERE ProductCode = 'BOOK025';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc cách mạng và sự đàn áp trong xã hội tương lai.' WHERE ProductCode = 'BOOK026';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Bilbo Baggins trong cuộc hành trình đến Erebor.' WHERE ProductCode = 'BOOK027';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Frodo Baggins trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK028';
                
                UPDATE Products SET Description = N'Cuộc chiến cuối cùng trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK029';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Frodo Baggins trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK030';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc cách mạng và sự đàn áp trong xã hội tương lai.' WHERE ProductCode = 'BOOK031';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Dorothy trong vùng đất Oz đầy màu sắc và phép thuật.' WHERE ProductCode = 'BOOK032';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc chiến tranh và hòa bình trong thời kỳ Napoleon.' WHERE ProductCode = 'BOOK033';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Alice trong thế giới kỳ lạ dưới lòng đất.' WHERE ProductCode = 'BOOK034';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về cuộc cách mạng và sự đàn áp trong xã hội tương lai.' WHERE ProductCode = 'BOOK035';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Bilbo Baggins trong cuộc hành trình đến Erebor.' WHERE ProductCode = 'BOOK036';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Frodo Baggins trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK037';
                
                UPDATE Products SET Description = N'Cuộc chiến cuối cùng trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK038';
                
                UPDATE Products SET Description = N'Cuộc phiêu lưu của Frodo Baggins trong cuộc hành trình phá hủy Nhẫn Chủ.' WHERE ProductCode = 'BOOK039';
                
                UPDATE Products SET Description = N'Tiểu thuyết kinh điển về gia đình Karamazov và tội ác.' WHERE ProductCode = 'BOOK040';
            ");
        }
        
        public override void Down()
        {
        }
    }
}
