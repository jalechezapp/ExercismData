using System.Text.RegularExpressions;

static class LogLine
{
    public static string Message(string logLine)
    {
        string[] logLinePart = logLine.Split(' ');
        string logLinePartStart = logLinePart[0];
        string logLinePartMess = String.Join(" ", logLinePart.Skip(1));
        string logMessage = logLinePartMess.Trim();
        return Regex.Replace(logMessage, @"\.", string.Empty);
        throw new NotImplementedException("Please implement the (static) LogLine.Message() method");
    }

    public static string LogLevel(string logLine)
    {
        string[] logLinePart = logLine.Split(' ');
        string logLinePartStart = logLinePart[0];
        return Regex.Replace(logLinePartStart, @"[^\w\s]", string.Empty).Trim().ToLowerInvariant();
        throw new NotImplementedException("Please implement the (static) LogLine.LogLevel() method");
    }

    public static string Reformat(string logLine)
    {
        return $"{LogLine.Message(logLine)} ({LogLine.LogLevel(logLine)})";
        throw new NotImplementedException("Please implement the (static) LogLine.Reformat() method");
    }
}
