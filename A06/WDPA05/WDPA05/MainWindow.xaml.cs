/// <file>
/// MainWindow.xaml.cs
/// </file>
/// <project>
/// Windows Desktop Programming Assignment 5/6
/// </project>
/// <author>
/// Nicholas Reilly
/// </author>
/// <date>
/// November 11 2025
/// </date>
/// <description>
/// Client that connects to a named pipe server to send conversion requests and receive results.
/// </description>
/// <references>
/// Deitel, P., & Deitel, H. (2017). *C# 6 for Programmers Sixth Edition* 
/// (Sixth, Ser. Deitel Development Series). Pearson Education.
/// </references>
/// 

using System.Configuration;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WDPA05_CLIENT;
using WDPA05_SERVER;

namespace WDPA05
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 
    public partial class MainWindow : Window
    {
        //Create the private variables. I used them in the constructor for Main later on but this allows other events to access and have context.
        private NamedPipeClientStream client;
        private StreamWriter clientWriter;
        private StreamReader clientReader;
        
        public MainWindow()
        {
            InitializeComponent();

            //Try to connect. If it fails, catch the ex and write it out.
            try
            {
                //Norbert, I added this so dynamically if you change the name, both client and server/service pick it up.
                string filePath = ConfigurationManager.AppSettings["fileName"];
                string pipeName = File.ReadAllText(filePath).Trim();
                client = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut);
                client.Connect();
            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.ToString());
            }

            //Instaniate the reader and writer for the client. Reader is what reads the response from server, writer is what sends it.
            clientWriter = new StreamWriter(client);
            clientWriter.AutoFlush = true;
            clientReader = new StreamReader(client);


        }
        

        /// <summary>
        /// Method that sends the data when the Submit button is clicked.
        /// clientWriter will write the data to the server and then flush the contents of residual input. 
        /// clientReader reads back the response from the server. As long as it is not shutdown, it will not kill the program.
        /// Textbox clears after every submission.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void SubmitBtn_Click(object sender, RoutedEventArgs e)
        {
            
            ConvResults.Clear();
            string? dataToSend = ClientData.Text;

            //Ask the server if its paused or if it is resuming.
            clientWriter.WriteLine("Status");
            clientWriter.Flush();

            string state = clientReader.ReadLine();

            //Check the response back and act accordingly.
            if (state == "Paused")
            {
                MessageBox.Show("The conversion service is currently paused. Please resume it to perform more conversions.");
                return;
            }

            //Send the conversion data to the server to be processed.
            clientWriter.WriteLine(dataToSend);
            clientWriter.Flush();
            string check = clientReader.ReadLine();

            //Update the label with the conversion results from the server for the user to see without console
            ConvResults.Text = check;
            ClientData.Clear();

        }
        /// <summary>
        /// Method that handles how the application exits when the Exit menu item is clicked.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MenuItem_Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        /// <summary>
        /// Method that opens the About window.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MenuItem_About_Click(object sender, RoutedEventArgs e)
        {
            About aboutWindow = new About();
            aboutWindow.ShowDialog();
        }   
    }
}
