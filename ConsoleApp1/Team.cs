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