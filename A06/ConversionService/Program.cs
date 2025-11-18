/// <file>
/// Program.cs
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
/// Program that turns my server from Assignment 5 into a Windows Service
/// </description>
/// <references>
/// Deitel, P., & Deitel, H. (2017). *C# 6 for Programmers Sixth Edition* 
/// (Sixth, Ser. Deitel Development Series). Pearson Education.
/// </references>
/// 

using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace ConversionService
{
    /// <summary>
    /// Class that contains the main entry point for the service
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new convServ()
            };
            ServiceBase.Run(ServicesToRun);
        }
    }
}
