namespace AdventOfCode;

public class Day02 : BaseDay
{
    private readonly string _input;

    public Day02()
    {
        _input = File.ReadAllText(InputFilePath);
        
    }

    public override ValueTask<string> Solve_1() => new($"{Solve_1_Mult()}");


    public override ValueTask<string> Solve_2() => new($"{Solve_2_Mult()}");

    private long Solve_1_Mult()
    {
        int currentWP = 1;
        long sumDistance = 0;
        foreach(char nextWP in _input)
        {
            var dist = GetDistance(nextWP, currentWP);
            sumDistance += dist;
            currentWP = ToValue(nextWP);
        }
        return sumDistance;
    }

    private int ToValue(char waypoint)
    {
        return "roygbv".IndexOf(waypoint) + 1;
    
    }

    private int GetDistance(char nextWP, int currWP)
    {
        var dist = ToValue(nextWP) - currWP;
        if(dist <= 0)
        {
            dist = 6 + dist;
        }
        return dist;
    }

    private int Solve_2_Mult()
    {
        return _input.Length * 6 - 5;
    }
}
