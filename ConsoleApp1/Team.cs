namespace Program360;

public class Team : IComparable<Team>
{
    public string name;
    public int points;
    public int gamesPlayed;
    public int gamesWon;
    public int gamesTied;
    public int gamesLost;
    public int goalDiff;
    public int goalsScored;
    public int goalsAgainst;
    
    public Team(string teamName) 
    {
        this.name = teamName;
        this.points = 0;
        this.gamesPlayed = 0;
        this.gamesWon = 0;
        this.gamesTied = 0;
        this.gamesLost = 0;
        this.goalDiff = 0;
        this.goalsScored = 0;
        this.goalsAgainst = 0;
    }
    
    /// <summary>
    /// Modifies this instance of Team to reflect 
    /// their performance in a match
    /// </summary>
    /// <param name="team">The team being updated</param>
    /// <param name="goals">The number of goals they scored</param>
    /// <param name="points">The number of points they got</param>
    /// <param name="opGoals">The number of goals the opponent scored</param>
    public void UpdateTeam(int goals, int points, int opGoals)
    {
        // TODO this is where most of the logic goes for stat tracking
        this.points += points;
        gamesPlayed += 1;
        if (points == 3) { this.gamesWon += 1;}
        else if (points == 1) { this.gamesTied += 1;}
        else if (points == 0) { this.gamesLost += 1;}
        else { throw new ArgumentException("Points must be 0, 1 or 3.", 
            "points");}

        goalDiff += goals - opGoals;
        goalsScored += goals;
        goalsAgainst += opGoals;
    }
    
    public int CompareTo(Team other)
    {
        //return this.points.CompareTo(other.points);
        if (this.points != other.points)
        {
            return this.points.CompareTo(other.points);
        }
        if (this.gamesWon != other.gamesWon)
        {
            return this.gamesWon.CompareTo(other.gamesWon);
        }
        if (this.goalDiff != other.goalDiff)
        {
            return this.goalDiff.CompareTo(other.goalDiff);
        }
        if (this.goalsScored != other.goalsScored)
        {
            return this.goalsScored.CompareTo(other.goalsScored);
        }
        if (this.gamesPlayed != other.gamesPlayed)
        {
            return other.gamesPlayed.CompareTo(this.gamesPlayed);
        }
        if (this.name != other.name)
        {
            return other.name.CompareTo(this.name);
        }
        else
        {
            return 0;
        }
    }
    
    public override string ToString()
    {
        return $"{name} {points}p, {gamesPlayed}g " +
               $"({gamesWon}-{gamesTied}-{gamesLost}), " +
               $"{goalDiff}gd ({goalsScored}-{goalsAgainst})";
    }
}