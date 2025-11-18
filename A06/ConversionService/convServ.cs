/// <file>
/// convServ.cs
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


using LoggingTool;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using WDPA05_SERVER;    
namespace ConversionService
{
    /// <summary>
    /// convServ class that handles the Windows Service functionality
    /// </summary>
    public partial class convServ : ServiceBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="convServ"/> class.
        /// </summary>
        public convServ()
        {
            InitializeComponent();
            CanPauseAndContinue = true;
        }

        /// <summary>
        /// Method that handles when Start is called on the service.
        /// </summary>
        /// <param name="args"></param>
        protected override void OnStart(string[] args)
        {
            Server.Start();
            Logger.Log("Conversion service started.");
        }

        /// <summary>
        /// Method that handles when Stop is called on the service.
        /// </summary>
        protected override void OnStop()
        {
            Logger.Log("Conversion service stopped.");
            Server.Stop();
        }

        /// <summary>
        /// Method that handles when Pause is called on the service.
        /// </summary>
        protected override void OnPause()
        {
            Server.Pause();
            Logger.Log("Conversion service paused.");
        }

        /// <summary>
        /// Method that handles when Resume/Continue is called on the service.
        /// </summary>
        protected override void OnContinue()
        {
            Server.Resume();
            Logger.Log("Conversion service continued.");
        }
    }
}
