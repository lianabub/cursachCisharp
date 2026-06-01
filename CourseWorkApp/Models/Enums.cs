using System;

namespace CourseWorkApp.Models
{
    // 3.6 Перечисления
    public enum UserRole
    {
        Guest = 0,
        User = 1,
        Manager = 2,
        Admin = 3
    }

    public enum OrderStatus
    {
        New = 0,
        Processing = 1,
        Completed = 2,
        Cancelled = 3
    }

    // 3.6 Структуры
    public struct Point
    {
        public int X { get; set; }
        public int Y { get; set; }

        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }

    public struct LogEntry
    {
        public DateTime Timestamp { get; set; }
        public string Message { get; set; }
        public LogLevel Level { get; set; }

        public LogEntry(DateTime timestamp, string message, LogLevel level)
        {
            Timestamp = timestamp;
            Message = message;
            Level = level;
        }
    }

    public enum LogLevel
    {
        Info,
        Warning,
        Error
    }
}
