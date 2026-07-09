using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace E_Commerce.API.Filters;

// Session 5 demo: the plain Action Filter shape from the slides —
// runs before AND after every controller action (registered globally
// in Program.cs), unlike Middleware which can't see action parameters/results.
public class LoggingActionFilter : IActionFilter
{
    private Stopwatch _stopwatch = Stopwatch.StartNew();

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"[Action Filter] Before Action -> {context.ActionDescriptor.DisplayName}");
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        _stopwatch.Stop();
        Console.WriteLine($"[Action Filter] After Action  -> {context.ActionDescriptor.DisplayName} " +
                           $"({_stopwatch.ElapsedMilliseconds} ms)");
    }
}
