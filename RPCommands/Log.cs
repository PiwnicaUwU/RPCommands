using System;

namespace RPCommands;

public static class Log
{
    private static string Format(object level, object msg)
        => $"[RPCommands] ->{level}<- {msg}";

    public static void Info(object message)
    {
        ServerConsole.AddLog(Format("INFO", message), ConsoleColor.Yellow);
    }

    public static void Warn(object message)
    {
        ServerConsole.AddLog(Format("WARN", message), ConsoleColor.DarkMagenta);
    }

    public static void Error(object message)
    {
        ServerConsole.AddLog(Format("ERROR", message), ConsoleColor.Red);
    }

    public static void Debug(object message)
    {
        if (Main.Instance?.Config?.DebugLogs == true)
        {
            ServerConsole.AddLog(Format("DEBUG", message), ConsoleColor.DarkGreen);
        }
    }
}