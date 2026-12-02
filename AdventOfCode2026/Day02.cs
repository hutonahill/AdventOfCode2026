using System.Diagnostics;
using JetBrains.Annotations;

namespace AdventOfCode2026;

public sealed class Day02 : BaseDay
{
    private readonly string _input;
    
    

    public Day02() {
        _input = File.ReadAllText(InputFilePath);
    }
    
    // To simulate an infinite file of roygbv, we create an enumerator that will just cycle around over and over again. 
    
    
    // in order to create an enumerator, we need to simulate an enumerable collection. This method does that.
    static IEnumerable<char> Cycle(string characters) {
        if (characters.Length == 0)
            throw new ArgumentException("The cycle cannot be empty.");
        
        while (true) {
            foreach (char character in characters) {
                yield return character;
            }
        }
    }
    
    [MustDisposeResource]
    static IEnumerator<char> RunCycle(string characters) {
        IEnumerator<char> output = Cycle(characters).GetEnumerator();
        output.MoveNext(); // turns out enumerators are invalid on the first step. So we take the first step so it's got valid data. 
        return output;
    }
    
    const string colors = "roygbv";

    public override ValueTask<string> Solve_1() {
        
        
        
        IEnumerator<char> cycler = RunCycle(colors);
        
        uint distance = 0;
        
        // step is the next instruction we need to exucte.
        foreach (char step in _input){ 
            cycler.MoveNext(); // We need to take at least one step, then we can start checking.
            distance++;
            // if current step does 
            while (step != cycler.Current) {
                cycler.MoveNext(); 
                distance++;
            }
        }
        
        
        cycler.Dispose();
        return new ValueTask<string>($"{distance}");
    }

    public override string? Answer_1 => "3697";
    
    // first solution for positivity. 
    /*readonly Dictionary<char, int> rank = new(){// when we run out of a character,
        ['r'] = 0,                     // we need to get the prevous character in the sequance next as that will allow us.
        ['o'] = 5,
        ['y'] = 4,
        ['g'] = 3,
        ['b'] = 2,
        ['v'] = 1
    };
    
    public override ValueTask<string> Solve_2() {
        IEnumerator<char> cycler = RunCycle(colors);
        
        uint distance = 0;
        
        // step is the next instruction we need to exucte.
        foreach (char step in _input.OrderBy(c => rank[c])){
            cycler.MoveNext(); // We need to take at least one step, then we can start checking.
            distance++;
            // if current step does 
            while (step != cycler.Current) {
                cycler.MoveNext();
                distance++;
            }
        }
        
        cycler.Dispose();
        return new ValueTask<string>($"{distance}");
    }*/
    
    private uint nextCost = 0;
    
    private int tallyStep(uint howMany) {
        int output = ((int)howMany * 6);
        
        // if there are steps to accept the cost, we apply them. otherwise the cost carries over. 
        if (howMany != 0) {
            output -= (int) nextCost;
            nextCost = 0;
        }
        
        // the transition creates an ongoing cost.
        nextCost++;
        return output;
    }
    
    public override ValueTask<string> Solve_2() {
        
        int distance = 0;
        
        Dictionary<char, uint> stepCount = new () { // we know what all values will be, and it's not many. 
            { 'r', 0u },                            // we can manuly initilize.
            { 'o', 0u },
            { 'y', 0u },
            { 'g', 0u },
            { 'b', 0u },
            { 'v', 0u },
        };
        
        // step is the next instruction we need to exucte.
        foreach (char step in _input) {
            stepCount[step]++;
        }
        
        distance += tallyStep(stepCount['r']); // we use the same method, even for the first ste
        distance += tallyStep(stepCount['v']);
        distance += tallyStep(stepCount['b']);
        distance += tallyStep(stepCount['g']);
        distance += tallyStep(stepCount['y']);
        distance += tallyStep(stepCount['o']);
        
        
        return new ValueTask<string>($"{distance}");
    }

    public override string? Answer_2 => "6109";
}
