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
            var dist = ToValue(nextWP) - currentWP;
            if(dist <= 0)
            {
                dist = 6 + dist;
            }
            sumDistance += dist;
            currentWP = ToValue(nextWP);
        }
        return sumDistance;
    }

    private int ToValue(char waypoint) => waypoint switch
    {
        'r' => 1,
        'o' => 2,
        'y' => 3,
        'g' => 4,
        'b' => 5,
        'v' => 6,
        _ => throw new ArgumentOutOfRangeException($"Waypoint {waypoint} does not exist!")
    
    };

    private int Solve_2_Mult()
    {
        return _input.Length * 6 - 5;
    }
}
