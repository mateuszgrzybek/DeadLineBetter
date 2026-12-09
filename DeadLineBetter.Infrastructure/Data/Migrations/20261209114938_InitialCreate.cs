using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeadLineBetter.Infrastructure.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "groups",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_groups", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "group_join_codes",
                columns: table => new
                {
                    group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    code_hash = table.Column<string>(type: "text", nullable: false),
                    encrypted_code = table.Column<string>(type: "text", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_group_join_codes", x => x.group_id);
                    table.ForeignKey(
                        name: "fk_group_join_codes_groups_group_id",
                        column: x => x.group_id,
                        principalTable: "groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "group_memberships",
                columns: table => new
                {
                    group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    role = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_group_memberships", x => new { x.group_id, x.user_id });
                    table.ForeignKey(
                        name: "fk_group_memberships_groups_group_id",
                        column: x => x.group_id,
                        principalTable: "groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "answer_options",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    text = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_answer_options", x => x.id);
                    table.UniqueConstraint("ak_answer_options_id_question_id", x => new { x.id, x.question_id });
                });

            migrationBuilder.CreateTable(
                name: "questions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    group_id = table.Column<Guid>(type: "uuid", nullable: false),
                    creator_user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_text = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: false),
                    deadline_in_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    cancelled_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    question_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    correct_answer_option_id = table.Column<Guid>(type: "uuid", nullable: true),
                    correct_answer = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_questions", x => x.id);
                    table.CheckConstraint("ck_questions_correct_answer_matches_type", "(question_type = 'Numeric' AND correct_answer_option_id IS NULL) OR (question_type = 'MultipleChoice' AND correct_answer IS NULL)");
                    table.ForeignKey(
                        name: "fk_questions_answer_options_correct_answer_option_id_id",
                        columns: x => new { x.correct_answer_option_id, x.id },
                        principalTable: "answer_options",
                        principalColumns: new[] { "id", "question_id" });
                    table.ForeignKey(
                        name: "fk_questions_groups_group_id",
                        column: x => x.group_id,
                        principalTable: "groups",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "predictions",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    question_id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    created_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    updated_at_utc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    prediction_type = table.Column<string>(type: "character varying(32)", maxLength: 32, nullable: false),
                    answer_option_id = table.Column<Guid>(type: "uuid", nullable: true),
                    value = table.Column<decimal>(type: "numeric", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_predictions", x => x.id);
                    table.CheckConstraint("ck_predictions_prediction_matches_type", "(prediction_type = 'Numeric' AND answer_option_id IS NULL AND value IS NOT NULL) OR (prediction_type = 'MultipleChoice' AND answer_option_id IS NOT NULL AND value IS NULL)");
                    table.ForeignKey(
                        name: "fk_predictions_answer_options_answer_option_id_question_id",
                        columns: x => new { x.answer_option_id, x.question_id },
                        principalTable: "answer_options",
                        principalColumns: new[] { "id", "question_id" });
                    table.ForeignKey(
                        name: "fk_predictions_questions_question_id",
                        column: x => x.question_id,
                        principalTable: "questions",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_answer_options_question_id",
                table: "answer_options",
                column: "question_id");

            migrationBuilder.CreateIndex(
                name: "ix_group_join_codes_code_hash",
                table: "group_join_codes",
                column: "code_hash",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_group_memberships_single_organizer",
                table: "group_memberships",
                column: "group_id",
                unique: true,
                filter: "role = 1");

            migrationBuilder.CreateIndex(
                name: "ix_group_memberships_user_id",
                table: "group_memberships",
                column: "user_id");

            migrationBuilder.CreateIndex(
                name: "ix_predictions_answer_option_id_question_id",
                table: "predictions",
                columns: new[] { "answer_option_id", "question_id" });

            migrationBuilder.CreateIndex(
                name: "ix_predictions_question_id_user_id",
                table: "predictions",
                columns: new[] { "question_id", "user_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_questions_correct_answer_option_id_id",
                table: "questions",
                columns: new[] { "correct_answer_option_id", "id" });

            migrationBuilder.CreateIndex(
                name: "ix_questions_group_id",
                table: "questions",
                column: "group_id");

            migrationBuilder.AddForeignKey(
                name: "fk_answer_options_questions_question_id",
                table: "answer_options",
                column: "question_id",
                principalTable: "questions",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_answer_options_questions_question_id",
                table: "answer_options");

            migrationBuilder.DropTable(
                name: "group_join_codes");

            migrationBuilder.DropTable(
                name: "group_memberships");

            migrationBuilder.DropTable(
                name: "predictions");

            migrationBuilder.DropTable(
                name: "questions");

            migrationBuilder.DropTable(
                name: "answer_options");

            migrationBuilder.DropTable(
                name: "groups");
        }
    }
}
