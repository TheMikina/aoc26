namespace AdventOfCode;

public class Day01 : BaseDay
{
    private readonly string _input;

    public Day01()
    {
        _input = File.ReadAllText(InputFilePath);
        
    }

    public override ValueTask<string> Solve_1() => new($"{Solve_1_LINQ()}");


    public override ValueTask<string> Solve_2() => new($"{Solve_2_LINQ()}");

    private int Solve_1_LINQ()
    {
        var lines = _input.Split("\n");
        var result = lines.GroupBy(id => id)
                    .Select(c => new {key = Convert.ToInt32(c.Key), val = c.Count()})
                    .OrderByDescending(x => x.val)
                    .Take(3)
                    .Aggregate(1,(a,b) => a * b.key);
        return result;
    }

    private int Solve_2_LINQ()
    {
        var lines = _input.Split("\n");
        var result = lines.GroupBy(id => id)
                    .Select(c => new {key = Convert.ToInt32(c.Key), val = c.Count()})
                    .OrderBy(x => x.val)
                    .Take(3)
                    .Aggregate(1,(a,b) => a * b.key);
        return result;
    }
}
