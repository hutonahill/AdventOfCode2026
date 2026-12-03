if (args.Length == 0)
{
    await Solver.SolveLast(opt => {
        opt.ClearConsole = false;
        opt.ShowTotalElapsedTimePerDay = true;
        opt.ShowConstructorElapsedTime = true;
        opt.ElapsedTimeFormatSpecifier = "F3";
        opt.TestHowManyTimes = 500;
    });
}
else if (args.Length == 1 &&
         args[0].Contains("all", StringComparison.CurrentCultureIgnoreCase))
{
    await Solver.SolveAll();
}
else
{
    var days = args
       .Select(arg => uint.TryParse(arg, out var day) ? day : uint.MaxValue)
       .Where(day => day < uint.MaxValue);
    
    await Solver.Solve(days);
}