public class ScriptParser
{
    public static void Parse(string code, CommandQueue queue)
    {
        var lines = code.Split('\n');

        foreach (var line in lines)
        {
            switch (line.Trim())
            {
                case "move_up":
                    queue.Enqueue(DroneCommandType.MoveUp);
                    break;
                case "move_down":
                    queue.Enqueue(DroneCommandType.MoveDown);
                    break;
            }
        }
    }
}
