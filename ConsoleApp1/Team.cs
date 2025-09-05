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
        return this.name.CompareTo(other.name);
    }
    
    public override string ToString()
    {
        return $"{name} {points}p, {gamesPlayed}g " +
               $"({gamesWon}-{gamesTied}-{gamesLost}), " +
               $"{goalDiff}gd ({goalsScored}-{goalsAgainst})";
    }
}