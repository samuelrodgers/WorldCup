using System;

namespace Program360
{
    public class Soccer
    {
        public static string[] getRankings(string[] matches)
        {
            // Initialize data storing objects
            string groupName = matches[0]; 
            string[] justMatches = new string[matches.Length - 1];
            justMatches = matches.Skip(1).ToArray();
            List<Team> leaderboard = new List<Team>();
            PopulateLeaderboard(leaderboard, justMatches);
            
            // Loop through each match and store and update each Team object
            foreach (var match in justMatches)
            {
                var ((aName, aGoals, aPoints), 
                    (bName, bGoals, bPoints)) = ParseMatch(match);
                
                Team teamA = leaderboard.Find(o => o.name == aName);
                Team teamB = leaderboard.Find(o => o.name == bName);
                
                teamA.UpdateTeam(aGoals, aPoints, bGoals);
                teamB.UpdateTeam(bGoals, bPoints, aGoals);
            }
            
            // Calculate final rankings
            leaderboard.Sort();
            leaderboard.Reverse();
            string[] rankings = new string[leaderboard.Count+1];
            rankings[0] = groupName;
            // Add final rankings to the leaderboard
            for (int i=0; i<leaderboard.Count; i++)
            {
                rankings[i+1] = $"{i+1}) " + leaderboard[i];
            }
        
            return rankings;
        }
        /// <summary>
        /// Analyzes a match from its initial string form
        /// </summary>
        /// <param name="match">One unparsed item from matches string[]</param>
        /// <returns> a Tuple of two Tuples with each
        /// containing the team's information</returns>
        private static ((string aName, int aGoals, int aPoints), 
            (string bName, int bGoals, int bPoints)) ParseMatch(string match)
        {
            // Separate all the information 
            string teamA = match.Split('@')[0];
            string teamB = match.Split('@')[1];
            string aName = teamA.Split('#')[0];
            int aGoals = Convert.ToInt16(teamA.Split('#')[1]);
            string bName = teamB.Split('#')[1];
            int bGoals = Convert.ToInt16(teamB.Split('#')[0]);
            int aPoints = 0;
            int bPoints = 0;
            
            // Point Logic
            if (aGoals > bGoals)
            {
                aPoints += 3; 
            } else if (aGoals.Equals(bGoals))
            {
                aPoints += 1;
                bPoints += 1;
            } else  {
                bPoints += 3;
            }

            return ((aName, aGoals, aPoints), (bName, bGoals, bPoints));
            
        }

        /// <summary>
        /// Populates the leaderboard with names of the 4 teams of the group
        /// </summary>
        /// <param name="board">The leaderboard instance</param>
        /// <param name="matchList">The list of only matches unparsed</param>
        private static void PopulateLeaderboard(List<Team> board, 
            string[] matchList)
        {
            List<string> teamNames = new List<string>();
            
            for (int i = 0; i < matchList.Length; i++)
            {
                string teamA = matchList[i].Split('@')[0].Split('#')[0];
                string teamB = matchList[i].Split('@')[1].Split('#')[1];

                if (!teamNames.Contains(teamA))
                {
                    teamNames.Add(teamA);
                }
                if (!teamNames.Contains(teamB))
                {
                    teamNames.Add(teamB);
                }
            }

            foreach (var teamName in teamNames)
            {
                board.Add(new Team(teamName));
            }
        }
        
        static void Main(string[] args)
        {
            
        }
    }
}