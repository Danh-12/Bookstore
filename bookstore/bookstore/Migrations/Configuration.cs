namespace bookstore.Migrations
{
    using bookstore.Models;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<bookstore.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(bookstore.Models.ApplicationDbContext context)
        {
            // Seed Categories
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { CategoryCode = "CAT001", CategoryName = "Khoa học viễn tưởng", Description = "Sách khoa học viễn tưởng", IsActive = true },
                    new Category { CategoryCode = "CAT002", CategoryName = "Giả tưởng", Description = "Sách giả tưởng", IsActive = true },
                    new Category { CategoryCode = "CAT003", CategoryName = "Văn học", Description = "Sách văn học", IsActive = true },
                    new Category { CategoryCode = "CAT004", CategoryName = "Horror/Weird", Description = "Sách kinh dị", IsActive = true },
                    new Category { CategoryCode = "CAT005", CategoryName = "Trinh thám", Description = "Sách trinh thám", IsActive = true },
                    new Category { CategoryCode = "CAT006", CategoryName = "Kinh điển", Description = "Sách kinh điển", IsActive = true }
                };
                context.Categories.AddRange(categories);
            }

            // Seed Suppliers
            if (!context.Suppliers.Any())
            {
                var suppliers = new List<Supplier>
                {
                    new Supplier { SupplierCode = "SUP001", SupplierName = "Nhà xuất bản Kim Đồng", ContactPerson = "Nguyễn Văn A", Email = "contact@kimdong.com", Phone = "0123456789", Address = "Hà Nội", IsActive = true },
                    new Supplier { SupplierCode = "SUP002", SupplierName = "Nhà xuất bản Trẻ", ContactPerson = "Trần Thị B", Email = "contact@nxbtre.com", Phone = "0987654321", Address = "TP.HCM", IsActive = true },
                    new Supplier { SupplierCode = "SUP003", SupplierName = "Nhà xuất bản Văn học", ContactPerson = "Lê Văn C", Email = "contact@nxbvanhoc.com", Phone = "0369258147", Address = "Hà Nội", IsActive = true }
                };
                context.Suppliers.AddRange(suppliers);
            }

            // Seed Publishers
            if (!context.Publishers.Any())
            {
                var publishers = new List<Publisher>
                {
                    new Publisher { PublisherCode = "PUB001", PublisherName = "Penguin Random House", ContactPerson = "John Smith", Email = "contact@penguin.com", Phone = "+1-555-0123", Address = "New York, USA", IsActive = true },
                    new Publisher { PublisherCode = "PUB002", PublisherName = "HarperCollins", ContactPerson = "Jane Doe", Email = "contact@harpercollins.com", Phone = "+1-555-0456", Address = "New York, USA", IsActive = true },
                    new Publisher { PublisherCode = "PUB003", PublisherName = "Simon & Schuster", ContactPerson = "Bob Johnson", Email = "contact@simonandschuster.com", Phone = "+1-555-0789", Address = "New York, USA", IsActive = true }
                };
                context.Publishers.AddRange(publishers);
            }

            // Seed Authors
            if (!context.Authors.Any())
            {
                var authors = new List<Author>
                {
                    new Author { AuthorCode = "AUTH001", AuthorName = "Frank Herbert", Biography = "Tác giả nổi tiếng với bộ tiểu thuyết Dune", IsActive = true },
                    new Author { AuthorCode = "AUTH002", AuthorName = "Liu Cixin", Biography = "Nhà văn khoa học viễn tưởng Trung Quốc", IsActive = true },
                    new Author { AuthorCode = "AUTH003", AuthorName = "J. R. R. Tolkien", Biography = "Tác giả của The Hobbit và The Lord of the Rings", IsActive = true },
                    new Author { AuthorCode = "AUTH004", AuthorName = "George Orwell", Biography = "Nhà văn Anh nổi tiếng với 1984 và Animal Farm", IsActive = true },
                    new Author { AuthorCode = "AUTH005", AuthorName = "Markus Zusak", Biography = "Tác giả người Úc", IsActive = true },
                    new Author { AuthorCode = "AUTH006", AuthorName = "G. G. Márquez", Biography = "Nhà văn Colombia, giải Nobel Văn học", IsActive = true },
                    new Author { AuthorCode = "AUTH007", AuthorName = "Isaac Asimov", Biography = "Tác giả khoa học viễn tưởng với bộ Foundation", IsActive = true },
                    new Author { AuthorCode = "AUTH008", AuthorName = "Andy Weir", Biography = "Tác giả của The Martian", IsActive = true },
                    new Author { AuthorCode = "AUTH009", AuthorName = "William Gibson", Biography = "Tác giả cyberpunk với Neuromancer", IsActive = true },
                    new Author { AuthorCode = "AUTH010", AuthorName = "Ursula K. Le Guin", Biography = "Tác giả khoa học viễn tưởng và giả tưởng", IsActive = true },
                    new Author { AuthorCode = "AUTH011", AuthorName = "Neal Stephenson", Biography = "Tác giả cyberpunk với Snow Crash", IsActive = true },
                    new Author { AuthorCode = "AUTH012", AuthorName = "Dan Simmons", Biography = "Tác giả khoa học viễn tưởng với Hyperion", IsActive = true },
                    new Author { AuthorCode = "AUTH013", AuthorName = "George R. R. Martin", Biography = "Tác giả của A Song of Ice and Fire", IsActive = true },
                    new Author { AuthorCode = "AUTH014", AuthorName = "Patrick Rothfuss", Biography = "Tác giả của The Name of the Wind", IsActive = true },
                    new Author { AuthorCode = "AUTH015", AuthorName = "Brandon Sanderson", Biography = "Tác giả giả tưởng với Mistborn và Stormlight Archive", IsActive = true },
                    new Author { AuthorCode = "AUTH016", AuthorName = "Robert Jordan", Biography = "Tác giả của The Wheel of Time", IsActive = true },
                    new Author { AuthorCode = "AUTH017", AuthorName = "Harper Lee", Biography = "Tác giả của To Kill a Mockingbird", IsActive = true },
                    new Author { AuthorCode = "AUTH018", AuthorName = "F. Scott Fitzgerald", Biography = "Tác giả của The Great Gatsby", IsActive = true },
                    new Author { AuthorCode = "AUTH019", AuthorName = "Jane Austen", Biography = "Tác giả của Pride and Prejudice", IsActive = true },
                    new Author { AuthorCode = "AUTH020", AuthorName = "J.D. Salinger", Biography = "Tác giả của The Catcher in the Rye", IsActive = true },
                    new Author { AuthorCode = "AUTH021", AuthorName = "Khaled Hosseini", Biography = "Tác giả của The Kite Runner", IsActive = true },
                    new Author { AuthorCode = "AUTH022", AuthorName = "Margaret Atwood", Biography = "Tác giả của The Handmaid's Tale", IsActive = true },
                    new Author { AuthorCode = "AUTH023", AuthorName = "Stephen King", Biography = "Tác giả kinh dị với The Shining và It", IsActive = true },
                    new Author { AuthorCode = "AUTH024", AuthorName = "H.P. Lovecraft", Biography = "Tác giả kinh dị với The Call of Cthulhu", IsActive = true },
                    new Author { AuthorCode = "AUTH025", AuthorName = "Mark Z. Danielewski", Biography = "Tác giả kinh dị thực nghiệm với House of Leaves", IsActive = true },
                    new Author { AuthorCode = "AUTH026", AuthorName = "Shirley Jackson", Biography = "Tác giả kinh dị với The Haunting of Hill House", IsActive = true },
                    new Author { AuthorCode = "AUTH027", AuthorName = "William Peter Blatty", Biography = "Tác giả của The Exorcist", IsActive = true },
                    new Author { AuthorCode = "AUTH028", AuthorName = "Agatha Christie", Biography = "Nữ hoàng trinh thám với The Murder of Roger Ackroyd", IsActive = true },
                    new Author { AuthorCode = "AUTH029", AuthorName = "Raymond Chandler", Biography = "Tác giả trinh thám noir với The Big Sleep", IsActive = true },
                    new Author { AuthorCode = "AUTH030", AuthorName = "Gillian Flynn", Biography = "Tác giả trinh thám tâm lý với Gone Girl", IsActive = true },
                    new Author { AuthorCode = "AUTH031", AuthorName = "Stieg Larsson", Biography = "Tác giả trinh thám với The Girl with the Dragon Tattoo", IsActive = true },
                    new Author { AuthorCode = "AUTH032", AuthorName = "Arthur Conan Doyle", Biography = "Tác giả của Sherlock Holmes", IsActive = true },
                    new Author { AuthorCode = "AUTH033", AuthorName = "Tana French", Biography = "Tác giả trinh thám với In the Woods", IsActive = true },
                    new Author { AuthorCode = "AUTH034", AuthorName = "Leo Tolstoy", Biography = "Tác giả kinh điển với War and Peace và Anna Karenina", IsActive = true },
                    new Author { AuthorCode = "AUTH035", AuthorName = "Miguel de Cervantes", Biography = "Tác giả của Don Quixote", IsActive = true },
                    new Author { AuthorCode = "AUTH036", AuthorName = "Fyodor Dostoevsky", Biography = "Tác giả kinh điển với The Brothers Karamazov", IsActive = true }
                };
                context.Authors.AddRange(authors);
            }

            context.SaveChanges();

            // Seed Products
            if (!context.Products.Any())
            {
                var products = new List<Product>
                {
                    new Product
                    {
                        ProductCode = "BOOK001",
                        ProductName = "Dune (Deluxe Edition)",
                        ISBN = "9780593099322",
                        Images = "/Content/assets/img/Dune.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Khoa học viễn tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Kiệt tác khoa học viễn tưởng về sa mạc Arrakis, gia tộc Atreides và gia vị melange.",
                        ShortDescription = "Kiệt tác SF về sa mạc Arrakis và gia tộc Atreides.",
                        ProductPrice = 350000,
                        SalePrice = 320000,
                        Pages = 688,
                        Language = "Tiếng Anh",
                        Weight = 0.8m,
                        Dimensions = "15.2 x 23.5 x 4.4 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1250
                    },
                    new Product
                    {
                        ProductCode = "BOOK002",
                        ProductName = "The Three-Body Problem",
                        ISBN = "9780765382030",
                        Images = "/Content/assets/img/The_Three_Body_Problem.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Khoa học viễn tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Khoa học, lịch sử và cuộc chơi giữa các nền văn minh.",
                        ShortDescription = "Tín hiệu ngoài không gian & nền văn minh Trisolaris.",
                        ProductPrice = 299000,
                        SalePrice = 279000,
                        Pages = 302,
                        Language = "Tiếng Anh",
                        Weight = 0.5m,
                        Dimensions = "13.3 x 20.3 x 2.5 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 980
                    },
                    new Product
                    {
                        ProductCode = "BOOK003",
                        ProductName = "The Hobbit",
                        ISBN = "9780345339683",
                        Images = "/Content/assets/img/The_Hobbit.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Giả tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Cuộc phiêu lưu đến Núi Cô Độc cùng Bilbo và nhóm lùn. Câu chuyện về hành trình đầy thử thách và những cuộc gặp gỡ kỳ diệu.",
                        ShortDescription = "Hành trình của Bilbo cùng nhóm lùn tới núi cô độc.",
                        ProductPrice = 280000,
                        SalePrice = 250000,
                        Pages = 320,
                        Language = "Tiếng Anh",
                        Weight = 0.4m,
                        Dimensions = "12.9 x 19.8 x 2.3 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1150
                    },
                    new Product
                    {
                        ProductCode = "BOOK004",
                        ProductName = "1984",
                        ISBN = "9780451524935",
                        Images = "/Content/assets/img/1984.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Phản địa đàng về kiểm soát tư tưởng và giám sát toàn diện trong xã hội tương lai. Tác phẩm cảnh báo về sự nguy hiểm của chế độ độc tài.",
                        ShortDescription = "Phản địa đàng về kiểm soát tư tưởng.",
                        ProductPrice = 190000,
                        SalePrice = 170000,
                        Pages = 328,
                        Language = "Tiếng Anh",
                        Weight = 0.3m,
                        Dimensions = "10.8 x 17.8 x 2.0 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 2100
                    },
                    new Product
                    {
                        ProductCode = "BOOK005",
                        ProductName = "The Book Thief",
                        ISBN = "9780375842207",
                        Images = "/Content/assets/img/The_Book_Thief.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tình người giữa chiến tranh và cuốn sách bị đánh cắp bởi Liesel.",
                        ShortDescription = "Câu chuyện thời Đức Quốc Xã qua lời kể của Tử Thần.",
                        ProductPrice = 260000,
                        SalePrice = 240000,
                        Pages = 552,
                        Language = "Tiếng Anh",
                        Weight = 0.6m,
                        Dimensions = "13.0 x 20.3 x 3.2 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 890
                    },
                    new Product
                    {
                        ProductCode = "BOOK006",
                        ProductName = "One Hundred Years of Solitude",
                        ISBN = "9780060883287",
                        Images = "/Content/assets/img/One_Hundred_Years_of_Solitude.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Hiện thực huyền ảo về gia tộc Buendía ở Macondo.",
                        ShortDescription = "Hiện thực huyền ảo ở thị trấn Macondo.",
                        ProductPrice = 320000,
                        SalePrice = 300000,
                        Pages = 417,
                        Language = "Tiếng Anh",
                        Weight = 0.5m,
                        Dimensions = "13.2 x 20.3 x 2.8 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 750
                    },
                    // Khoa học viễn tưởng - Thêm 6 cuốn nữa
                    new Product
                    {
                        ProductCode = "BOOK007",
                        ProductName = "Foundation",
                        ISBN = "9780553293357",
                        Images = "/Content/assets/img/Foundation.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Khoa học viễn tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Bộ tiểu thuyết khoa học viễn tưởng kinh điển về tương lai của nhân loại.",
                        ShortDescription = "Khoa học viễn tưởng về tương lai nhân loại.",
                        ProductPrice = 280000,
                        SalePrice = 260000,
                        Pages = 244,
                        Language = "Tiếng Anh",
                        Weight = 0.3m,
                        Dimensions = "10.7 x 17.8 x 1.8 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 450
                    },
                    new Product
                    {
                        ProductCode = "BOOK008",
                        ProductName = "The Martian",
                        ISBN = "9780553418026",
                        Images = "/Content/assets/img/The_Martian.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Khoa học viễn tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện về một phi hành gia bị bỏ lại trên sao Hỏa và cuộc chiến sinh tồn.",
                        ShortDescription = "Cuộc chiến sinh tồn trên sao Hỏa.",
                        ProductPrice = 320000,
                        SalePrice = 300000,
                        Pages = 369,
                        Language = "Tiếng Anh",
                        Weight = 0.4m,
                        Dimensions = "13.0 x 20.3 x 2.5 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1200
                    },
                    new Product
                    {
                        ProductCode = "BOOK009",
                        ProductName = "Neuromancer",
                        ISBN = "9780441569595",
                        Images = "/Content/assets/img/Neuromancer.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Khoa học viễn tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết cyberpunk kinh điển về hacker và trí tuệ nhân tạo.",
                        ShortDescription = "Cyberpunk về hacker và AI.",
                        ProductPrice = 290000,
                        SalePrice = 270000,
                        Pages = 271,
                        Language = "Tiếng Anh",
                        Weight = 0.3m,
                        Dimensions = "10.8 x 17.8 x 2.0 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 680
                    },
                    new Product
                    {
                        ProductCode = "BOOK010",
                        ProductName = "The Left Hand of Darkness",
                        ISBN = "9780441478125",
                        Images = "/Content/assets/img/The_Left_Hand_of_Darkness.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Khoa học viễn tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Khám phá về giới tính và xã hội trên hành tinh Gethen.",
                        ShortDescription = "Khám phá về giới tính và xã hội.",
                        ProductPrice = 310000,
                        SalePrice = 290000,
                        Pages = 304,
                        Language = "Tiếng Anh",
                        Weight = 0.4m,
                        Dimensions = "12.9 x 19.8 x 2.2 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 520
                    },
                    new Product
                    {
                        ProductCode = "BOOK011",
                        ProductName = "Snow Crash",
                        ISBN = "9780553380958",
                        Images = "/Content/assets/img/Snow_Crash.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Khoa học viễn tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết cyberpunk về virus máy tính và thần thoại Sumer.",
                        ShortDescription = "Cyberpunk về virus và thần thoại.",
                        ProductPrice = 300000,
                        SalePrice = 280000,
                        Pages = 440,
                        Language = "Tiếng Anh",
                        Weight = 0.5m,
                        Dimensions = "13.2 x 20.3 x 2.8 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 750
                    },
                    new Product
                    {
                        ProductCode = "BOOK012",
                        ProductName = "Hyperion",
                        ISBN = "9780553283686",
                        Images = "/Content/assets/img/Hyperion.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Khoa học viễn tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Bộ tiểu thuyết khoa học viễn tưởng về hành trình đến Hyperion.",
                        ShortDescription = "Hành trình đến hành tinh Hyperion.",
                        ProductPrice = 350000,
                        SalePrice = 330000,
                        Pages = 482,
                        Language = "Tiếng Anh",
                        Weight = 0.6m,
                        Dimensions = "13.0 x 20.3 x 3.0 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 890
                    },
                    // Giả tưởng - Thêm 6 cuốn nữa
                    new Product
                    {
                        ProductCode = "BOOK013",
                        ProductName = "The Lord of the Rings",
                        ISBN = "9780544003415",
                        Images = "/Content/assets/img/The_Lord_of_the_Rings.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Giả tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Bộ tiểu thuyết giả tưởng kinh điển về cuộc chiến giành lại chiếc nhẫn.",
                        ShortDescription = "Cuộc chiến giành lại chiếc nhẫn.",
                        ProductPrice = 450000,
                        SalePrice = 420000,
                        Pages = 1216,
                        Language = "Tiếng Anh",
                        Weight = 1.2m,
                        Dimensions = "15.2 x 23.5 x 5.5 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 2500
                    },
                    new Product
                    {
                        ProductCode = "BOOK014",
                        ProductName = "A Game of Thrones",
                        ISBN = "9780553588484",
                        Images = "/Content/assets/img/A_Game_of_Thrones.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Giả tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Cuốn đầu tiên trong bộ A Song of Ice and Fire.",
                        ShortDescription = "Cuốn đầu của A Song of Ice and Fire.",
                        ProductPrice = 380000,
                        SalePrice = 360000,
                        Pages = 694,
                        Language = "Tiếng Anh",
                        Weight = 0.8m,
                        Dimensions = "15.2 x 23.5 x 4.0 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1800
                    },
                    new Product
                    {
                        ProductCode = "BOOK015",
                        ProductName = "The Name of the Wind",
                        ISBN = "9780756404079",
                        Images = "/Content/assets/img/The_Name_of_the_Wind.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Giả tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện về Kvothe, nhạc sĩ và pháp sư huyền thoại.",
                        ShortDescription = "Câu chuyện về Kvothe, pháp sư huyền thoại.",
                        ProductPrice = 320000,
                        SalePrice = 300000,
                        Pages = 662,
                        Language = "Tiếng Anh",
                        Weight = 0.7m,
                        Dimensions = "13.0 x 20.3 x 3.5 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 1100
                    },
                    new Product
                    {
                        ProductCode = "BOOK016",
                        ProductName = "Mistborn: The Final Empire",
                        ISBN = "9780765311788",
                        Images = "/Content/assets/img/Mistborn.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Giả tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Cuốn đầu tiên trong bộ Mistborn về Vin và Kelsier.",
                        ShortDescription = "Cuốn đầu của bộ Mistborn.",
                        ProductPrice = 300000,
                        SalePrice = 280000,
                        Pages = 541,
                        Language = "Tiếng Anh",
                        Weight = 0.6m,
                        Dimensions = "13.0 x 20.3 x 3.2 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 950
                    },
                    new Product
                    {
                        ProductCode = "BOOK017",
                        ProductName = "The Wheel of Time",
                        ISBN = "9780812511819",
                        Images = "/Content/assets/img/The_Wheel_of_Time.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Giả tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Cuốn đầu tiên trong bộ The Wheel of Time về Rand al'Thor.",
                        ShortDescription = "Cuốn đầu của bộ The Wheel of Time.",
                        ProductPrice = 350000,
                        SalePrice = 330000,
                        Pages = 814,
                        Language = "Tiếng Anh",
                        Weight = 0.9m,
                        Dimensions = "13.0 x 20.3 x 4.2 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1300
                    },
                    new Product
                    {
                        ProductCode = "BOOK018",
                        ProductName = "The Way of Kings",
                        ISBN = "9780765326355",
                        Images = "/Content/assets/img/The_Way_of_Kings.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Giả tưởng").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Cuốn đầu tiên trong bộ The Stormlight Archive.",
                        ShortDescription = "Cuốn đầu của The Stormlight Archive.",
                        ProductPrice = 400000,
                        SalePrice = 380000,
                        Pages = 1007,
                        Language = "Tiếng Anh",
                        Weight = 1.1m,
                        Dimensions = "15.2 x 23.5 x 4.8 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1600
                    },
                    // Văn học - Thêm 6 cuốn nữa
                    new Product
                    {
                        ProductCode = "BOOK019",
                        ProductName = "To Kill a Mockingbird",
                        ISBN = "9780061120084",
                        Images = "/Content/assets/img/To_Kill_a_Mockingbird.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện về Scout Finch và cha cô trong thời kỳ phân biệt chủng tộc.",
                        ShortDescription = "Câu chuyện về phân biệt chủng tộc ở Alabama.",
                        ProductPrice = 250000,
                        SalePrice = 230000,
                        Pages = 281,
                        Language = "Tiếng Anh",
                        Weight = 0.3m,
                        Dimensions = "10.8 x 17.8 x 2.0 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1900
                    },
                    new Product
                    {
                        ProductCode = "BOOK020",
                        ProductName = "The Great Gatsby",
                        ISBN = "9780743273565",
                        Images = "/Content/assets/img/The_Great_Gatsby.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện về Jay Gatsby và giấc mơ Mỹ trong thập niên 1920.",
                        ShortDescription = "Câu chuyện về Jay Gatsby và giấc mơ Mỹ.",
                        ProductPrice = 220000,
                        SalePrice = 200000,
                        Pages = 180,
                        Language = "Tiếng Anh",
                        Weight = 0.2m,
                        Dimensions = "10.8 x 17.8 x 1.5 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 1500
                    },
                    new Product
                    {
                        ProductCode = "BOOK021",
                        ProductName = "Pride and Prejudice",
                        ISBN = "9780141439518",
                        Images = "/Content/assets/img/Pride_and_Prejudice.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện tình yêu giữa Elizabeth Bennet và Mr. Darcy.",
                        ShortDescription = "Câu chuyện tình yêu kinh điển của Jane Austen.",
                        ProductPrice = 200000,
                        SalePrice = 180000,
                        Pages = 432,
                        Language = "Tiếng Anh",
                        Weight = 0.4m,
                        Dimensions = "12.9 x 19.8 x 2.5 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 2200
                    },
                    new Product
                    {
                        ProductCode = "BOOK022",
                        ProductName = "The Catcher in the Rye",
                        ISBN = "9780316769174",
                        Images = "/Content/assets/img/The_Catcher_in_the_Rye.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện về Holden Caulfield và cuộc khủng hoảng tuổi teen.",
                        ShortDescription = "Câu chuyện về cuộc khủng hoảng tuổi teen.",
                        ProductPrice = 230000,
                        SalePrice = 210000,
                        Pages = 277,
                        Language = "Tiếng Anh",
                        Weight = 0.3m,
                        Dimensions = "10.8 x 17.8 x 2.0 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 1800
                    },
                    new Product
                    {
                        ProductCode = "BOOK023",
                        ProductName = "The Kite Runner",
                        ISBN = "9781594631931",
                        Images = "/Content/assets/img/The_Kite_Runner.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện về tình bạn và sự chuộc lỗi ở Afghanistan.",
                        ShortDescription = "Câu chuyện về tình bạn và sự chuộc lỗi.",
                        ProductPrice = 280000,
                        SalePrice = 260000,
                        Pages = 371,
                        Language = "Tiếng Anh",
                        Weight = 0.4m,
                        Dimensions = "13.0 x 20.3 x 2.5 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1400
                    },
                    new Product
                    {
                        ProductCode = "BOOK024",
                        ProductName = "The Handmaid's Tale",
                        ISBN = "9780385490818",
                        Images = "/Content/assets/img/The_Handmaid's_Tale.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Văn học").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện về Offred trong xã hội Gilead tương lai.",
                        ShortDescription = "Dystopian về xã hội Gilead.",
                        ProductPrice = 270000,
                        SalePrice = 250000,
                        Pages = 311,
                        Language = "Tiếng Anh",
                        Weight = 0.4m,
                        Dimensions = "13.0 x 20.3 x 2.3 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1200
                    },
                    // Horror/Weird - 6 cuốn
                    new Product
                    {
                        ProductCode = "BOOK025",
                        ProductName = "The Shining",
                        ISBN = "9780307743657",
                        Images = "/Content/assets/img/The_Shining.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Horror/Weird").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện kinh dị về gia đình Torrance tại khách sạn Overlook.",
                        ShortDescription = "Kinh dị về khách sạn Overlook.",
                        ProductPrice = 300000,
                        SalePrice = 280000,
                        Pages = 447,
                        Language = "Tiếng Anh",
                        Weight = 0.5m,
                        Dimensions = "13.0 x 20.3 x 2.8 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1600
                    },
                    new Product
                    {
                        ProductCode = "BOOK026",
                        ProductName = "It",
                        ISBN = "9781501142970",
                        Images = "/Content/assets/img/It.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Horror/Weird").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện về Pennywise và nhóm Losers Club ở Derry.",
                        ShortDescription = "Kinh dị về Pennywise ở Derry.",
                        ProductPrice = 450000,
                        SalePrice = 420000,
                        Pages = 1138,
                        Language = "Tiếng Anh",
                        Weight = 1.3m,
                        Dimensions = "15.2 x 23.5 x 5.8 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 2000
                    },
                    new Product
                    {
                        ProductCode = "BOOK027",
                        ProductName = "The Call of Cthulhu",
                        ISBN = "9780486284414",
                        Images = "/Content/assets/img/The_Call_of_Cthulhu.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Horror/Weird").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Truyện ngắn kinh dị về Cthulhu và các thực thể cổ xưa.",
                        ShortDescription = "Kinh dị về Cthulhu và thực thể cổ xưa.",
                        ProductPrice = 150000,
                        SalePrice = 130000,
                        Pages = 64,
                        Language = "Tiếng Anh",
                        Weight = 0.1m,
                        Dimensions = "10.8 x 17.8 x 0.8 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 800
                    },
                    new Product
                    {
                        ProductCode = "BOOK028",
                        ProductName = "House of Leaves",
                        ISBN = "9780375703768",
                        Images = "/Content/assets/img/House_of_Leaves.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Horror/Weird").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết kinh dị thực nghiệm về ngôi nhà bí ẩn.",
                        ShortDescription = "Kinh dị thực nghiệm về ngôi nhà bí ẩn.",
                        ProductPrice = 350000,
                        SalePrice = 330000,
                        Pages = 709,
                        Language = "Tiếng Anh",
                        Weight = 0.8m,
                        Dimensions = "13.0 x 20.3 x 4.0 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 600
                    },
                    new Product
                    {
                        ProductCode = "BOOK029",
                        ProductName = "The Haunting of Hill House",
                        ISBN = "9780143122357",
                        Images = "/Content/assets/img/The_Haunting_of_Hill_House.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Horror/Weird").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện kinh dị về ngôi nhà Hill House và những hồn ma.",
                        ShortDescription = "Kinh dị về ngôi nhà Hill House.",
                        ProductPrice = 250000,
                        SalePrice = 230000,
                        Pages = 182,
                        Language = "Tiếng Anh",
                        Weight = 0.2m,
                        Dimensions = "12.9 x 19.8 x 1.5 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 900
                    },
                    new Product
                    {
                        ProductCode = "BOOK030",
                        ProductName = "The Exorcist",
                        ISBN = "9780061007224",
                        Images = "/Content/assets/img/The_Exorcist.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Horror/Weird").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện kinh dị về việc trừ tà cho Regan MacNeil.",
                        ShortDescription = "Kinh dị về việc trừ tà.",
                        ProductPrice = 280000,
                        SalePrice = 260000,
                        Pages = 385,
                        Language = "Tiếng Anh",
                        Weight = 0.4m,
                        Dimensions = "13.0 x 20.3 x 2.5 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1300
                    },
                    // Trinh thám - 6 cuốn
                    new Product
                    {
                        ProductCode = "BOOK031",
                        ProductName = "The Murder of Roger Ackroyd",
                        ISBN = "9780062074201",
                        Images = "/Content/assets/img/The_Murder_of_Roger_Ackroyd.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Trinh thám").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết trinh thám kinh điển của Agatha Christie.",
                        ShortDescription = "Trinh thám kinh điển của Agatha Christie.",
                        ProductPrice = 200000,
                        SalePrice = 180000,
                        Pages = 288,
                        Language = "Tiếng Anh",
                        Weight = 0.3m,
                        Dimensions = "12.9 x 19.8 x 2.0 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 1100
                    },
                    new Product
                    {
                        ProductCode = "BOOK032",
                        ProductName = "The Big Sleep",
                        ISBN = "9780394758282",
                        Images = "/Content/assets/img/The_Big_Sleep.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Trinh thám").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết trinh thám noir về thám tử Philip Marlowe.",
                        ShortDescription = "Trinh thám noir về Philip Marlowe.",
                        ProductPrice = 220000,
                        SalePrice = 200000,
                        Pages = 231,
                        Language = "Tiếng Anh",
                        Weight = 0.3m,
                        Dimensions = "12.9 x 19.8 x 1.8 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 800
                    },
                    new Product
                    {
                        ProductCode = "BOOK033",
                        ProductName = "Gone Girl",
                        ISBN = "9780307588364",
                        Images = "/Content/assets/img/Gone_Girl.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Trinh thám").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện trinh thám tâm lý về Amy Dunne biến mất.",
                        ShortDescription = "Trinh thám tâm lý về Amy Dunne.",
                        ProductPrice = 300000,
                        SalePrice = 280000,
                        Pages = 415,
                        Language = "Tiếng Anh",
                        Weight = 0.5m,
                        Dimensions = "13.0 x 20.3 x 2.8 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1800
                    },
                    new Product
                    {
                        ProductCode = "BOOK034",
                        ProductName = "The Girl with the Dragon Tattoo",
                        ISBN = "9780307949483",
                        Images = "/Content/assets/img/The_Girl_with_the_Dragon_Tattoo.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Trinh thám").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện trinh thám về Mikael Blomkvist và Lisbeth Salander.",
                        ShortDescription = "Trinh thám về Mikael và Lisbeth.",
                        ProductPrice = 320000,
                        SalePrice = 300000,
                        Pages = 465,
                        Language = "Tiếng Anh",
                        Weight = 0.6m,
                        Dimensions = "13.0 x 20.3 x 3.0 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 1500
                    },
                    new Product
                    {
                        ProductCode = "BOOK035",
                        ProductName = "The Hound of the Baskervilles",
                        ISBN = "9780140437867",
                        Images = "/Content/assets/img/The_Hound_of_the_Baskervilles.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Trinh thám").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện trinh thám kinh điển về Sherlock Holmes.",
                        ShortDescription = "Trinh thám kinh điển về Sherlock Holmes.",
                        ProductPrice = 180000,
                        SalePrice = 160000,
                        Pages = 256,
                        Language = "Tiếng Anh",
                        Weight = 0.3m,
                        Dimensions = "12.9 x 19.8 x 1.8 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 1200
                    },
                    new Product
                    {
                        ProductCode = "BOOK036",
                        ProductName = "In the Woods",
                        ISBN = "9780143113492",
                        Images = "/Content/assets/img/In_the_Woods.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Trinh thám").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Câu chuyện trinh thám về thám tử Rob Ryan và vụ án ở Knocknaree.",
                        ShortDescription = "Trinh thám về Rob Ryan và vụ án Knocknaree.",
                        ProductPrice = 280000,
                        SalePrice = 260000,
                        Pages = 429,
                        Language = "Tiếng Anh",
                        Weight = 0.5m,
                        Dimensions = "13.0 x 20.3 x 2.8 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 700
                    },
                    // Kinh điển - 4 cuốn
                    new Product
                    {
                        ProductCode = "BOOK037",
                        ProductName = "War and Peace",
                        ISBN = "9780143035008",
                        Images = "/Content/assets/img/War_and_Peace.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Kinh điển").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết kinh điển về chiến tranh và hòa bình ở Nga.",
                        ShortDescription = "Kinh điển về chiến tranh và hòa bình.",
                        ProductPrice = 500000,
                        SalePrice = 480000,
                        Pages = 1392,
                        Language = "Tiếng Anh",
                        Weight = 1.5m,
                        Dimensions = "15.2 x 23.5 x 6.5 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 800
                    },
                    new Product
                    {
                        ProductCode = "BOOK038",
                        ProductName = "Anna Karenina",
                        ISBN = "9780143035008",
                        Images = "/Content/assets/img/Anna_Karenina.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Kinh điển").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết kinh điển về Anna Karenina và tình yêu.",
                        ShortDescription = "Kinh điển về Anna Karenina và tình yêu.",
                        ProductPrice = 450000,
                        SalePrice = 430000,
                        Pages = 864,
                        Language = "Tiếng Anh",
                        Weight = 1.0m,
                        Dimensions = "15.2 x 23.5 x 4.8 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 900
                    },
                    new Product
                    {
                        ProductCode = "BOOK039",
                        ProductName = "Don Quixote",
                        ISBN = "9780060934347",
                        Images = "/Content/assets/img/Don_Quixote.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Kinh điển").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết kinh điển về Don Quixote và Sancho Panza.",
                        ShortDescription = "Kinh điển về Don Quixote và Sancho Panza.",
                        ProductPrice = 400000,
                        SalePrice = 380000,
                        Pages = 940,
                        Language = "Tiếng Anh",
                        Weight = 1.1m,
                        Dimensions = "15.2 x 23.5 x 5.2 cm",
                        IsActive = true,
                        IsFeatured = false,
                        ViewCount = 600
                    },
                    new Product
                    {
                        ProductCode = "BOOK040",
                        ProductName = "The Brothers Karamazov",
                        ISBN = "9780374528379",
                        Images = "/Content/assets/img/The_Brothers_Karamazov.jpg",
                        CategoryId = context.Categories.First(c => c.CategoryName == "Kinh điển").CategoryId,
                        SupplierId = context.Suppliers.First().SupplierId,
                        PublisherId = context.Publishers.First().PublisherId,
                        Description = "Tiểu thuyết kinh điển về gia đình Karamazov và tội ác.",
                        ShortDescription = "Kinh điển về gia đình Karamazov.",
                        ProductPrice = 420000,
                        SalePrice = 400000,
                        Pages = 796,
                        Language = "Tiếng Anh",
                        Weight = 0.9m,
                        Dimensions = "15.2 x 23.5 x 4.5 cm",
                        IsActive = true,
                        IsFeatured = true,
                        ViewCount = 700
                    }
                };
                context.Products.AddRange(products);
            }

            context.SaveChanges();

            // Seed ProductAuthors
            if (!context.ProductAuthors.Any())
            {
                var productAuthors = new List<ProductAuthor>
                {
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Dune (Deluxe Edition)").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Frank Herbert").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Three-Body Problem").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Liu Cixin").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Hobbit").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "J. R. R. Tolkien").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "1984").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "George Orwell").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Book Thief").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Markus Zusak").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "One Hundred Years of Solitude").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "G. G. Márquez").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Foundation").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Isaac Asimov").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Martian").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Andy Weir").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Neuromancer").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "William Gibson").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Left Hand of Darkness").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Ursula K. Le Guin").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Snow Crash").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Neal Stephenson").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Hyperion").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Dan Simmons").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Lord of the Rings").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "J. R. R. Tolkien").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "A Game of Thrones").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "George R. R. Martin").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Name of the Wind").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Patrick Rothfuss").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Mistborn: The Final Empire").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Brandon Sanderson").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Wheel of Time").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Robert Jordan").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Way of Kings").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Brandon Sanderson").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "To Kill a Mockingbird").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Harper Lee").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Great Gatsby").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "F. Scott Fitzgerald").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Pride and Prejudice").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Jane Austen").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Catcher in the Rye").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "J.D. Salinger").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Kite Runner").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Khaled Hosseini").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Handmaid's Tale").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Margaret Atwood").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Shining").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Stephen King").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "It").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Stephen King").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Call of Cthulhu").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "H.P. Lovecraft").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "House of Leaves").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Mark Z. Danielewski").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Haunting of Hill House").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Shirley Jackson").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Exorcist").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "William Peter Blatty").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Murder of Roger Ackroyd").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Agatha Christie").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Big Sleep").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Raymond Chandler").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Gone Girl").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Gillian Flynn").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Girl with the Dragon Tattoo").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Stieg Larsson").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Hound of the Baskervilles").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Arthur Conan Doyle").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "In the Woods").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Tana French").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "War and Peace").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Leo Tolstoy").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Anna Karenina").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Leo Tolstoy").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "Don Quixote").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Miguel de Cervantes").AuthorId },
                    new ProductAuthor { ProductId = context.Products.First(p => p.ProductName == "The Brothers Karamazov").ProductId, AuthorId = context.Authors.First(a => a.AuthorName == "Fyodor Dostoevsky").AuthorId }
                };
                context.ProductAuthors.AddRange(productAuthors);
            }

            context.SaveChanges();
        }
    }
}