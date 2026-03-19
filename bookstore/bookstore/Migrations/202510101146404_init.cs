namespace bookstore.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class init : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Authors",
                c => new
                    {
                        AuthorId = c.Int(nullable: false, identity: true),
                        AuthorCode = c.String(nullable: false, maxLength: 50),
                        AuthorName = c.String(nullable: false, maxLength: 255),
                        Biography = c.String(),
                        BirthDate = c.DateTime(),
                        Nationality = c.String(maxLength: 100),
                        Email = c.String(maxLength: 255),
                        Website = c.String(maxLength: 255),
                        Photo = c.String(maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.AuthorId);
            
            CreateTable(
                "dbo.ProductAuthors",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        AuthorId = c.Int(nullable: false),
                        AuthorRole = c.String(maxLength: 100),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Authors", t => t.AuthorId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .Index(t => new { t.ProductId, t.AuthorId }, unique: true);
            
            CreateTable(
                "dbo.Products",
                c => new
                    {
                        ProductId = c.Int(nullable: false, identity: true),
                        ProductCode = c.String(nullable: false, maxLength: 100),
                        ProductName = c.String(nullable: false, maxLength: 255),
                        ISBN = c.String(maxLength: 20),
                        Images = c.String(maxLength: 255),
                        CategoryId = c.Int(nullable: false),
                        SupplierId = c.Int(nullable: false),
                        PublisherId = c.Int(nullable: false),
                        Description = c.String(),
                        ShortDescription = c.String(maxLength: 500),
                        ProductPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        SalePrice = c.Decimal(precision: 18, scale: 2),
                        Pages = c.Int(),
                        PublicationDate = c.DateTime(),
                        Language = c.String(maxLength: 50),
                        Weight = c.Decimal(precision: 18, scale: 2),
                        Dimensions = c.String(maxLength: 50),
                        IsActive = c.Boolean(nullable: false),
                        IsFeatured = c.Boolean(nullable: false),
                        ViewCount = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ProductId)
                .ForeignKey("dbo.Categories", t => t.CategoryId)
                .ForeignKey("dbo.Publishers", t => t.PublisherId)
                .ForeignKey("dbo.Suppliers", t => t.SupplierId)
                .Index(t => t.CategoryId)
                .Index(t => t.SupplierId)
                .Index(t => t.PublisherId);
            
            CreateTable(
                "dbo.Categories",
                c => new
                    {
                        CategoryId = c.Int(nullable: false, identity: true),
                        CategoryCode = c.String(nullable: false, maxLength: 50),
                        CategoryName = c.String(nullable: false, maxLength: 255),
                        Description = c.String(maxLength: 500),
                        Images = c.String(maxLength: 255),
                        ParentId = c.Int(),
                        IsActive = c.Boolean(nullable: false),
                        DisplayOrder = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.CategoryId)
                .ForeignKey("dbo.Categories", t => t.ParentId)
                .Index(t => t.ParentId);
            
            CreateTable(
                "dbo.ImportDetails",
                c => new
                    {
                        ImportDetailId = c.Int(nullable: false, identity: true),
                        ImportInvoiceId = c.Int(nullable: false),
                        ProductId = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        UnitCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalCost = c.Decimal(nullable: false, precision: 18, scale: 2),
                        ExpiryDate = c.DateTime(),
                        BatchNo = c.String(maxLength: 50),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ImportDetailId)
                .ForeignKey("dbo.ImportInvoices", t => t.ImportInvoiceId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .Index(t => t.ImportInvoiceId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.ImportInvoices",
                c => new
                    {
                        ImportId = c.Int(nullable: false, identity: true),
                        ImportCode = c.String(nullable: false, maxLength: 50),
                        SupplierId = c.Int(nullable: false),
                        StoreId = c.Int(nullable: false),
                        ImportDate = c.DateTime(nullable: false),
                        InvoiceNo = c.String(maxLength: 100),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        FinalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        PaymentStatus = c.String(maxLength: 20),
                        Notes = c.String(maxLength: 500),
                        CreatedBy = c.String(maxLength: 128),
                        ApprovedBy = c.String(maxLength: 128),
                        ApprovedAt = c.DateTime(),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.ImportId)
                .ForeignKey("dbo.Stores", t => t.StoreId, cascadeDelete: true)
                .ForeignKey("dbo.Suppliers", t => t.SupplierId)
                .Index(t => t.SupplierId)
                .Index(t => t.StoreId);
            
            CreateTable(
                "dbo.Stores",
                c => new
                    {
                        StoreId = c.Int(nullable: false, identity: true),
                        StoreName = c.String(nullable: false, maxLength: 255),
                        StoreLocation = c.String(maxLength: 500),
                        StorePhone = c.String(maxLength: 50),
                        StoreEmail = c.String(maxLength: 255),
                        ManagerName = c.String(maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.StoreId);
            
            CreateTable(
                "dbo.Orders",
                c => new
                    {
                        OrderId = c.Int(nullable: false, identity: true),
                        OrderCode = c.String(nullable: false, maxLength: 20),
                        UserId = c.String(nullable: false, maxLength: 128),
                        StoreId = c.Int(),
                        OrderDate = c.DateTime(nullable: false),
                        Status = c.String(maxLength: 50),
                        ShippingName = c.String(nullable: false, maxLength: 255),
                        ShippingPhone = c.String(nullable: false, maxLength: 20),
                        ShippingEmail = c.String(maxLength: 255),
                        ShippingAddress = c.String(nullable: false, maxLength: 500),
                        ShippingCity = c.String(nullable: false, maxLength: 100),
                        ShippingDistrict = c.String(maxLength: 100),
                        ShippingWard = c.String(maxLength: 100),
                        ShippingMethod = c.String(maxLength: 50),
                        ShippingFee = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Subtotal = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TaxAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CustomerNotes = c.String(maxLength: 500),
                        AdminNotes = c.String(maxLength: 500),
                        ShippedDate = c.DateTime(),
                        DeliveredDate = c.DateTime(),
                        CancelledDate = c.DateTime(),
                        CancelReason = c.String(maxLength: 255),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        ApplicationUser_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.OrderId)
                .ForeignKey("dbo.Stores", t => t.StoreId)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => t.StoreId)
                .Index(t => t.ApplicationUser_Id);
            
            CreateTable(
                "dbo.CouponUsages",
                c => new
                    {
                        UsageId = c.Int(nullable: false, identity: true),
                        CouponId = c.Int(nullable: false),
                        OrderId = c.Int(nullable: false),
                        UserId = c.String(nullable: false, maxLength: 128),
                        DiscountAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        UsedAt = c.DateTime(nullable: false),
                        ApplicationUser_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.UsageId)
                .ForeignKey("dbo.Coupons", t => t.CouponId)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => t.CouponId)
                .Index(t => t.OrderId, unique: true)
                .Index(t => t.ApplicationUser_Id);
            
            CreateTable(
                "dbo.Coupons",
                c => new
                    {
                        CouponId = c.Int(nullable: false, identity: true),
                        CouponCode = c.String(nullable: false, maxLength: 50),
                        CouponName = c.String(nullable: false, maxLength: 255),
                        Description = c.String(maxLength: 500),
                        DiscountType = c.String(nullable: false, maxLength: 20),
                        DiscountValue = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MinimumOrderAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        MaximumDiscountAmount = c.Decimal(precision: 18, scale: 2),
                        UsageLimit = c.Int(),
                        UsedCount = c.Int(nullable: false),
                        UserUsageLimit = c.Int(nullable: false),
                        StartDate = c.DateTime(nullable: false),
                        EndDate = c.DateTime(nullable: false),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.CouponId);
            
            CreateTable(
                "dbo.OrderDetails",
                c => new
                    {
                        OrderDetailId = c.Int(nullable: false, identity: true),
                        OrderId = c.Int(nullable: false),
                        ProductId = c.Int(nullable: false),
                        ProductName = c.String(nullable: false, maxLength: 255),
                        ProductCode = c.String(nullable: false, maxLength: 100),
                        Quantity = c.Int(nullable: false),
                        UnitPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountPercent = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DiscountAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TotalPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.OrderDetailId)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .Index(t => t.OrderId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.Payments",
                c => new
                    {
                        PaymentId = c.Int(nullable: false, identity: true),
                        PaymentCode = c.String(nullable: false, maxLength: 50),
                        OrderId = c.Int(nullable: false),
                        PaymentDate = c.DateTime(nullable: false),
                        Amount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        Method = c.String(nullable: false, maxLength: 50),
                        Status = c.String(maxLength: 50),
                        TransactionRef = c.String(maxLength: 255),
                        GatewayName = c.String(maxLength: 100),
                        GatewayResponse = c.String(),
                        RefundAmount = c.Decimal(nullable: false, precision: 18, scale: 2),
                        RefundDate = c.DateTime(),
                        RefundReason = c.String(maxLength: 255),
                        Notes = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.PaymentId)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .Index(t => t.OrderId);
            
            CreateTable(
                "dbo.ProductReviews",
                c => new
                    {
                        ReviewId = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        UserId = c.String(nullable: false, maxLength: 128),
                        OrderId = c.Int(),
                        Rating = c.Int(nullable: false),
                        Title = c.String(maxLength: 255),
                        ReviewText = c.String(maxLength: 2000),
                        IsVerifiedPurchase = c.Boolean(nullable: false),
                        IsApproved = c.Boolean(nullable: false),
                        HelpfulCount = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        ApplicationUser_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.ReviewId)
                .ForeignKey("dbo.Orders", t => t.OrderId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => new { t.UserId, t.ProductId }, unique: true)
                .Index(t => t.OrderId)
                .Index(t => t.ApplicationUser_Id);
            
            CreateTable(
                "dbo.ProductInventories",
                c => new
                    {
                        InventoryId = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        StoreId = c.Int(nullable: false),
                        QuantityAvailable = c.Int(nullable: false),
                        QuantityReserved = c.Int(nullable: false),
                        MinimumStock = c.Int(nullable: false),
                        MaximumStock = c.Int(nullable: false),
                        ReorderPoint = c.Int(nullable: false),
                        LastUpdated = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.InventoryId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.Stores", t => t.StoreId)
                .Index(t => new { t.ProductId, t.StoreId }, unique: true);
            
            CreateTable(
                "dbo.Suppliers",
                c => new
                    {
                        SupplierId = c.Int(nullable: false, identity: true),
                        SupplierCode = c.String(nullable: false, maxLength: 50),
                        SupplierName = c.String(nullable: false, maxLength: 255),
                        ContactPerson = c.String(maxLength: 255),
                        Email = c.String(maxLength: 255),
                        Phone = c.String(maxLength: 50),
                        Address = c.String(maxLength: 500),
                        Description = c.String(maxLength: 500),
                        Images = c.String(maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.SupplierId);
            
            CreateTable(
                "dbo.ProductImages",
                c => new
                    {
                        ImageId = c.Int(nullable: false, identity: true),
                        ProductId = c.Int(nullable: false),
                        FileName = c.String(maxLength: 255),
                        Url = c.String(maxLength: 500),
                        IsPrimary = c.Boolean(nullable: false),
                        AltText = c.String(maxLength: 255),
                        FileSize = c.Long(),
                        ImageType = c.String(maxLength: 50),
                        DisplayOrder = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(),
                    })
                .PrimaryKey(t => t.ImageId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .Index(t => t.ProductId);
            
            CreateTable(
                "dbo.Publishers",
                c => new
                    {
                        PublisherId = c.Int(nullable: false, identity: true),
                        PublisherCode = c.String(nullable: false, maxLength: 50),
                        PublisherName = c.String(nullable: false, maxLength: 255),
                        ContactPerson = c.String(maxLength: 255),
                        Email = c.String(maxLength: 255),
                        Phone = c.String(maxLength: 50),
                        Address = c.String(maxLength: 500),
                        Description = c.String(maxLength: 500),
                        Images = c.String(maxLength: 255),
                        IsActive = c.Boolean(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                    })
                .PrimaryKey(t => t.PublisherId);
            
            CreateTable(
                "dbo.ShoppingCarts",
                c => new
                    {
                        CartId = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ProductId = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        UnitPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        ApplicationUser_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.CartId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => new { t.UserId, t.ProductId }, unique: true)
                .Index(t => t.ApplicationUser_Id);
            
            CreateTable(
                "dbo.Wishlists",
                c => new
                    {
                        WishlistId = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ProductId = c.Int(nullable: false),
                        CreatedAt = c.DateTime(nullable: false),
                        ApplicationUser_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.WishlistId)
                .ForeignKey("dbo.Products", t => t.ProductId)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => new { t.UserId, t.ProductId }, unique: true)
                .Index(t => t.ApplicationUser_Id);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.SystemLogs",
                c => new
                    {
                        LogId = c.Int(nullable: false, identity: true),
                        UserId = c.String(maxLength: 128),
                        ActionType = c.String(nullable: false, maxLength: 50),
                        TableName = c.String(maxLength: 100),
                        RecordId = c.Int(),
                        OldValues = c.String(),
                        NewValues = c.String(),
                        IpAddress = c.String(maxLength: 45),
                        UserAgent = c.String(maxLength: 500),
                        CreatedAt = c.DateTime(nullable: false),
                        ApplicationUser_Id = c.String(maxLength: 128),
                    })
                .PrimaryKey(t => t.LogId)
                .ForeignKey("dbo.AspNetUsers", t => t.ApplicationUser_Id)
                .Index(t => t.ApplicationUser_Id);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        FullName = c.String(maxLength: 255),
                        Gender = c.Int(nullable: false),
                        Phone = c.String(maxLength: 255),
                        Address = c.String(maxLength: 500),
                        Avatar = c.String(maxLength: 255),
                        CreatedAt = c.DateTime(nullable: false),
                        UpdatedAt = c.DateTime(nullable: false),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Wishlists", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.SystemLogs", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.ShoppingCarts", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.ProductReviews", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.Orders", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.CouponUsages", "ApplicationUser_Id", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.ProductAuthors", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Wishlists", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Products", "SupplierId", "dbo.Suppliers");
            DropForeignKey("dbo.ShoppingCarts", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Products", "PublisherId", "dbo.Publishers");
            DropForeignKey("dbo.ProductImages", "ProductId", "dbo.Products");
            DropForeignKey("dbo.ImportDetails", "ProductId", "dbo.Products");
            DropForeignKey("dbo.ImportDetails", "ImportInvoiceId", "dbo.ImportInvoices");
            DropForeignKey("dbo.ImportInvoices", "SupplierId", "dbo.Suppliers");
            DropForeignKey("dbo.ProductInventories", "StoreId", "dbo.Stores");
            DropForeignKey("dbo.ProductInventories", "ProductId", "dbo.Products");
            DropForeignKey("dbo.Orders", "StoreId", "dbo.Stores");
            DropForeignKey("dbo.ProductReviews", "ProductId", "dbo.Products");
            DropForeignKey("dbo.ProductReviews", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.Payments", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.OrderDetails", "ProductId", "dbo.Products");
            DropForeignKey("dbo.OrderDetails", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.CouponUsages", "OrderId", "dbo.Orders");
            DropForeignKey("dbo.CouponUsages", "CouponId", "dbo.Coupons");
            DropForeignKey("dbo.ImportInvoices", "StoreId", "dbo.Stores");
            DropForeignKey("dbo.Products", "CategoryId", "dbo.Categories");
            DropForeignKey("dbo.Categories", "ParentId", "dbo.Categories");
            DropForeignKey("dbo.ProductAuthors", "AuthorId", "dbo.Authors");
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.SystemLogs", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.Wishlists", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.Wishlists", new[] { "UserId", "ProductId" });
            DropIndex("dbo.ShoppingCarts", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.ShoppingCarts", new[] { "UserId", "ProductId" });
            DropIndex("dbo.ProductImages", new[] { "ProductId" });
            DropIndex("dbo.ProductInventories", new[] { "ProductId", "StoreId" });
            DropIndex("dbo.ProductReviews", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.ProductReviews", new[] { "OrderId" });
            DropIndex("dbo.ProductReviews", new[] { "UserId", "ProductId" });
            DropIndex("dbo.Payments", new[] { "OrderId" });
            DropIndex("dbo.OrderDetails", new[] { "ProductId" });
            DropIndex("dbo.OrderDetails", new[] { "OrderId" });
            DropIndex("dbo.CouponUsages", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.CouponUsages", new[] { "OrderId" });
            DropIndex("dbo.CouponUsages", new[] { "CouponId" });
            DropIndex("dbo.Orders", new[] { "ApplicationUser_Id" });
            DropIndex("dbo.Orders", new[] { "StoreId" });
            DropIndex("dbo.ImportInvoices", new[] { "StoreId" });
            DropIndex("dbo.ImportInvoices", new[] { "SupplierId" });
            DropIndex("dbo.ImportDetails", new[] { "ProductId" });
            DropIndex("dbo.ImportDetails", new[] { "ImportInvoiceId" });
            DropIndex("dbo.Categories", new[] { "ParentId" });
            DropIndex("dbo.Products", new[] { "PublisherId" });
            DropIndex("dbo.Products", new[] { "SupplierId" });
            DropIndex("dbo.Products", new[] { "CategoryId" });
            DropIndex("dbo.ProductAuthors", new[] { "ProductId", "AuthorId" });
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.SystemLogs");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.Wishlists");
            DropTable("dbo.ShoppingCarts");
            DropTable("dbo.Publishers");
            DropTable("dbo.ProductImages");
            DropTable("dbo.Suppliers");
            DropTable("dbo.ProductInventories");
            DropTable("dbo.ProductReviews");
            DropTable("dbo.Payments");
            DropTable("dbo.OrderDetails");
            DropTable("dbo.Coupons");
            DropTable("dbo.CouponUsages");
            DropTable("dbo.Orders");
            DropTable("dbo.Stores");
            DropTable("dbo.ImportInvoices");
            DropTable("dbo.ImportDetails");
            DropTable("dbo.Categories");
            DropTable("dbo.Products");
            DropTable("dbo.ProductAuthors");
            DropTable("dbo.Authors");
        }
    }
}
