using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Data.Migrations
{
    /// <inheritdoc />
    public partial class CoursesUpdated : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "StudentId",
                table: "CourseProgress",
                newName: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_CourseProgress_CourseId_UserId",
                table: "CourseProgress",
                columns: new[] { "CourseId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_CourseProgress_UserId",
                table: "CourseProgress",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgress_AspNetUsers_UserId",
                table: "CourseProgress",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_CourseProgress_Courses_CourseId",
                table: "CourseProgress",
                column: "CourseId",
                principalTable: "Courses",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgress_AspNetUsers_UserId",
                table: "CourseProgress");

            migrationBuilder.DropForeignKey(
                name: "FK_CourseProgress_Courses_CourseId",
                table: "CourseProgress");

            migrationBuilder.DropIndex(
                name: "IX_CourseProgress_CourseId_UserId",
                table: "CourseProgress");

            migrationBuilder.DropIndex(
                name: "IX_CourseProgress_UserId",
                table: "CourseProgress");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "CourseProgress",
                newName: "StudentId");
        }
    }
}
