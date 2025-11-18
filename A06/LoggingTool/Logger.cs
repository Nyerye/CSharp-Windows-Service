/// <file>
/// Logger.cs
/// </file>
/// <project>
/// Windows Desktop Programming Assignment 6
/// </project>
/// <author>
/// Nicholas Reilly
/// </author>
/// <date>
/// November 11 2025
/// </date>
/// <description>
/// Class used to log messages to the event viewer for debugging purposes.
/// </description>
/// <references>
/// Deitel, P., & Deitel, H. (2017). *C# 6 for Programmers Sixth Edition* 
/// (Sixth, Ser. Deitel Development Series). Pearson Education.
/// </references>
/// 

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoggingTool
{
    /// <summary>
    /// Class used to log messages to the event viewer
    /// </summary>
    public static class Logger
    {
        public static void Log(string message)
        {
            EventLog serviceEventLog = new EventLog();
            if (!EventLog.SourceExists("MyEventSource"))
            {
                EventLog.CreateEventSource("MyEventSource", "MyEventLog");
            }
            serviceEventLog.Source = "MyEventSource";
            serviceEventLog.Log = "MyEventLog";
            serviceEventLog.WriteEntry(message);
        }
    }
}
