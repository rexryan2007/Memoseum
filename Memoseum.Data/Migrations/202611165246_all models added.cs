using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Memoseum.Data.Migrations
{
    /// <inheritdoc />
    public partial class allmodelsadded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateOnly>(
                name: "EntryDate",
                table: "Entries",
                type: "TEXT",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.AddColumn<int>(
                name: "PointsEarned",
                table: "Entries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<Guid>(
                name: "TemplateId",
                table: "Entries",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WordCount",
                table: "Entries",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "EntryEntry",
                columns: table => new
                {
                    CitedById = table.Column<Guid>(type: "TEXT", nullable: false),
                    CitesId = table.Column<Guid>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntryEntry", x => new { x.CitedById, x.CitesId });
                    table.ForeignKey(
                        name: "FK_EntryEntry_Entries_CitedById",
                        column: x => x.CitedById,
                        principalTable: "Entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntryEntry_Entries_CitesId",
                        column: x => x.CitesId,
                        principalTable: "Entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Templates",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Description = table.Column<string>(type: "TEXT", nullable: true),
                    IsArchived = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Templates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UserSettings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PointsPerWord = table.Column<double>(type: "REAL", nullable: false),
                    DailyPointQuota = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserSettings", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TemplateFields",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    TemplateId = table.Column<Guid>(type: "TEXT", nullable: false),
                    Prompt = table.Column<string>(type: "TEXT", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    PointsForCompletion = table.Column<int>(type: "INTEGER", nullable: false),
                    MinWordCount = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TemplateFields", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TemplateFields_Templates_TemplateId",
                        column: x => x.TemplateId,
                        principalTable: "Templates",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "EntryAnswers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    EntryId = table.Column<Guid>(type: "TEXT", nullable: false),
                    TemplateFieldId = table.Column<Guid>(type: "TEXT", nullable: true),
                    Prompt = table.Column<string>(type: "TEXT", nullable: false),
                    SortOrder = table.Column<int>(type: "INTEGER", nullable: false),
                    RichText = table.Column<string>(type: "TEXT", nullable: false),
                    PlainText = table.Column<string>(type: "TEXT", nullable: false),
                    WordCount = table.Column<int>(type: "INTEGER", nullable: false),
                    IsFilled = table.Column<bool>(type: "INTEGER", nullable: false),
                    PointsAwarded = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EntryAnswers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_EntryAnswers_Entries_EntryId",
                        column: x => x.EntryId,
                        principalTable: "Entries",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_EntryAnswers_TemplateFields_TemplateFieldId",
                        column: x => x.TemplateFieldId,
                        principalTable: "TemplateFields",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "UserSettings",
                columns: new[] { "Id", "DailyPointQuota", "PointsPerWord" },
                values: new object[] { 1, 100, 0.10000000000000001 });

            migrationBuilder.CreateIndex(
                name: "IX_Entries_EntryDate",
                table: "Entries",
                column: "EntryDate");

            migrationBuilder.CreateIndex(
                name: "IX_Entries_TemplateId",
                table: "Entries",
                column: "TemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_EntryAnswers_EntryId",
                table: "EntryAnswers",
                column: "EntryId");

            migrationBuilder.CreateIndex(
                name: "IX_EntryAnswers_TemplateFieldId",
                table: "EntryAnswers",
                column: "TemplateFieldId");

            migrationBuilder.CreateIndex(
                name: "IX_EntryEntry_CitesId",
                table: "EntryEntry",
                column: "CitesId");

            migrationBuilder.CreateIndex(
                name: "IX_TemplateFields_TemplateId",
                table: "TemplateFields",
                column: "TemplateId");

            migrationBuilder.AddForeignKey(
                name: "FK_Entries_Templates_TemplateId",
                table: "Entries",
                column: "TemplateId",
                principalTable: "Templates",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Entries_Templates_TemplateId",
                table: "Entries");

            migrationBuilder.DropTable(
                name: "EntryAnswers");

            migrationBuilder.DropTable(
                name: "EntryEntry");

            migrationBuilder.DropTable(
                name: "UserSettings");

            migrationBuilder.DropTable(
                name: "TemplateFields");

            migrationBuilder.DropTable(
                name: "Templates");

            migrationBuilder.DropIndex(
                name: "IX_Entries_EntryDate",
                table: "Entries");

            migrationBuilder.DropIndex(
                name: "IX_Entries_TemplateId",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "EntryDate",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "PointsEarned",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "TemplateId",
                table: "Entries");

            migrationBuilder.DropColumn(
                name: "WordCount",
                table: "Entries");
        }
    }
}
