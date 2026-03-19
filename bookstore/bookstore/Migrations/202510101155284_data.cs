namespace bookstore.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class data : DbMigration
    {
        public override void Up()
        {
            // Seed dữ liệu Categories
            Sql(@"
                INSERT INTO Categories (CategoryCode, CategoryName, Description, DisplayOrder, IsActive, CreatedAt, UpdatedAt)
                VALUES 
                ('CAT001', N'Khoa học viễn tưởng', N'Sách khoa học viễn tưởng', 1, 1, GETDATE(), GETDATE()),
                ('CAT002', N'Giả tưởng', N'Sách giả tưởng', 2, 1, GETDATE(), GETDATE()),
                ('CAT003', N'Văn học', N'Sách văn học', 3, 1, GETDATE(), GETDATE()),
                ('CAT004', N'Horror/Weird', N'Sách kinh dị', 4, 1, GETDATE(), GETDATE()),
                ('CAT005', N'Trinh thám', N'Sách trinh thám', 5, 1, GETDATE(), GETDATE()),
                ('CAT006', N'Kinh điển', N'Sách kinh điển', 6, 1, GETDATE(), GETDATE())
            ");
            
            // Seed dữ liệu Suppliers
            Sql(@"
                INSERT INTO Suppliers (SupplierCode, SupplierName, ContactPerson, Email, Phone, Address, IsActive, CreatedAt, UpdatedAt)
                VALUES 
                ('SUP001', N'Nhà xuất bản Kim Đồng', N'Nguyễn Văn A', 'contact@kimdong.com', '0123456789', N'Hà Nội', 1, GETDATE(), GETDATE()),
                ('SUP002', N'Nhà xuất bản Trẻ', N'Trần Thị B', 'contact@nxbtre.com', '0987654321', N'TP.HCM', 1, GETDATE(), GETDATE()),
                ('SUP003', N'Nhà xuất bản Văn học', N'Lê Văn C', 'contact@nxbvanhoc.com', '0369258147', N'Hà Nội', 1, GETDATE(), GETDATE())
            ");
            
            // Seed dữ liệu Publishers
            Sql(@"
                INSERT INTO Publishers (PublisherCode, PublisherName, ContactPerson, Email, Phone, Address, IsActive, CreatedAt, UpdatedAt)
                VALUES 
                ('PUB001', 'Penguin Random House', 'John Smith', 'contact@penguin.com', '+1-555-0123', 'New York, USA', 1, GETDATE(), GETDATE()),
                ('PUB002', 'HarperCollins', 'Jane Doe', 'contact@harpercollins.com', '+1-555-0456', 'New York, USA', 1, GETDATE(), GETDATE()),
                ('PUB003', 'Simon & Schuster', 'Bob Johnson', 'contact@simonandschuster.com', '+1-555-0789', 'New York, USA', 1, GETDATE(), GETDATE())
            ");
            
            // Seed dữ liệu Authors (36 tác giả) - Không có BirthDate để tránh lỗi datetime
            Sql(@"
                INSERT INTO Authors (AuthorCode, AuthorName, Biography, Nationality, Email, Website, Photo, IsActive, CreatedAt, UpdatedAt)
                VALUES 
                ('AUTH001', 'Frank Herbert', 'Tác giả nổi tiếng với bộ tiểu thuyết Dune', 'American', 'frank@dune.com', 'www.dune.com', '/Content/assets/img/authors/frank_herbert.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH002', 'Liu Cixin', 'Nhà văn khoa học viễn tưởng Trung Quốc', 'Chinese', 'liu@threebody.com', 'www.threebody.com', '/Content/assets/img/authors/liu_cixin.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH003', 'J. R. R. Tolkien', 'Tác giả của The Hobbit và The Lord of the Rings', 'British', 'tolkien@middleearth.com', 'www.tolkien.com', '/Content/assets/img/authors/tolkien.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH004', 'George Orwell', 'Nhà văn Anh nổi tiếng với 1984 và Animal Farm', 'British', 'orwell@1984.com', 'www.orwell.com', '/Content/assets/img/authors/orwell.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH005', 'Markus Zusak', 'Tác giả người Úc', 'Australian', 'markus@bookthief.com', 'www.markuszusak.com', '/Content/assets/img/authors/zusak.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH006', 'G. G. Márquez', 'Nhà văn Colombia, giải Nobel Văn học', 'Colombian', 'marquez@macondo.com', 'www.marquez.com', '/Content/assets/img/authors/marquez.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH007', 'Isaac Asimov', 'Tác giả khoa học viễn tưởng với bộ Foundation', 'American', 'asimov@foundation.com', 'www.asimov.com', '/Content/assets/img/authors/asimov.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH008', 'Andy Weir', 'Tác giả của The Martian', 'American', 'andy@martian.com', 'www.andyweir.com', '/Content/assets/img/authors/weir.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH009', 'William Gibson', 'Tác giả cyberpunk với Neuromancer', 'American', 'gibson@cyberpunk.com', 'www.williamgibson.com', '/Content/assets/img/authors/gibson.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH010', 'Ursula K. Le Guin', 'Tác giả khoa học viễn tưởng và giả tưởng', 'American', 'ursula@leguin.com', 'www.ursulakleguin.com', '/Content/assets/img/authors/leguin.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH011', 'Neal Stephenson', 'Tác giả cyberpunk với Snow Crash', 'American', 'neal@snowcrash.com', 'www.nealstephenson.com', '/Content/assets/img/authors/stephenson.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH012', 'Dan Simmons', 'Tác giả khoa học viễn tưởng với Hyperion', 'American', 'dan@hyperion.com', 'www.dansimmons.com', '/Content/assets/img/authors/simmons.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH013', 'George R. R. Martin', 'Tác giả của A Song of Ice and Fire', 'American', 'grrm@westeros.com', 'www.georgerrmartin.com', '/Content/assets/img/authors/martin.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH014', 'Patrick Rothfuss', 'Tác giả của The Name of the Wind', 'American', 'patrick@kingkiller.com', 'www.patrickrothfuss.com', '/Content/assets/img/authors/rothfuss.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH015', 'Brandon Sanderson', 'Tác giả giả tưởng với Mistborn và Stormlight Archive', 'American', 'brandon@cosmere.com', 'www.brandonsanderson.com', '/Content/assets/img/authors/sanderson.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH016', 'Robert Jordan', 'Tác giả của The Wheel of Time', 'American', 'robert@wheeloftime.com', 'www.robertjordan.com', '/Content/assets/img/authors/jordan.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH017', 'Harper Lee', 'Tác giả của To Kill a Mockingbird', 'American', 'harper@mockingbird.com', 'www.harperlee.com', '/Content/assets/img/authors/lee.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH018', 'F. Scott Fitzgerald', 'Tác giả của The Great Gatsby', 'American', 'fitzgerald@gatsby.com', 'www.fscottfitzgerald.com', '/Content/assets/img/authors/fitzgerald.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH019', 'Jane Austen', 'Tác giả của Pride and Prejudice', 'British', 'jane@austen.com', 'www.janeausten.com', '/Content/assets/img/authors/austen.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH020', 'J.D. Salinger', 'Tác giả của The Catcher in the Rye', 'American', 'salinger@rye.com', 'www.jdsalinger.com', '/Content/assets/img/authors/salinger.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH021', 'Khaled Hosseini', 'Tác giả của The Kite Runner', 'Afghan-American', 'khaled@kiterunner.com', 'www.khaledhosseini.com', '/Content/assets/img/authors/hosseini.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH022', 'Margaret Atwood', 'Tác giả của The Handmaid''s Tale', 'Canadian', 'margaret@handmaid.com', 'www.margaretatwood.com', '/Content/assets/img/authors/atwood.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH023', 'Stephen King', 'Tác giả kinh dị với The Shining và It', 'American', 'stephen@king.com', 'www.stephenking.com', '/Content/assets/img/authors/king.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH024', 'H.P. Lovecraft', 'Tác giả kinh dị với The Call of Cthulhu', 'American', 'lovecraft@cthulhu.com', 'www.hplovecraft.com', '/Content/assets/img/authors/lovecraft.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH025', 'Mark Z. Danielewski', 'Tác giả kinh dị thực nghiệm với House of Leaves', 'American', 'mark@houseofleaves.com', 'www.markzdanielewski.com', '/Content/assets/img/authors/danielewski.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH026', 'Shirley Jackson', 'Tác giả kinh dị với The Haunting of Hill House', 'American', 'shirley@hillhouse.com', 'www.shirleyjackson.com', '/Content/assets/img/authors/jackson.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH027', 'William Peter Blatty', 'Tác giả của The Exorcist', 'American', 'blatty@exorcist.com', 'www.williampeterblatty.com', '/Content/assets/img/authors/blatty.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH028', 'Agatha Christie', 'Nữ hoàng trinh thám với The Murder of Roger Ackroyd', 'British', 'agatha@christie.com', 'www.agathachristie.com', '/Content/assets/img/authors/christie.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH029', 'Raymond Chandler', 'Tác giả trinh thám noir với The Big Sleep', 'American', 'raymond@chandler.com', 'www.raymondchandler.com', '/Content/assets/img/authors/chandler.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH030', 'Gillian Flynn', 'Tác giả trinh thám tâm lý với Gone Girl', 'American', 'gillian@gonegirl.com', 'www.gillianflynn.com', '/Content/assets/img/authors/flynn.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH031', 'Stieg Larsson', 'Tác giả trinh thám với The Girl with the Dragon Tattoo', 'Swedish', 'stieg@dragon.com', 'www.stieglarsson.com', '/Content/assets/img/authors/larsson.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH032', 'Arthur Conan Doyle', 'Tác giả của Sherlock Holmes', 'British', 'arthur@sherlock.com', 'www.arthurconandoyle.com', '/Content/assets/img/authors/doyle.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH033', 'Tana French', 'Tác giả trinh thám với In the Woods', 'Irish', 'tana@woods.com', 'www.tanafrench.com', '/Content/assets/img/authors/french.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH034', 'Leo Tolstoy', 'Tác giả kinh điển với War and Peace và Anna Karenina', 'Russian', 'leo@tolstoy.com', 'www.leotolstoy.com', '/Content/assets/img/authors/tolstoy.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH035', 'Miguel de Cervantes', 'Tác giả của Don Quixote', 'Spanish', 'cervantes@quixote.com', 'www.cervantes.com', '/Content/assets/img/authors/cervantes.jpg', 1, GETDATE(), GETDATE()),
                ('AUTH036', 'Fyodor Dostoevsky', 'Tác giả kinh điển với The Brothers Karamazov', 'Russian', 'fyodor@karamazov.com', 'www.dostoevsky.com', '/Content/assets/img/authors/dostoevsky.jpg', 1, GETDATE(), GETDATE())
            ");
            
            // Seed dữ liệu Products (40 cuốn sách) - Không có PublicationDate để tránh lỗi datetime
            Sql(@"
                INSERT INTO Products (ProductCode, ProductName, ISBN, Images, CategoryId, SupplierId, PublisherId, Description, ShortDescription, ProductPrice, SalePrice, Pages, Language, Weight, Dimensions, IsActive, IsFeatured, ViewCount, CreatedAt, UpdatedAt)
                VALUES 
                -- Khoa học viễn tưởng (8 cuốn)
                ('BOOK001', 'Dune (Deluxe Edition)', '9780593099322', '/Content/assets/img/Dune.jpg', 
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT001'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Kiệt tác khoa học viễn tưởng về sa mạc Arrakis, gia tộc Atreides và gia vị melange. Cuốn sách đã định hình thể loại khoa học viễn tưởng hiện đại.',
                 'Kiệt tác SF về sa mạc Arrakis và gia tộc Atreides.',
                 350000, 320000, 688, 'Tiếng Anh', 0.8, '15.2 x 23.5 x 4.4 cm', 1, 1, 1250, GETDATE(), GETDATE()),
                
                ('BOOK002', 'The Three-Body Problem', '9780765382030', '/Content/assets/img/The_Three_Body_Problem.jpg',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT001'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Khoa học, lịch sử và cuộc chơi giữa các nền văn minh. Tác phẩm đoạt giải Hugo đầu tiên của tác giả châu Á.',
                 'Tín hiệu ngoài không gian & nền văn minh Trisolaris.',
                 299000, 279000, 302, 'Tiếng Anh', 0.5, '13.3 x 20.3 x 2.5 cm', 1, 1, 980, GETDATE(), GETDATE()),
                
                ('BOOK007', 'Foundation', '9780553293357', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT001'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Bộ tiểu thuyết khoa học viễn tưởng kinh điển về tương lai của nhân loại và sự sụp đổ của đế chế.',
                 'Khoa học viễn tưởng về tương lai nhân loại.',
                 280000, 260000, 244, 'Tiếng Anh', 0.3, '10.7 x 17.8 x 1.8 cm', 1, 0, 450, GETDATE(), GETDATE()),
                
                ('BOOK008', 'The Martian', '9780553418026', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT001'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện về một phi hành gia bị bỏ lại trên sao Hỏa và cuộc chiến sinh tồn đầy kịch tính.',
                 'Cuộc chiến sinh tồn trên sao Hỏa.',
                 320000, 300000, 369, 'Tiếng Anh', 0.4, '13.0 x 20.3 x 2.5 cm', 1, 1, 1200, GETDATE(), GETDATE()),
                
                ('BOOK009', 'Neuromancer', '9780441569595', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT001'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết cyberpunk kinh điển về hacker và trí tuệ nhân tạo, định nghĩa thể loại cyberpunk.',
                 'Cyberpunk về hacker và AI.',
                 290000, 270000, 271, 'Tiếng Anh', 0.3, '10.8 x 17.8 x 2.0 cm', 1, 0, 680, GETDATE(), GETDATE()),
                
                ('BOOK010', 'The Left Hand of Darkness', '9780441478125', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT001'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Khám phá về giới tính và xã hội trên hành tinh Gethen, một tác phẩm tiên phong về giới tính.',
                 'Khám phá về giới tính và xã hội.',
                 310000, 290000, 304, 'Tiếng Anh', 0.4, '12.9 x 19.8 x 2.2 cm', 1, 0, 520, GETDATE(), GETDATE()),
                
                ('BOOK011', 'Snow Crash', '9780553380958', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT001'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết cyberpunk về virus máy tính và thần thoại Sumer trong thế giới ảo.',
                 'Cyberpunk về virus và thần thoại.',
                 300000, 280000, 440, 'Tiếng Anh', 0.5, '13.2 x 20.3 x 2.8 cm', 1, 0, 750, GETDATE(), GETDATE()),
                
                ('BOOK012', 'Hyperion', '9780553283686', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT001'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Bộ tiểu thuyết khoa học viễn tưởng về hành trình đến Hyperion và những bí mật của Shrike.',
                 'Hành trình đến hành tinh Hyperion.',
                 350000, 330000, 482, 'Tiếng Anh', 0.6, '13.0 x 20.3 x 3.0 cm', 1, 1, 890, GETDATE(), GETDATE()),
                
                -- Giả tưởng (7 cuốn)
                ('BOOK003', 'The Hobbit', '9780345339683', '/Content/assets/img/The_Hobbit.jpg',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT002'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Cuộc phiêu lưu đến Núi Cô Độc cùng Bilbo và nhóm lùn, tiền truyện của The Lord of the Rings.',
                 'Hành trình của Bilbo cùng nhóm lùn tới núi cô độc.',
                 280000, 250000, 320, 'Tiếng Anh', 0.4, '12.9 x 19.8 x 2.3 cm', 1, 1, 1150, GETDATE(), GETDATE()),
                
                ('BOOK013', 'The Lord of the Rings', '9780544003415', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT002'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Bộ tiểu thuyết giả tưởng kinh điển về cuộc chiến giành lại chiếc nhẫn và số phận của Middle-earth.',
                 'Cuộc chiến giành lại chiếc nhẫn.',
                 450000, 420000, 1216, 'Tiếng Anh', 1.2, '15.2 x 23.5 x 5.5 cm', 1, 1, 2500, GETDATE(), GETDATE()),
                
                ('BOOK014', 'A Game of Thrones', '9780553588484', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT002'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Cuốn đầu tiên trong bộ A Song of Ice and Fire, câu chuyện về các gia tộc Westeros.',
                 'Cuốn đầu của A Song of Ice and Fire.',
                 380000, 360000, 694, 'Tiếng Anh', 0.8, '15.2 x 23.5 x 4.0 cm', 1, 1, 1800, GETDATE(), GETDATE()),
                
                ('BOOK015', 'The Name of the Wind', '9780756404079', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT002'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện về Kvothe, nhạc sĩ và pháp sư huyền thoại trong thế giới giả tưởng.',
                 'Câu chuyện về Kvothe, pháp sư huyền thoại.',
                 320000, 300000, 662, 'Tiếng Anh', 0.7, '13.0 x 20.3 x 3.5 cm', 1, 0, 1100, GETDATE(), GETDATE()),
                
                ('BOOK016', 'Mistborn: The Final Empire', '9780765311788', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT002'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Cuốn đầu tiên trong bộ Mistborn về Vin và Kelsier trong thế giới Scadrial.',
                 'Cuốn đầu của bộ Mistborn.',
                 300000, 280000, 541, 'Tiếng Anh', 0.6, '13.0 x 20.3 x 3.2 cm', 1, 0, 950, GETDATE(), GETDATE()),
                
                ('BOOK017', 'The Wheel of Time', '9780812511819', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT002'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Cuốn đầu tiên trong bộ The Wheel of Time về Rand al''Thor và cuộc chiến chống lại Dark One.',
                 'Cuốn đầu của bộ The Wheel of Time.',
                 350000, 330000, 814, 'Tiếng Anh', 0.9, '13.0 x 20.3 x 4.2 cm', 1, 1, 1300, GETDATE(), GETDATE()),
                
                ('BOOK018', 'The Way of Kings', '9780765326355', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT002'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Cuốn đầu tiên trong bộ The Stormlight Archive về Kaladin và Shallan trên Roshar.',
                 'Cuốn đầu của The Stormlight Archive.',
                 400000, 380000, 1007, 'Tiếng Anh', 1.1, '15.2 x 23.5 x 4.8 cm', 1, 1, 1600, GETDATE(), GETDATE()),
                
                -- Văn học (8 cuốn)
                ('BOOK004', '1984', '9780451524935', '/Content/assets/img/1984.jpg',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Phản địa đàng về kiểm soát tư tưởng và giám sát toàn diện trong xã hội tương lai.',
                 'Phản địa đàng về kiểm soát tư tưởng.',
                 190000, 170000, 328, 'Tiếng Anh', 0.3, '10.8 x 17.8 x 2.0 cm', 1, 1, 2100, GETDATE(), GETDATE()),
                
                ('BOOK005', 'The Book Thief', '9780375842207', '/Content/assets/img/The_Book_Thief.jpg',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tình người giữa chiến tranh và cuốn sách bị đánh cắp bởi Liesel trong thời Đức Quốc Xã.',
                 'Câu chuyện thời Đức Quốc Xã qua lời kể của Tử Thần.',
                 260000, 240000, 552, 'Tiếng Anh', 0.6, '13.0 x 20.3 x 3.2 cm', 1, 1, 890, GETDATE(), GETDATE()),
                
                ('BOOK006', 'One Hundred Years of Solitude', '9780060883287', '/Content/assets/img/One_Hundred_Years_of_Solitude.jpg',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Hiện thực huyền ảo về gia tộc Buendía ở Macondo qua một thế kỷ.',
                 'Hiện thực huyền ảo ở thị trấn Macondo.',
                 320000, 300000, 417, 'Tiếng Anh', 0.5, '13.2 x 20.3 x 2.8 cm', 1, 1, 750, GETDATE(), GETDATE()),
                
                ('BOOK019', 'To Kill a Mockingbird', '9780061120084', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện về Scout Finch và cha cô trong thời kỳ phân biệt chủng tộc ở Alabama.',
                 'Câu chuyện về phân biệt chủng tộc ở Alabama.',
                 250000, 230000, 281, 'Tiếng Anh', 0.3, '10.8 x 17.8 x 2.0 cm', 1, 1, 1900, GETDATE(), GETDATE()),
                
                ('BOOK020', 'The Great Gatsby', '9780743273565', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện về Jay Gatsby và giấc mơ Mỹ trong thập niên 1920.',
                 'Câu chuyện về Jay Gatsby và giấc mơ Mỹ.',
                 220000, 200000, 180, 'Tiếng Anh', 0.2, '10.8 x 17.8 x 1.5 cm', 1, 0, 1500, GETDATE(), GETDATE()),
                
                ('BOOK021', 'Pride and Prejudice', '9780141439518', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện tình yêu giữa Elizabeth Bennet và Mr. Darcy trong xã hội Anh thế kỷ 19.',
                 'Câu chuyện tình yêu kinh điển của Jane Austen.',
                 200000, 180000, 432, 'Tiếng Anh', 0.4, '12.9 x 19.8 x 2.5 cm', 1, 0, 2200, GETDATE(), GETDATE()),
                
                ('BOOK022', 'The Catcher in the Rye', '9780316769174', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện về Holden Caulfield và cuộc khủng hoảng tuổi teen trong xã hội Mỹ.',
                 'Câu chuyện về cuộc khủng hoảng tuổi teen.',
                 230000, 210000, 277, 'Tiếng Anh', 0.3, '10.8 x 17.8 x 2.0 cm', 1, 0, 1800, GETDATE(), GETDATE()),
                
                ('BOOK023', 'The Kite Runner', '9781594631931', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện về tình bạn và sự chuộc lỗi ở Afghanistan qua nhiều thập kỷ.',
                 'Câu chuyện về tình bạn và sự chuộc lỗi.',
                 280000, 260000, 371, 'Tiếng Anh', 0.4, '13.0 x 20.3 x 2.5 cm', 1, 1, 1400, GETDATE(), GETDATE()),
                
                ('BOOK024', 'The Handmaid''s Tale', '9780385490818', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT003'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện về Offred trong xã hội Gilead tương lai, một dystopian kinh điển.',
                 'Dystopian về xã hội Gilead.',
                 270000, 250000, 311, 'Tiếng Anh', 0.4, '13.0 x 20.3 x 2.3 cm', 1, 1, 1200, GETDATE(), GETDATE()),
                
                -- Horror/Weird (6 cuốn)
                ('BOOK025', 'The Shining', '9780307743657', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT004'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện kinh dị về gia đình Torrance tại khách sạn Overlook và những hồn ma.',
                 'Kinh dị về khách sạn Overlook.',
                 300000, 280000, 447, 'Tiếng Anh', 0.5, '13.0 x 20.3 x 2.8 cm', 1, 1, 1600, GETDATE(), GETDATE()),
                
                ('BOOK026', 'It', '9781501142970', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT004'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện về Pennywise và nhóm Losers Club ở Derry, một trong những tác phẩm kinh dị kinh điển.',
                 'Kinh dị về Pennywise ở Derry.',
                 450000, 420000, 1138, 'Tiếng Anh', 1.3, '15.2 x 23.5 x 5.8 cm', 1, 1, 2000, GETDATE(), GETDATE()),
                
                ('BOOK027', 'The Call of Cthulhu', '9780486284414', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT004'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Truyện ngắn kinh dị về Cthulhu và các thực thể cổ xưa trong vũ trụ Lovecraft.',
                 'Kinh dị về Cthulhu và thực thể cổ xưa.',
                 150000, 130000, 64, 'Tiếng Anh', 0.1, '10.8 x 17.8 x 0.8 cm', 1, 0, 800, GETDATE(), GETDATE()),
                
                ('BOOK028', 'House of Leaves', '9780375703768', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT004'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết kinh dị thực nghiệm về ngôi nhà bí ẩn với cấu trúc độc đáo.',
                 'Kinh dị thực nghiệm về ngôi nhà bí ẩn.',
                 350000, 330000, 709, 'Tiếng Anh', 0.8, '13.0 x 20.3 x 4.0 cm', 1, 0, 600, GETDATE(), GETDATE()),
                
                ('BOOK029', 'The Haunting of Hill House', '9780143122357', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT004'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện kinh dị về ngôi nhà Hill House và những hồn ma ám ảnh.',
                 'Kinh dị về ngôi nhà Hill House.',
                 250000, 230000, 182, 'Tiếng Anh', 0.2, '12.9 x 19.8 x 1.5 cm', 1, 0, 900, GETDATE(), GETDATE()),
                
                ('BOOK030', 'The Exorcist', '9780061007224', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT004'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện kinh dị về việc trừ tà cho Regan MacNeil, một trong những tác phẩm kinh dị nổi tiếng nhất.',
                 'Kinh dị về việc trừ tà.',
                 280000, 260000, 385, 'Tiếng Anh', 0.4, '13.0 x 20.3 x 2.5 cm', 1, 1, 1300, GETDATE(), GETDATE()),
                
                -- Trinh thám (6 cuốn)
                ('BOOK031', 'The Murder of Roger Ackroyd', '9780062074201', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT005'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết trinh thám kinh điển của Agatha Christie với twist ending nổi tiếng.',
                 'Trinh thám kinh điển của Agatha Christie.',
                 200000, 180000, 288, 'Tiếng Anh', 0.3, '12.9 x 19.8 x 2.0 cm', 1, 0, 1100, GETDATE(), GETDATE()),
                
                ('BOOK032', 'The Big Sleep', '9780394758282', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT005'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết trinh thám noir về thám tử Philip Marlowe trong Los Angeles.',
                 'Trinh thám noir về Philip Marlowe.',
                 220000, 200000, 231, 'Tiếng Anh', 0.3, '12.9 x 19.8 x 1.8 cm', 1, 0, 800, GETDATE(), GETDATE()),
                
                ('BOOK033', 'Gone Girl', '9780307588364', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT005'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện trinh thám tâm lý về Amy Dunne biến mất và những bí mật đen tối.',
                 'Trinh thám tâm lý về Amy Dunne.',
                 300000, 280000, 415, 'Tiếng Anh', 0.5, '13.0 x 20.3 x 2.8 cm', 1, 1, 1800, GETDATE(), GETDATE()),
                
                ('BOOK034', 'The Girl with the Dragon Tattoo', '9780307949483', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT005'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện trinh thám về Mikael Blomkvist và Lisbeth Salander ở Thụy Điển.',
                 'Trinh thám về Mikael và Lisbeth.',
                 320000, 300000, 465, 'Tiếng Anh', 0.6, '13.0 x 20.3 x 3.0 cm', 1, 1, 1500, GETDATE(), GETDATE()),
                
                ('BOOK035', 'The Hound of the Baskervilles', '9780140437867', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT005'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện trinh thám kinh điển về Sherlock Holmes và con chó ma ở Dartmoor.',
                 'Trinh thám kinh điển về Sherlock Holmes.',
                 180000, 160000, 256, 'Tiếng Anh', 0.3, '12.9 x 19.8 x 1.8 cm', 1, 0, 1200, GETDATE(), GETDATE()),
                
                ('BOOK036', 'In the Woods', '9780143113492', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT005'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Câu chuyện trinh thám về thám tử Rob Ryan và vụ án ở Knocknaree.',
                 'Trinh thám về Rob Ryan và vụ án Knocknaree.',
                 280000, 260000, 429, 'Tiếng Anh', 0.5, '13.0 x 20.3 x 2.8 cm', 1, 0, 700, GETDATE(), GETDATE()),
                
                -- Kinh điển (4 cuốn)
                ('BOOK037', 'War and Peace', '9780143035008', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT006'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết kinh điển về chiến tranh và hòa bình ở Nga thời Napoleon.',
                 'Kinh điển về chiến tranh và hòa bình.',
                 500000, 480000, 1392, 'Tiếng Anh', 1.5, '15.2 x 23.5 x 6.5 cm', 1, 1, 800, GETDATE(), GETDATE()),
                
                ('BOOK038', 'Anna Karenina', '9780143035008', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT006'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết kinh điển về Anna Karenina và tình yêu trong xã hội Nga thế kỷ 19.',
                 'Kinh điển về Anna Karenina và tình yêu.',
                 450000, 430000, 864, 'Tiếng Anh', 1.0, '15.2 x 23.5 x 4.8 cm', 1, 1, 900, GETDATE(), GETDATE()),
                
                ('BOOK039', 'Don Quixote', '9780060934347', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT006'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết kinh điển về Don Quixote và Sancho Panza, một trong những tác phẩm vĩ đại nhất.',
                 'Kinh điển về Don Quixote và Sancho Panza.',
                 400000, 380000, 940, 'Tiếng Anh', 1.1, '15.2 x 23.5 x 5.2 cm', 1, 0, 600, GETDATE(), GETDATE()),
                
                ('BOOK040', 'The Brothers Karamazov', '9780374528379', '/Content/assets/img/placeholder.png',
                 (SELECT CategoryId FROM Categories WHERE CategoryCode = 'CAT006'), 
                 (SELECT TOP 1 SupplierId FROM Suppliers), 
                 (SELECT TOP 1 PublisherId FROM Publishers),
                 'Tiểu thuyết kinh điển về gia đình Karamazov và tội ác, tác phẩm cuối cùng của Dostoevsky.',
                 'Kinh điển về gia đình Karamazov.',
                 420000, 400000, 796, 'Tiếng Anh', 0.9, '15.2 x 23.5 x 4.5 cm', 1, 1, 700, GETDATE(), GETDATE())
            ");
            
            // Seed dữ liệu ProductAuthors
            Sql(@"
                INSERT INTO ProductAuthors (ProductId, AuthorId, AuthorRole, CreatedAt, UpdatedAt)
                VALUES 
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK001'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH001'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK002'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH002'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK003'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH003'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK004'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH004'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK005'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH005'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK006'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH006'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK007'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH007'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK008'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH008'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK009'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH009'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK010'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH010'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK011'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH011'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK012'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH012'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK013'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH003'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK014'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH013'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK015'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH014'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK016'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH015'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK017'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH016'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK018'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH015'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK019'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH017'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK020'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH018'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK021'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH019'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK022'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH020'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK023'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH021'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK024'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH022'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK025'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH023'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK026'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH023'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK027'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH024'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK028'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH025'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK029'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH026'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK030'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH027'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK031'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH028'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK032'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH029'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK033'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH030'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK034'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH031'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK035'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH032'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK036'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH033'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK037'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH034'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK038'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH034'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK039'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH035'), 'Tác giả chính', GETDATE(), GETDATE()),
                ((SELECT ProductId FROM Products WHERE ProductCode = 'BOOK040'), (SELECT AuthorId FROM Authors WHERE AuthorCode = 'AUTH036'), 'Tác giả chính', GETDATE(), GETDATE())
            ");
        }
        
        public override void Down()
        {
        }
    }
}