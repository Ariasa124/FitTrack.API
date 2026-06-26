using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FitTrack.API.Migrations
{
    /// <inheritdoc />
    // PATCH MIGRATION: memperbaiki mismatch tipe data yang bikin Guid.Parse() selalu
    // gagal di FitnessPlansController & DailyLogsController, dan menyambungkan DailyLogs
    // ke Programs (WorkoutProgram) yang memang dipakai di UI, bukan ke FitnessPlans yang
    // gak pernah ditampilkan di mana pun.
    //
    // Postgres gak bisa langsung cast uuid -> integer, jadi kolom lama di-drop lalu
    // dibuat ulang dengan tipe yang benar. Kalau di database lo udah ada data lama di
    // tabel FitnessPlans/DailyLogs, data di kolom CoachId/ClientId/PlanId yang lama bakal
    // ikut hilang (datanya emang gak pernah valid sejak awal karena bug ini).
    public partial class FixUserAndDailyLogTypes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // --- FitnessPlans.CoachId: uuid -> integer ---
            migrationBuilder.DropColumn(
                name: "CoachId",
                table: "FitnessPlans");

            migrationBuilder.AddColumn<int>(
                name: "CoachId",
                table: "FitnessPlans",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // --- DailyLogs.ClientId: uuid -> integer ---
            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "DailyLogs");

            migrationBuilder.AddColumn<int>(
                name: "ClientId",
                table: "DailyLogs",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            // --- DailyLogs.PlanId (uuid, nunjuk FitnessPlans) -> WorkoutProgramId (integer, nunjuk Programs) ---
            migrationBuilder.DropColumn(
                name: "PlanId",
                table: "DailyLogs");

            migrationBuilder.AddColumn<int>(
                name: "WorkoutProgramId",
                table: "DailyLogs",
                type: "integer",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "WorkoutProgramId",
                table: "DailyLogs");

            migrationBuilder.AddColumn<Guid>(
                name: "PlanId",
                table: "DailyLogs",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.DropColumn(
                name: "ClientId",
                table: "DailyLogs");

            migrationBuilder.AddColumn<Guid>(
                name: "ClientId",
                table: "DailyLogs",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);

            migrationBuilder.DropColumn(
                name: "CoachId",
                table: "FitnessPlans");

            migrationBuilder.AddColumn<Guid>(
                name: "CoachId",
                table: "FitnessPlans",
                type: "uuid",
                nullable: false,
                defaultValue: Guid.Empty);
        }
    }
}
