using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Mission10.Data;
using System.Linq; // Add this!

namespace Mission10.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class BowlerLeagueController : ControllerBase
    {
        private BowlingLeagueContext _bowlerContext;
        public BowlerLeagueController(BowlingLeagueContext temp)
        {
            _bowlerContext = temp;
        }

        // Bowlers Table
        [HttpGet("bowlerinfo", Name = "GetBowlers")]
        public IEnumerable<Bowler> Get() 
        {
            var bowlers = _bowlerContext.Bowlers.Include(x => x.Team)
        // .Trim() removes hidden spaces, .ToUpper() ignores casing
        .Where(x => x.Team.TeamName.Trim().ToUpper() == "MARLINS" ||
                    x.Team.TeamName.Trim().ToUpper() == "SHARKS")
        .ToList();

            return bowlers;
        }

        // This is the BowlerScores Table
        [HttpGet("scores", Name = "GetBowlerScores")]
        public IEnumerable<BowlerScore> GetBowlerScores()
        {
            var BowlerScores = _bowlerContext.BowlerScores.ToList();

            return BowlerScores;
        }

        // This is the MatchGames Table
        [HttpGet("matches", Name = "GetMatchGame")]
        public IEnumerable<MatchGame> GetMatchGame()
        {
            var MatchGame = _bowlerContext.MatchGames.ToList();

            return MatchGame;
        }

        // This is the Team Table
        [HttpGet("teams", Name = "GetTeam")]
        public IEnumerable<Team> GetTeam()
        {
            var Team = _bowlerContext.Teams.ToList();

            return Team;
        }

        // This is the Tournament Table
        [HttpGet("tourneys", Name = "GetTournament")]
        public IEnumerable<Tournament> GetTournament()
        {
            var Tournament = _bowlerContext.Tournaments.ToList();

            return Tournament;
        }

        // This is the TourneyMatch Table
        [HttpGet(Name = "GetTourneyMatch")]
        public IEnumerable<TourneyMatch> GetTourneyMatch()
        {
            var TourneyMatch = _bowlerContext.TourneyMatches.ToList();

            return TourneyMatch;
        }

        // This is the ZtblBowlerRating Table
        [HttpGet("ratings", Name = "GetZtblBowlerRating")]
        public IEnumerable<ZtblBowlerRating> GetZtblBowlerRating()
        {
            var ZtblBowlerRating = _bowlerContext.ZtblBowlerRatings.ToList();

            return ZtblBowlerRating;
        }

        // This is the ZtblSkipLabel Table
        [HttpGet("labels", Name = "GetZtblSkipLabel")]
        public IEnumerable<ZtblSkipLabel> GetZtblSkipLabel()
        {
            var ZtblSkipLabel = _bowlerContext.ZtblSkipLabels.ToList();

            return ZtblSkipLabel;
        }

        // This is the ZtblSkipLabel Table
        [HttpGet("week", Name = "GetZtblWeek")]
        public IEnumerable<ZtblWeek> GetZtblWeek()
        {
            var ZtblWeek = _bowlerContext.ZtblWeeks.ToList();

            return ZtblWeek;
        }
    }
}
