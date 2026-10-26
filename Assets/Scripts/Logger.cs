using System.Collections.Generic;
using UnityEngine;

public enum LogLevel
{
    None = 0,
    Error = 1,
    Warning = 2,
    Info = 3,
    Debug = 4,
}

public static class Logger
{
    public static LogLevel loggingLevel = LogLevel.Debug;
    public static Dictionary<LogLevel, Color> loggingColors = new Dictionary<LogLevel, Color>
    {
        {LogLevel.Error, new Color(0.8627452f, 0.1921569f, 0.1960784f)}, //softRed
        {LogLevel.Warning, Color.yellow},
        {LogLevel.Info, new Color(0.2745098f, 509804f, 1f)}, //steelBlue
        {LogLevel.Debug, Color.white}
    };

    public static void Log(string msg, string sender, LogLevel lvl)
    {
        if(lvl <= loggingLevel)
        {
            string completeMsg = $"<color=#{ColorUtility.ToHtmlStringRGB(loggingColors[lvl])}>[{lvl.ToString().ToUpper()}] {msg}</color>\nFrom: {sender}";
            if(lvl == LogLevel.Error)
                Debug.LogError(completeMsg);
            else if(lvl == LogLevel.Warning)
                Debug.LogWarning(completeMsg);
            else
                Debug.Log(completeMsg);
        }
    }

    public static void LogError(string msg, string sender)
    {
        Log(msg, sender, LogLevel.Error);
    }

    public static void LogError(string msg, Transform sender)
    {
        Log(msg, sender.name, LogLevel.Error);
    }

    public static void LogWarning(string msg, string sender)
    {
        Log(msg, sender, LogLevel.Warning);
    }

    public static void LogWarning(string msg, Transform sender)
    {
        Log(msg, sender.name, LogLevel.Warning);
    }

    public static void LogInfo(string msg, string sender)
    {
        Log(msg, sender, LogLevel.Info);
    }
    public static void LogInfo(string msg, Transform sender)
    {
        Log(msg, sender.name, LogLevel.Info);
    }

    public static void LogDebug(string msg, string sender)
    {
        Log(msg, sender, LogLevel.Debug);
    }
    public static void LogDebug(string msg, Transform sender)
    {
        Log(msg, sender.name, LogLevel.Debug);
    }
    public static void LogDebug(string msg)
    {
        Log(msg, "?", LogLevel.Debug);
    }

    public static void LogDebug(Object @object)
    {
        Log(@object.ToString(), "?", LogLevel.Debug);
    }

    public static void LogDebug(Object @object, string sender)
    {
        Log(@object.ToString(), sender, LogLevel.Debug);
    }

    public static void LogDebug(object @object, Transform sender)
    {
        Log(@object.ToString(), sender.name, LogLevel.Debug);
    }
}