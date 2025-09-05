namespace Program360;

public struct Team : IComparable<Team>
{
    public string name;
    public Int16 points;
    public int gamesPlayed;
    public int gamesWon;
    public int gamesTied;
    public int gamesLost;
    public int goalDiff;
    public int goalsScored;
    public int goalsAgainst;
    
    public int CompareTo(Team other)
    {
        return this.name.CompareTo(other.name);
    }
}