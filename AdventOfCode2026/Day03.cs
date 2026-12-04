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
        
        // the inner sets must be a set of 4 points. this will prevent us from duplicating squares, but it won't be fast.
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
    
    private record Triangle(int height, int width);
    
    

    public override ValueTask<string> Solve_2() {
        List<string> rawMap = parseInput();
        
        // Very cool constructor argument. Tells the outer set to care about the content of the
        // inner sets, not the whole object, when looking for duplicates.
        HashSet<HashSet<(int, int)>> Squares = new (HashSet<(int height, int width)>.CreateSetComparer());
        
        // iterate though all nodes
        for (int height = 0; height < maxHeight; height++) {
            for (int width = 0; width < maxWidth; width++) {
                // if they are a tree, check for squares.
                if (rawMap[height][width] == Tree) {
                    // We alwasys assume target tree is the upper left point in a square.
                    (int height, int width) targetTree = (height, width);
                    
                    // Look for the upper right point of the square. 
                    for (int potentialHeight = targetTree.height; potentialHeight >= 0; potentialHeight--) {
                        for (int potentialWidth = targetTree.width; potentialWidth < maxWidth; potentialWidth++) {
                            // Create a transform. this represents the movement required to get to our theoretical point.
                            // We can rotate this (multiply parts by -1) to get the slopes of all the sides of the triangle
                            // This lets us find the other trees that are part of the square
                            (int, int) transform = (targetTree.height - potentialHeight,
                                potentialWidth - targetTree.width);
                            
                            // Check if a valid square is even possible if there was a tree here ,
                            // Basically this excludes upper right points who's lower right or lower
                            // left points would be off the map. This prevents out of range errors.
                            // Also, we need to make sure we don't make a square with side length 0.
                            if (targetTree.width + transform.Item1 + transform.Item2 < maxWidth &&
                                targetTree.height + transform.Item2 < maxWidth &&
                                transform != (0,0)
                            ) {
                                // This is the theoretical lowers left of the square
                                (int height, int width) check1 = (
                                    targetTree.height + transform.Item2,
                                    targetTree.width + transform.Item1
                                );
                                
                                // This is the theoretical lower right.
                                (int height, int width) check2 = (
                                    potentialHeight + transform.Item2,
                                    potentialWidth + transform.Item1
                                );
                                
                                // If any of these are not a tree this preposed square is invalid.
                                if (
                                    rawMap[potentialHeight][potentialWidth] == Tree &&
                                    rawMap[check1.height][check1.width] == Tree &&
                                    rawMap[check2.height][check2.width] == Tree
                                ) {
                                    // add the corners to a hash set. Because the hash set has no order this will
                                    // over all possible squares the 4 points can make. 
                                    
                                    // Then we add that hash set to a hash set to count that square only once.
                                    // this is probably not needed, but its  a nice sanity check. 
                                    Squares.Add( new () {
                                        targetTree, (potentialHeight, potentialWidth),
                                        check1, check2
                                    });
                                }
                            }
                            
                        }
                    }
                }
            }
        }
        
        
        return new ValueTask<string>($"{Squares.Count}");
        
    }

    public override string? Answer_2 => "893";
}
