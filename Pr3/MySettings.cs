using System;
using System.IO;

namespace kataev_rul.Properties
{
    public static class Settings
    {
        public static class Default
        {
            private static DateTime _lockoutEndTime = DateTime.MinValue;
            private static string _filePath = "lockout.txt";

            public static DateTime LockoutEndTime
            {
                get
                {
                    
                    if (File.Exists(_filePath))
                    {
                        string text = File.ReadAllText(_filePath);
                        if (DateTime.TryParse(text, out DateTime savedTime))
                            return savedTime;
                    }
                    return DateTime.MinValue;
                }
                set
                {
                    
                    _lockoutEndTime = value;
                    File.WriteAllText(_filePath, _lockoutEndTime.ToString());
                }
            }
        }
    }
}