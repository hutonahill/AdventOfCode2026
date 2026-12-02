using Spectre.Console;

namespace AdventOfCode2026;

public sealed class Day01 : BaseDay
{
    private readonly string _input;

    public Day01() {
        _input = File.ReadAllText(InputFilePath);
    }
    
    private List<uint> ParseInput() {
        ReadOnlySpan<char> input = _input.AsSpan();
        
        MemoryExtensions.SpanSplitEnumerator<char> partsEnumerator = input.Split("\n");
        
        List<uint> output = new ();
        
        foreach (Range range in partsEnumerator) {
            ReadOnlySpan<char> value = input[range];
            if (uint.TryParse(value, out uint result)) {
                output.Add(result);
            }
        }
        
        return output;
    }
    
    public override ValueTask<string> Solve_1() {
        List<uint> data = ParseInput();
        
        Dictionary<uint, uint> Count = new ();
        
        foreach (uint id in data) { //O(n)
            Count.TryAdd(id, 0);
            Count[id]++;
        }
        
        
        KeyValuePair<uint, uint> highest = new (0, 0);
        KeyValuePair<uint, uint> second = new (0, 0);
        KeyValuePair<uint, uint> third = new (0, 0);
        
        foreach (KeyValuePair<uint, uint> kvp in Count) {
            if (highest.Value <= kvp.Value) {
                third = second;
                second = highest;
                highest = kvp;
            }
            else if (second.Value <= kvp.Value) {
                third = second;
                second = kvp;
            }
            else if (third.Value <= kvp.Value) {
                third = kvp;
            }
        }
        
        return new($"{highest.Key*second.Key*third.Key}");
    }
    
    public override string? Answer_1 => "228101132";
    
    public override ValueTask<string> Solve_2()
    {
        List<uint> data = ParseInput();
        
        Dictionary<uint, uint> Count = new ();
        
        foreach (uint id in data) { //O(n)
            Count.TryAdd(id, 0);
            Count[id]++;
        }
        
        
        KeyValuePair<uint, uint> lowest = new (0, uint.MaxValue);
        KeyValuePair<uint, uint> second = new (0, uint.MaxValue);
        KeyValuePair<uint, uint> third = new (0, uint.MaxValue);
        
        foreach (KeyValuePair<uint, uint> kvp in Count) {
            if (lowest.Value >= kvp.Value) {
                third = second;
                second = lowest;
                lowest = kvp;
            }
            else if (second.Value >= kvp.Value) {
                third = second;
                second = kvp;
            }
            else if (third.Value >= kvp.Value) {
                third = kvp;
            }
        }
        
        return new($"{lowest.Key*second.Key*third.Key}");
    }
    
    public override string? Answer_2 => null;
}
