using System.Diagnostics;

namespace AdventOfCode2026;

public sealed class Day04 : BaseDay
{
    private readonly string _input;

    public Day04()
    {
        _input = File.ReadAllText(InputFilePath);
    }
    
    List<char[]> parseInput() {
        return _input.Split("\n", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
           .Select(line => line.ToCharArray())
           .ToList();
    }
    
    public string PrintCode(char[] instruction, int length) {
        string output = string.Empty;
        while (output.Length < length) {
            output += new string (instruction);
        }
        
        return output[..length];
    }
    
    private const string options = "roygbv";
    
    private const char Unknown = '?';

    private static int FindMinimumInstructionLength(char[] barcode) {
        bool success = false;
        char[] instruction = [Unknown];
        
        while (success == false) {
            bool[] passingInstructionIndexes = new bool[instruction.Length];
            Array.Fill(passingInstructionIndexes, true);
            
            for (int i = 0; i < barcode.Length; i++) {
                int instructionIndex = i % instruction.Length;
                
                if (passingInstructionIndexes[instructionIndex]) {
                    // instruction has an undefined character.
                    if (instruction[instructionIndex] == Unknown && barcode[i] != Unknown) {
                        instruction[instructionIndex] = barcode[i];
                        passingInstructionIndexes[instructionIndex] = false;
                    }
                    
                    // instruction and barcode are both defined, and they don't match. Failure.
                    else if (
                        instruction[instructionIndex] != Unknown &&
                        barcode[i] != Unknown &&
                        instruction[instructionIndex] != barcode[i]
                    ) {
                        i = barcode.Length;
                        instruction = new char[instruction.Length + 1];
                        Array.Fill(instruction, Unknown);
                    }
                    else if (i == barcode.Length - 1 && passingInstructionIndexes.All(value => value)) {
                        success = true;
                    }
                }
            }
        }
        
        return instruction.Length;
    }

    public override ValueTask<string> Solve_1() {
        List<char[]> Solutions = new () {
            "rgb".ToCharArray(),
            "vr".ToCharArray(),
            "ovyvo".ToCharArray(),
            "bvbg".ToCharArray(),
            "b".ToCharArray(),
            "r".ToCharArray()
        };
        
        List<char[]> codes = parseInput();
        
        int output = 0;
        
        for (int codeIndex = 0; codeIndex < codes.Count; codeIndex++) {
            output += FindMinimumInstructionLength(codes[codeIndex]);
        }
        
        return new ValueTask<string>($"{output}");
    }

    public override string? Answer_1 => "8144";

    public override ValueTask<string> Solve_2() {
        char[] barcode = _input.Where(c => !char.IsWhiteSpace(c)).ToArray();
        int instructionLength = FindMinimumInstructionLength(barcode);
        
        return new ValueTask<string>($"{instructionLength}");
    }

    public override string? Answer_2 => "1932";
}
