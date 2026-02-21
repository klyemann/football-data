using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace football_data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Leagues",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ApiLeagueId = table.Column<int>(type: "INTEGER", nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Type = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    LogoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    CountryName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    CountryCode = table.Column<string>(type: "TEXT", maxLength: 32, nullable: true),
                    CountryFlagUrl = table.Column<string>(type: "TEXT", nullable: true),
                    IsSeason2024Available = table.Column<bool>(type: "INTEGER", nullable: false),
                    IsSeason2025Available = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Leagues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fixtures",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    ApiFixtureId = table.Column<int>(type: "INTEGER", nullable: false),
                    LeagueId = table.Column<int>(type: "INTEGER", nullable: false),
                    Season = table.Column<int>(type: "INTEGER", nullable: false),
                    DateUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: false),
                    Timestamp = table.Column<long>(type: "INTEGER", nullable: true),
                    Referee = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Timezone = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    VenueName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    VenueCity = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    StatusLong = table.Column<string>(type: "TEXT", maxLength: 100, nullable: true),
                    StatusShort = table.Column<string>(type: "TEXT", maxLength: 16, nullable: true),
                    ElapsedMinutes = table.Column<int>(type: "INTEGER", nullable: true),
                    Round = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    HomeTeamId = table.Column<int>(type: "INTEGER", nullable: false),
                    HomeTeamName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    HomeTeamLogoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    AwayTeamId = table.Column<int>(type: "INTEGER", nullable: false),
                    AwayTeamName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    AwayTeamLogoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    GoalsHome = table.Column<int>(type: "INTEGER", nullable: true),
                    GoalsAway = table.Column<int>(type: "INTEGER", nullable: true),
                    HalftimeHome = table.Column<int>(type: "INTEGER", nullable: true),
                    HalftimeAway = table.Column<int>(type: "INTEGER", nullable: true),
                    FulltimeHome = table.Column<int>(type: "INTEGER", nullable: true),
                    FulltimeAway = table.Column<int>(type: "INTEGER", nullable: true),
                    ExraTimeHome = table.Column<int>(type: "INTEGER", nullable: true),
                    ExtraTimeAway = table.Column<int>(type: "INTEGER", nullable: true),
                    PenaltyHome = table.Column<int>(type: "INTEGER", nullable: true),
                    PenaltyAway = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fixtures", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Fixtures_Leagues_LeagueId",
                        column: x => x.LeagueId,
                        principalTable: "Leagues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LeagueSeasonSyncs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LeagueId = table.Column<int>(type: "INTEGER", nullable: false),
                    Season = table.Column<int>(type: "INTEGER", nullable: false),
                    LastStandingsSyncUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: true),
                    LastFixturesSyncUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LeagueSeasonSyncs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_LeagueSeasonSyncs_Leagues_LeagueId",
                        column: x => x.LeagueId,
                        principalTable: "Leagues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Standings",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    LeagueId = table.Column<int>(type: "INTEGER", nullable: false),
                    Season = table.Column<int>(type: "INTEGER", nullable: false),
                    TeamId = table.Column<int>(type: "INTEGER", nullable: false),
                    TeamName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    TeamLogoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Rank = table.Column<int>(type: "INTEGER", nullable: false),
                    Points = table.Column<int>(type: "INTEGER", nullable: false),
                    GoalsDiff = table.Column<int>(type: "INTEGER", nullable: false),
                    GroupName = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    Form = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    Status = table.Column<string>(type: "TEXT", maxLength: 64, nullable: true),
                    Description = table.Column<string>(type: "TEXT", maxLength: 256, nullable: true),
                    Played = table.Column<int>(type: "INTEGER", nullable: false),
                    Win = table.Column<int>(type: "INTEGER", nullable: false),
                    Draw = table.Column<int>(type: "INTEGER", nullable: false),
                    Lose = table.Column<int>(type: "INTEGER", nullable: false),
                    GoalsFor = table.Column<int>(type: "INTEGER", nullable: false),
                    GoalsAgainst = table.Column<int>(type: "INTEGER", nullable: false),
                    UpdatedAtApiUtc = table.Column<DateTimeOffset>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Standings", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Standings_Leagues_LeagueId",
                        column: x => x.LeagueId,
                        principalTable: "Leagues",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Fixtures_ApiFixtureId",
                table: "Fixtures",
                column: "ApiFixtureId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fixtures_LeagueId_Season_DateUtc",
                table: "Fixtures",
                columns: new[] { "LeagueId", "Season", "DateUtc" });

            migrationBuilder.CreateIndex(
                name: "IX_Leagues_ApiLeagueId",
                table: "Leagues",
                column: "ApiLeagueId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LeagueSeasonSyncs_LeagueId_Season",
                table: "LeagueSeasonSyncs",
                columns: new[] { "LeagueId", "Season" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Standings_LeagueId_Season_TeamId",
                table: "Standings",
                columns: new[] { "LeagueId", "Season", "TeamId" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Fixtures");

            migrationBuilder.DropTable(
                name: "LeagueSeasonSyncs");

            migrationBuilder.DropTable(
                name: "Standings");

            migrationBuilder.DropTable(
                name: "Leagues");
        }
    }
}
