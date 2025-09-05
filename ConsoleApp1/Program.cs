using System;

namespace Program360
{
    public class Soccer
    {
        public static string[] getRankings(string[] matches)
        {
            string[] rankings = new string[matches.Length];
            string groupName = matches[0]; 
            string[] justMatches = new string[matches.Length - 1];
            justMatches = matches.Skip(1).ToArray();
            List<Team> leaderboard = new List<Team>();
            
            Console.WriteLine("Running...");
            
            
            //TODO parse string array "matches"
            //  - Index 0 is the name of the group
            //  - Each string in subsequent indexes is a string
            //    representing the results of a match. This in 
            //    itself needs to be parsed
            
            //  Use a function to go through a match result
            //    and store information. Example:
            // var ((aName, aGoals, aPoints), 
            //     (bName, bGoals, bPoints)) = parseMatch(matches[4]);
            // Console.WriteLine($"{aName} scored {aGoals} goals and earned {aPoints} points");
            // Console.WriteLine($"{bName} scored {bGoals} goals and earned {bPoints} points");
            
            // Loop through each match and store information in a Team object
            foreach (var match in justMatches)
            {
                var ((aName, aGoals, aPoints), 
                    (bName, bGoals, bPoints)) = parseMatch(match);
                foreach (var team in leaderboard)
                {
                    if (team.name.Equals(aName))
                    {
                        //TODO create function for the following line
                        //updateTeam(team, aGoals, aPoints, bGoals);
                        // -----------
                        // This should do all the calculations updating 
                        // values b-i
                    }
                }
            }
            
            //TODO Convert data types into specified String 
            //    format for output
            
            
            
            return rankings;
        }
        /// <summary>
        /// Analyzes a match from its initial string form
        /// </summary>
        /// <param name="match"></param>
        /// <returns> a Tuple of two Tuples with each
        /// containing the team's information</returns>
        private static ((string aName, int aGoals, int aPoints), 
            (string bName, int bGoals, int bPoints)) parseMatch(string match)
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
        static void Main(string[] args)
        {
            string[] input = new string[] {
                "World Cup 2010: Group A",
                "South Africa#1@1#Mexico",
                "Uruguay#0@0#France",
                "South Africa#0@3#Uruguay",
                "France#0@2#Mexico",
                "Mexico#0@1#Uruguay",
                "France#1@2#South Africa" 
            };
            Soccer.getRankings(input);
        }
    }
}