using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HealthCommBackend.Migrations
{
    /// <inheritdoc />
    public partial class SeedSamplePrescriptions : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Prescriptions",
                columns: new[] { "Id", "ActiveStatus", "DateFilled", "DatePrescribed", "ExpirationDate", "Instructions", "LastSyncedAt", "MedicationName", "PatientId", "PrescriberId", "ReasonForPrescription", "RefillsRemaining", "SNOMEDDrugCode", "SNOMEDReasonCode" },
                values: new object[,]
                {
                    { 1, "active", null, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc), "10mg once daily", null, "Lisinopril", "patient-user-001", "practitioner-user-001", "Hypertension", 3, "386873009", "38341003" },
                    { 2, "active", null, new DateTime(2026, 11, 1, 0, 0, 0, 0, DateTimeKind.Utc), new DateTime(2027, 12, 31, 0, 0, 0, 0, DateTimeKind.Utc), "500mg twice daily with meals", null, "Metformin", "patient-user-001", "practitioner-user-001", "Type 2 diabetes mellitus", 0, "372567009", "44054006" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Prescriptions",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
