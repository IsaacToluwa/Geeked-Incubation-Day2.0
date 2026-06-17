namespace _22461594_Geeked_Day2._1.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Packages",
                c => new
                    {
                        PackageID = c.Int(nullable: false, identity: true),
                        PackageName = c.String(nullable: false),
                    })
                .PrimaryKey(t => t.PackageID);
            
            CreateTable(
                "dbo.Subscribers",
                c => new
                    {
                        SubscriberId = c.String(nullable: false, maxLength: 13),
                        Name = c.String(nullable: false),
                        Email = c.String(nullable: false),
                        MonthsSubscribed = c.Int(nullable: false),
                        SubscriptionFee = c.Double(nullable: false),
                        PackageID = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.SubscriberId)
                .ForeignKey("dbo.Packages", t => t.PackageID, cascadeDelete: true)
                .Index(t => t.PackageID);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.Subscribers", "PackageID", "dbo.Packages");
            DropIndex("dbo.Subscribers", new[] { "PackageID" });
            DropTable("dbo.Subscribers");
            DropTable("dbo.Packages");
        }
    }
}
