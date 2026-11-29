using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace MotoRegister.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVariants : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "Models",
                type: "text",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "Variants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Year = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    ModelId = table.Column<int>(type: "integer", nullable: false),
                    Chassis_Abs = table.Column<bool>(type: "boolean", nullable: true),
                    Chassis_Frame = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Chassis_FrontBrakes = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Chassis_FrontSuspension = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Chassis_FrontTravelMm = table.Column<int>(type: "integer", nullable: true),
                    Chassis_FrontTyre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Chassis_RakeDeg = table.Column<decimal>(type: "numeric", nullable: true),
                    Chassis_RearBrakes = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Chassis_RearSuspension = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Chassis_RearTravelMm = table.Column<int>(type: "integer", nullable: true),
                    Chassis_RearTyre = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    Chassis_TrailMm = table.Column<int>(type: "integer", nullable: true),
                    Dimensions_DryWeightKg = table.Column<int>(type: "integer", nullable: true),
                    Dimensions_FuelCapacityL = table.Column<decimal>(type: "numeric", nullable: true),
                    Dimensions_SeatHeightMm = table.Column<int>(type: "integer", nullable: true),
                    Dimensions_WetWeightKg = table.Column<int>(type: "integer", nullable: true),
                    Dimensions_WheelbaseMm = table.Column<int>(type: "integer", nullable: true),
                    Engine_Aspiration = table.Column<string>(type: "text", nullable: true),
                    Engine_BoreMm = table.Column<decimal>(type: "numeric", nullable: true),
                    Engine_CompressionRatio = table.Column<decimal>(type: "numeric", nullable: true),
                    Engine_Cooling = table.Column<string>(type: "text", nullable: true),
                    Engine_CylinderAngleDeg = table.Column<int>(type: "integer", nullable: true),
                    Engine_Cylinders = table.Column<int>(type: "integer", nullable: true),
                    Engine_Description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Engine_DisplacementCc = table.Column<int>(type: "integer", nullable: true),
                    Engine_Fuel = table.Column<string>(type: "text", nullable: true),
                    Engine_FuelSystem = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Engine_Layout = table.Column<string>(type: "text", nullable: true),
                    Engine_PowerKw = table.Column<decimal>(type: "numeric", nullable: true),
                    Engine_PowerRpm = table.Column<int>(type: "integer", nullable: true),
                    Engine_Stroke = table.Column<string>(type: "text", nullable: true),
                    Engine_StrokeMm = table.Column<decimal>(type: "numeric", nullable: true),
                    Engine_TorqueNm = table.Column<decimal>(type: "numeric", nullable: true),
                    Engine_TorqueRpm = table.Column<int>(type: "integer", nullable: true),
                    Transmission_Clutch = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Transmission_FinalDrive = table.Column<string>(type: "text", nullable: true),
                    Transmission_Gears = table.Column<int>(type: "integer", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Variants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Variants_Models_ModelId",
                        column: x => x.ModelId,
                        principalTable: "Models",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Variants_ModelId_Year_Name",
                table: "Variants",
                columns: new[] { "ModelId", "Year", "Name" },
                unique: true)
                .Annotation("Npgsql:NullsDistinct", false);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Variants");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "Models");
        }
    }
}
