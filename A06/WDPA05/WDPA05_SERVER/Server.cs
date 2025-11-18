/// <file>
/// Server.cs
/// </file>
/// <project>
/// Windows Desktop Programming Assignment 5
/// </project>
/// <author>
/// Nicholas Reilly
/// </author>
/// <date>
/// October 17 2025
/// </date>
/// <description>
/// Program that creates a named pipe and does conversions on things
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

namespace WDPA05_SERVER
{
    /// <summary>
    /// Server class that holds the Main method and conversion methods
    /// </summary>
    public static class Server
    {
        public static void Main(string[] args)
        {
            //Initialize variables
            bool running = true;
            string result;
            string response;
            NamedPipeServerStream server = null;

            //Try to connect. If it does not connection, catch the exception and print it.
            try
            {
                server = new NamedPipeServerStream("MessagePipe", PipeDirection.InOut);
                server.WaitForConnection();
            }
            catch(Exception ex) 
            {
                Logger.Log(ex.ToString());
                Console.WriteLine(ex.Message.ToString());
                return;
            }

            //Create the writer and readers for the Server to take input and write back conversion.
            StreamWriter serverWriter = new StreamWriter(server);
            StreamReader serverReader = new StreamReader(server);


            //As long as its running:
            //read the data from the client, lowercase it. Use contains to see if the unit of measurement is present
            //If it is, it will strip off the characters and feed it into the conversion method.
            //Conversion method will convert, print to the console, send response back to client. Response can include shutdown, which stops program.
            while (running)
            {
                string data = serverReader.ReadLine();
                string lowerData = data.ToLower();
               
                if (lowerData.Contains("cm"))
                {
                    data = data.Replace("cm", "").Trim();
                    result = CM2Inches(data);
                    response = ($"Converted {data}cm to {result}.in");
                    serverWriter.WriteLine(response);
                    serverWriter.Flush();

                }
                else if (lowerData.Contains("in"))
                {
                    data = data.Replace("in", "").Trim();
                    result = Inches2CM(data);
                    response = ($"Converted {data}in to {result}cm");
                    serverWriter.WriteLine(response);
                    serverWriter.Flush();

                }
                else if (lowerData.Contains("°c"))
                {
                    data = data.Replace("°c", "").Trim();
                    result = Cel2Far(data);
                    response = ($"Converted {data}°c to {result}°f");
                    serverWriter.WriteLine(response);
                    serverWriter.Flush();

                }
                else if (lowerData.Contains("°f"))
                {
                    data = data.Replace("°f", "").Trim();
                    result = Far2Cel(data);
                    response = ($"Converted {data}°f to {result}°c");
                    serverWriter.WriteLine(response);
                    serverWriter.Flush();

                }
                else if (lowerData == "shutdown")
                {
                    running = false;
                    serverWriter.WriteLine("shutdown");
                    return;
                    
                }
                else
                {
                    response = ("Invalid data. Your data must be a valid number and unit of measurement (°C, °F, in, cm)");
                    serverWriter.WriteLine(response);
                    serverWriter.Flush();
                }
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
            double.TryParse (data, out double celsius);
            double conversion = (celsius * (9.0 / 5.0)) + 32;
            return ($"{conversion:F2}".ToString());
        }
        
    }
}