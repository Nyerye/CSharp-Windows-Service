/// <file>
/// Server.cs
/// </file>
/// <project>
/// Windows Desktop Programming Assignment 6
/// </project>
/// <author>
/// Nicholas Reilly
/// </author>
/// <date>
/// October 17 2025
/// </date>
/// <description>
/// Program file that has the Server class and conversion methods
/// </description>
/// <references>
/// Deitel, P., & Deitel, H. (2017). *C# 6 for Programmers Sixth Edition* 
/// (Sixth, Ser. Deitel Development Series). Pearson Education.
/// </references>
/// 

using System;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Text;
using LoggingTool;
using System.Threading;


namespace WDPA05_SERVER
{
    /// <summary>
    /// Server class that holds the Main method and conversion methods
    /// </summary>
    /// 

    /*
     * I had to convert the Server into a thread, as the Windows Serbvice I have larned does not support COnsole applications nor will it 
     * execute the code as is wjhen this was all in Main. So I had to add a way for it to call Stop on the thread when the Service was called to stop.
     * The same applies to when I start the service, it needs to start the thread.
     * The only things here that changed are the top 2, and I made this thread a background thread so it closes when the service stops. 
     */
    public static class Server
    {
        /// <summary>
        /// Flag that is used to determine if the server thread is running
        /// </summary>
        public static bool isRunning = false;
        public static bool isPaused = false;
        private static Thread serverThread;
        private static NamedPipeServerStream server;
        private static StreamWriter serverWriter;
        private static StreamReader serverReader;

        /// <summary>
        /// Method for Starting the thread.
        /// </summary>
        public static void Start()
        {
            //If it is not running, make a new ParameterizedThreadStart delegate to run the server method.
            //Create a new thread with that delegate, set it to a background thread so it closes when the service stops.
            //Make it a background thread, start it, log that it worked for debug.
            if (!isRunning)
            {
                isRunning = true;
                serverThread = new Thread(RunServer);
                serverThread.IsBackground = true;
                serverThread.Start();
                Logger.Log("Server started.");
            }
        }

        /// <summary>
        /// Stops the server thread gracefully by closing the pipe and waiting for thread exit
        /// </summary>
        public static void Stop()
        {
            //If its not running, just return. Goal is already achieved.
            if (!isRunning)
            {
                return;
            }

            //Log it and flip the flag.
            Logger.Log("Stopping server...");
            isRunning = false;

            //Closes the thread in case its caught on the readLine block if you just start and stop without ever entering input.
            server?.Dispose();

            //Wait for thread to exit with timeout.
            if (serverThread?.IsAlive == true && !serverThread.Join(3000))
            {
                serverThread.Interrupt();
            }
            Logger.Log("Server stopped.");


        }
        /// <summary>
        /// Method that will pause the server from processing any incoming data
        /// </summary>
        public static void Pause()
        {
            if (isRunning && !isPaused)
            {
                isPaused = true;
                Logger.Log("Server paused.");
            }
        }

        /// <summary>
        /// Method that will resume the server and allow it to continue processing data.
        /// </summary>
        public static void Resume()
        {
            if (isRunning && isPaused)
            {
                isPaused = false;
                Logger.Log("Server resumed.");
            }
        }

        /// <summary>
        /// Method that runs the main server loop, accepting client connections and processing data. Used in the server thread.
        /// </summary>
        public static void RunServer()
        {
            //Main server loop. Try to read the pipe name from the config file and start listening for clients.
            try
            {
                Logger.Log("Entered the RunServer method");
                string filePath = System.Configuration.ConfigurationManager.AppSettings["fileName"];
                string pipeName = System.IO.File.ReadAllText(filePath).Trim();
                Logger.Log("Pipe name: " + pipeName);

                //Keep accepting new clients as long as the service is running
                while (isRunning)
                {
                    Logger.Log("Waiting for client connection...");

                    //Create a new pipe for each client
                    server = new NamedPipeServerStream(pipeName, PipeDirection.InOut);

                    //wait for a client to connect. If so, log it, create reader and writer streams.
                    try
                    {
                        server.WaitForConnection();
                        Logger.Log("Client connected.");
                        serverReader = new StreamReader(server);
                        serverWriter = new StreamWriter(server);
                        serverWriter.AutoFlush = true;


                        //Code block to only allow the program to proceed if it is running and the server is connected to the client.
                        while (isRunning && server.IsConnected)
                        {

                            //Read a line from the client
                            string data = serverReader.ReadLine();

                            //Answer the clients status request before doing it.
                            if (data == "Status")
                            {
                                serverWriter.WriteLine(isPaused ? "Paused" : "Running");
                                continue;
                            }


                            //If its null, break the loop as the client disconnected.
                            if (string.IsNullOrEmpty(data))
                            {
                                Logger.Log("Client disconnected.");
                                break;
                            }

                            //Convert the data based on what unit it has. Initialize the result and response strings.
                            string lowerData = data.ToLower();
                            string result = "";
                            string response = "";

                            //Cm to in, in to cm, c to f, f to c conversions.
                            if (lowerData.Contains("cm"))
                            {
                                data = data.Replace("cm", "").Trim();
                                result = CM2Inches(data);
                                response = $"Converted {data}cm to {result}in";
                            }
                            else if (lowerData.Contains("in"))
                            {
                                data = data.Replace("in", "").Trim();
                                result = Inches2CM(data);
                                response = $"Converted {data}in to {result}cm";
                            }
                            else if (lowerData.Contains("°c"))
                            {
                                data = data.Replace("°c", "").Trim();
                                result = Cel2Far(data);
                                response = $"Converted {data}°c to {result}°f";
                            }
                            else if (lowerData.Contains("°f"))
                            {
                                data = data.Replace("°f", "").Trim();
                                result = Far2Cel(data);
                                response = $"Converted {data}°f to {result}°c";
                            }
                            else
                            {
                                response = "Invalid data. Your data must be a valid number and unit of measurement (°C, °F, in, cm)";
                            }
                            Logger.Log(response);
                            serverWriter.WriteLine(response);
                        }

                        //Once server is done with client, dispose of the reader and writer.
                        serverWriter?.Dispose();
                        serverReader?.Dispose();

                    }

                    //If it can not get a connection, log the error and throw an exception.
                    catch (Exception ex)
                    {
                        Logger.Log("Client connection error: " + ex.Message);
                    }

                    //If any exception occurs, log it and dispose of the server pipe.
                    finally
                    {
                        server?.Dispose();
                        server = null;
                    }
                }
            }

            //Catch any server errors and log them.
            catch (Exception ex)
            {
                Logger.Log("Server error: " + ex.ToString());
            }

            //Log that the server thread is exiting due to an issue. The inner try catch and finally is for the client having errors.
            finally
            {
                Logger.Log("Server thread exiting.");
            }
        }

        /// <summary>
        /// Method used to convert inches to centimeteres by taking inches and multiplying by 2.54
        /// Returns a string with the conversion formatted to 2 decimal places.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Inches2CM(string data)
        {
            double.TryParse(data, out double inches);
            double conversion = inches * 2.54;
            return ($"{conversion:F2}".ToString());
        }


        /// <summary>
        /// Method used to convert centimetres to inches by taking centimetres and divided by 2.54
        /// Returns a string with the conversion formatted to 2 decimal places.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string CM2Inches(string data)
        {
            double.TryParse(data, out double centimetres);
            double conversion = centimetres / 2.54;
            return ($"{conversion:F2}".ToString());
        }


        /// <summary>
        /// Method used to convert fahrenheit to celsius. Takes f measurement, subtracts 32 and times by 0.555 continue.
        /// Returns a string with the conversion formatted to 2 decimal places.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Far2Cel(string data)
        {
            double.TryParse(data, out double fahrenheit);
            double conversion = (fahrenheit - 32) * (5.0 / 9.0);
            return ($"{conversion:F2}".ToString());
        }

        /// <summary>
        /// Converts the celsius to fahrenheit. Takes celcius, times it by 1.8 and adds 32 to the total.
        /// Returns a string that is formatted to 2 decimal places.
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public static string Cel2Far(string data)
        {
            double.TryParse(data, out double celsius);
            double conversion = (celsius * (9.0 / 5.0)) + 32;
            return ($"{conversion:F2}".ToString());
        }

    }
}