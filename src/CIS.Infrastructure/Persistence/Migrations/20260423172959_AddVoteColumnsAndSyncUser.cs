using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CIS.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddVoteColumnsAndSyncUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Ideas_Topics_TopicId",
                table: "Ideas");

            migrationBuilder.DropForeignKey(
                name: "FK_Ideas_users_AuthorId",
                table: "Ideas");

            migrationBuilder.DropForeignKey(
                name: "FK_Topics_users_AuthorId",
                table: "Topics");

            migrationBuilder.DropForeignKey(
                name: "FK_Votes_Ideas_IdeaId",
                table: "Votes");

            migrationBuilder.DropForeignKey(
                name: "FK_Votes_users_UserId",
                table: "Votes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Votes",
                table: "Votes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Topics",
                table: "Topics");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Ideas",
                table: "Ideas");

            migrationBuilder.RenameTable(
                name: "Votes",
                newName: "votes");

            migrationBuilder.RenameTable(
                name: "Topics",
                newName: "topics");

            migrationBuilder.RenameTable(
                name: "Ideas",
                newName: "ideas");

            migrationBuilder.RenameIndex(
                name: "IX_Votes_UserId_IdeaId",
                table: "votes",
                newName: "IX_votes_UserId_IdeaId");

            migrationBuilder.RenameIndex(
                name: "IX_Votes_IdeaId",
                table: "votes",
                newName: "IX_votes_IdeaId");

            migrationBuilder.RenameIndex(
                name: "IX_Topics_AuthorId",
                table: "topics",
                newName: "IX_topics_AuthorId");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "ideas",
                newName: "Content");

            migrationBuilder.RenameColumn(
                name: "AuthorId",
                table: "ideas",
                newName: "UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Ideas_TopicId",
                table: "ideas",
                newName: "IX_ideas_TopicId");

            migrationBuilder.RenameIndex(
                name: "IX_Ideas_AuthorId",
                table: "ideas",
                newName: "IX_ideas_UserId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "VotedAt",
                table: "votes",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "topics",
                type: "varchar(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "topics",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "topics",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "ideas",
                type: "varchar(100)",
                maxLength: 100,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "longtext")
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "ideas",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)");

            migrationBuilder.AddColumn<bool>(
                name: "Active",
                table: "ideas",
                type: "tinyint(1)",
                nullable: false,
                defaultValue: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_votes",
                table: "votes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_topics",
                table: "topics",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_ideas",
                table: "ideas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ideas_topics_TopicId",
                table: "ideas",
                column: "TopicId",
                principalTable: "topics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ideas_users_UserId",
                table: "ideas",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_topics_users_AuthorId",
                table: "topics",
                column: "AuthorId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_votes_ideas_IdeaId",
                table: "votes",
                column: "IdeaId",
                principalTable: "ideas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_votes_users_UserId",
                table: "votes",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ideas_topics_TopicId",
                table: "ideas");

            migrationBuilder.DropForeignKey(
                name: "FK_ideas_users_UserId",
                table: "ideas");

            migrationBuilder.DropForeignKey(
                name: "FK_topics_users_AuthorId",
                table: "topics");

            migrationBuilder.DropForeignKey(
                name: "FK_votes_ideas_IdeaId",
                table: "votes");

            migrationBuilder.DropForeignKey(
                name: "FK_votes_users_UserId",
                table: "votes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_votes",
                table: "votes");

            migrationBuilder.DropPrimaryKey(
                name: "PK_topics",
                table: "topics");

            migrationBuilder.DropPrimaryKey(
                name: "PK_ideas",
                table: "ideas");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "topics");

            migrationBuilder.DropColumn(
                name: "Active",
                table: "ideas");

            migrationBuilder.RenameTable(
                name: "votes",
                newName: "Votes");

            migrationBuilder.RenameTable(
                name: "topics",
                newName: "Topics");

            migrationBuilder.RenameTable(
                name: "ideas",
                newName: "Ideas");

            migrationBuilder.RenameIndex(
                name: "IX_votes_UserId_IdeaId",
                table: "Votes",
                newName: "IX_Votes_UserId_IdeaId");

            migrationBuilder.RenameIndex(
                name: "IX_votes_IdeaId",
                table: "Votes",
                newName: "IX_Votes_IdeaId");

            migrationBuilder.RenameIndex(
                name: "IX_topics_AuthorId",
                table: "Topics",
                newName: "IX_Topics_AuthorId");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "Ideas",
                newName: "AuthorId");

            migrationBuilder.RenameColumn(
                name: "Content",
                table: "Ideas",
                newName: "Description");

            migrationBuilder.RenameIndex(
                name: "IX_ideas_TopicId",
                table: "Ideas",
                newName: "IX_Ideas_TopicId");

            migrationBuilder.RenameIndex(
                name: "IX_ideas_UserId",
                table: "Ideas",
                newName: "IX_Ideas_AuthorId");

            migrationBuilder.AlterColumn<DateTime>(
                name: "VotedAt",
                table: "Votes",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Topics",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(200)",
                oldMaxLength: 200)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Topics",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AlterColumn<string>(
                name: "Title",
                table: "Ideas",
                type: "longtext",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(100)",
                oldMaxLength: 100)
                .Annotation("MySql:CharSet", "utf8mb4")
                .OldAnnotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Ideas",
                type: "datetime(6)",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(6)",
                oldDefaultValueSql: "CURRENT_TIMESTAMP");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Votes",
                table: "Votes",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Topics",
                table: "Topics",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Ideas",
                table: "Ideas",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Ideas_Topics_TopicId",
                table: "Ideas",
                column: "TopicId",
                principalTable: "Topics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ideas_users_AuthorId",
                table: "Ideas",
                column: "AuthorId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Topics_users_AuthorId",
                table: "Topics",
                column: "AuthorId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Votes_Ideas_IdeaId",
                table: "Votes",
                column: "IdeaId",
                principalTable: "Ideas",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Votes_users_UserId",
                table: "Votes",
                column: "UserId",
                principalTable: "users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
