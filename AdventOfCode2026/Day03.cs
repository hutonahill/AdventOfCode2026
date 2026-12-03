using System.Diagnostics;
using Microsoft.Win32.SafeHandles;

namespace AdventOfCode2026;

public sealed class Day03 : BaseDay {
    private readonly string _input;

    public Day03() {
        _input = File.ReadAllText(InputFilePath);
    }
    
    private const char Tree = '#';
    
    private int maxWidth;
    private int maxHeight;
    
    private List<string> parseInput() {
        List<string> pre = _input.Split("\n", StringSplitOptions.RemoveEmptyEntries).ToList();
        
        maxHeight = pre.Count;
        
        maxWidth = pre[0].Length;
        
        return pre;
    }
    
    private HashSet<(int, int)> mapTrees(List<string> parsedInput) {
        HashSet<(int, int)> output = new ();
        
        for (int i = 0; i < maxHeight; i++) {
            for (int j = 0; j < maxWidth; j++) {
                if (parsedInput[i][j] == Tree) {
                    output.Add((i, j));
                }
            }
        }
        
        return output;
    }

    public override ValueTask<string> Solve_1() {
        
        List<string> rawMap = parseInput();
        
        //HashSet<(int height, int width)> trees = mapTrees(rawMap);
        
        // the inner sets must be a set of 4 points. this will prevent us from duplicating squares, but it wont be fast.
        HashSet<HashSet<(int, int)>> squares = new ();
        
        for (int i = 0; i < maxHeight; i++) {
            for (int j = 0; j < maxWidth; j++) {
                if (rawMap[i][j] == Tree) {
                    (int height, int width) targetTree = (i, j);
                    
                    // search every direction. when we find a tree, att\empt to use that tree to make the two possible squares
                    // if valid square found, add to set.
                    for (int w = targetTree.width + 1; w < maxWidth; w++) {
                        
                        // we only have to search in one direction as each square will have a lower left corner.
                        if (rawMap[targetTree.height][w] == Tree) {
                            int size = w - targetTree.width;
                            
                            if (targetTree.height + size < rawMap.Count) {
                                if (
                                    rawMap[targetTree.height + size][targetTree.width] == Tree &&
                                    rawMap[targetTree.height + size][w] == Tree
                                ) {
                                    // if we haven't thrown, and it's true, we can assume a square exists here.
                                    squares.Add(new HashSet<(int, int)> {
                                        (targetTree.width,targetTree.height), (w, targetTree.height),
                                        (targetTree.width, targetTree.height + size), (w, targetTree.height + size)
                                    });
                                }
                            }
                            
                        }
                    }
                }
            }
        }
        
        return new ValueTask<string>($"{squares.Count}");
    }

    public override string? Answer_1 => "267";

    public override ValueTask<string> Solve_2() {
        throw new NotImplementedException();
    }

    public override string? Answer_2 => null;
}
