using TaskBoard.Core;

var arguments = args.ToList();
var filePath = Path.Combine(Environment.CurrentDirectory, "tasks.json");
if (arguments.Count >= 2 && arguments[0] == "--file")
{
    filePath = arguments[1];
    arguments.RemoveRange(0, 2);
}

return BoardSession.Run(filePath, arguments, Console.Out);
