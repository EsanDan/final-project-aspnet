using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LeagueManager.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Courses",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Location = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Par = table.Column<int>(type: "int", nullable: false),
                    Designer = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    KnownFor = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Courses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Teams",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    City = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Wins = table.Column<int>(type: "int", nullable: false),
                    Losses = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Teams", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Players",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Handicap = table.Column<decimal>(type: "decimal(4,1)", precision: 4, scale: 1, nullable: false),
                    TeamId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Players", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Players_Teams_TeamId",
                        column: x => x.TeamId,
                        principalTable: "Teams",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Designer", "KnownFor", "Location", "Name", "Par" },
                values: new object[,]
                {
                    { 1, "Alister MacKenzie and Bobby Jones", "Home of the Masters", "Augusta, Georgia", "Augusta National Golf Club", 72 },
                    { 2, "Jack Neville and Douglas Grant", "Cliffside holes along the Pacific Ocean", "Pebble Beach, California", "Pebble Beach Golf Links", 72 },
                    { 3, "Pete Dye", "The Players Championship and the island green 17th", "Ponte Vedra Beach, Florida", "TPC Sawgrass (Stadium Course)", 72 },
                    { 4, "Shaped by nature over centuries", "The Home of Golf and the Open Championship", "St Andrews, Scotland", "Old Course at St Andrews", 72 },
                    { 5, "Jack Nicklaus", "The Memorial Tournament", "Dublin, Ohio", "Muirfield Village Golf Club", 72 },
                    { 6, "Donald Ross", "Turtleback greens and U.S. Open history", "Pinehurst, North Carolina", "Pinehurst No. 2", 70 }
                });

            migrationBuilder.InsertData(
                table: "Teams",
                columns: new[] { "Id", "City", "Losses", "Name", "Wins" },
                values: new object[,]
                {
                    { 1, "Columbus", 2, "Birdie Bunch", 8 },
                    { 2, "Cincinnati", 3, "Eagle Eyes", 7 },
                    { 3, "Dayton", 6, "Sand Trappers", 4 }
                });

            migrationBuilder.InsertData(
                table: "Players",
                columns: new[] { "Id", "FirstName", "Handicap", "LastName", "TeamId" },
                values: new object[,]
                {
                    { 1, "Marcus", 8.4m, "Hill", 1 },
                    { 2, "Ava", 12.1m, "Turner", 1 },
                    { 3, "Jordan", 5.6m, "Lee", 2 },
                    { 4, "Priya", 15.2m, "Shah", 2 },
                    { 5, "Sam", 18.3m, "Patel", 3 },
                    { 6, "Chris", 21.7m, "Morgan", 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Players_TeamId",
                table: "Players",
                column: "TeamId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Courses");

            migrationBuilder.DropTable(
                name: "Players");

            migrationBuilder.DropTable(
                name: "Teams");
        }
    }
}
