using System;
using IrrigationScada.Web.Data;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace IrrigationScada.Web.Data.Migrations
{
    /// <summary>
    /// Лабораторна робота №10: таблиця dbo.LoginEvents (журнал входів)
    /// і колонка SavedBy у dbo.SensorSamples (хто зберіг показання).
    /// Згенеровано командою: Add-Migration LoginJournalAndSavedBy
    /// </summary>
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261124120000_LoginJournalAndSavedBy")]
    public partial class LoginJournalAndSavedBy : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SavedBy",
                table: "SensorSamples",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "LoginEvents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UserName = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Succeeded = table.Column<bool>(type: "bit", nullable: false),
                    Result = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IpAddress = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TimeUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LoginEvents", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "LoginEvents");
            migrationBuilder.DropColumn(name: "SavedBy", table: "SensorSamples");
        }
    }
}
