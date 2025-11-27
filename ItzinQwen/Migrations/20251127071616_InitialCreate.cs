using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ItzinQwen.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hexagrams",
                columns: table => new
                {
                    HexagramId = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Number = table.Column<int>(type: "INTEGER", nullable: false),
                    ChineseName = table.Column<string>(type: "TEXT", nullable: false),
                    Pinyin = table.Column<string>(type: "TEXT", nullable: false),
                    EnglishName = table.Column<string>(type: "TEXT", nullable: false),
                    RussianName = table.Column<string>(type: "TEXT", nullable: false),
                    BinarySequence = table.Column<string>(type: "TEXT", nullable: false),
                    JudgmentEN = table.Column<string>(type: "TEXT", nullable: false),
                    JudgmentRU = table.Column<string>(type: "TEXT", nullable: false),
                    ImageEN = table.Column<string>(type: "TEXT", nullable: false),
                    ImageRU = table.Column<string>(type: "TEXT", nullable: false),
                    TrigramAbove = table.Column<string>(type: "TEXT", nullable: false),
                    TrigramBelow = table.Column<string>(type: "TEXT", nullable: false),
                    SourceAttributionEN = table.Column<string>(type: "TEXT", nullable: false),
                    SourceAttributionRU = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hexagrams", x => x.HexagramId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Email = table.Column<string>(type: "TEXT", nullable: false),
                    PasswordHash = table.Column<string>(type: "TEXT", nullable: false),
                    FirstName = table.Column<string>(type: "TEXT", nullable: false),
                    LastName = table.Column<string>(type: "TEXT", nullable: false),
                    PreferredLanguage = table.Column<string>(type: "TEXT", nullable: false, defaultValue: "en"),
                    CreatedDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    LastLoginDate = table.Column<DateTime>(type: "TEXT", nullable: true),
                    IsEmailVerified = table.Column<bool>(type: "INTEGER", nullable: false),
                    TimeZone = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "HexagramLines",
                columns: table => new
                {
                    LineId = table.Column<Guid>(type: "TEXT", nullable: false),
                    HexagramId = table.Column<int>(type: "INTEGER", nullable: false),
                    LinePosition = table.Column<int>(type: "INTEGER", nullable: false),
                    LineTextEN = table.Column<string>(type: "TEXT", nullable: false),
                    LineTextRU = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HexagramLines", x => x.LineId);
                    table.ForeignKey(
                        name: "FK_HexagramLines_Hexagrams_HexagramId",
                        column: x => x.HexagramId,
                        principalTable: "Hexagrams",
                        principalColumn: "HexagramId");
                });

            migrationBuilder.CreateTable(
                name: "Consultations",
                columns: table => new
                {
                    ConsultationId = table.Column<Guid>(type: "TEXT", nullable: false),
                    UserId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Question = table.Column<string>(type: "TEXT", nullable: true),
                    ConsultationDate = table.Column<DateTime>(type: "TEXT", nullable: false),
                    PrimaryHexagramId = table.Column<int>(type: "INTEGER", nullable: false),
                    RelatingHexagramId = table.Column<int>(type: "INTEGER", nullable: true),
                    ChangingLines = table.Column<string>(type: "TEXT", nullable: false),
                    UserNotes = table.Column<string>(type: "TEXT", nullable: true),
                    CoinTossResults = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultations", x => x.ConsultationId);
                    table.ForeignKey(
                        name: "FK_Consultations_Hexagrams_PrimaryHexagramId",
                        column: x => x.PrimaryHexagramId,
                        principalTable: "Hexagrams",
                        principalColumn: "HexagramId");
                    table.ForeignKey(
                        name: "FK_Consultations_Hexagrams_RelatingHexagramId",
                        column: x => x.RelatingHexagramId,
                        principalTable: "Hexagrams",
                        principalColumn: "HexagramId",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Consultations_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_PrimaryHexagramId",
                table: "Consultations",
                column: "PrimaryHexagramId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_RelatingHexagramId",
                table: "Consultations",
                column: "RelatingHexagramId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_UserId",
                table: "Consultations",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_HexagramLines_HexagramId",
                table: "HexagramLines",
                column: "HexagramId");

            migrationBuilder.CreateIndex(
                name: "IX_Hexagrams_Number",
                table: "Hexagrams",
                column: "Number",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Consultations");

            migrationBuilder.DropTable(
                name: "HexagramLines");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Hexagrams");
        }
    }
}
