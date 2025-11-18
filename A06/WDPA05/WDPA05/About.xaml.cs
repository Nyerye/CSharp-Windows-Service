/// <file>
/// About.xaml.cs
/// </file>
/// <project>
/// Windows Desktop Programming Assignment 05
/// </project>
/// <author>
/// Nicholas Reilly
/// </author>
/// <date>
/// September 24 2025
/// </date>
/// <description>
/// File containing the code-behind for the About window in a WPF application.
/// </description>
/// <references>
/// Deitel, P., & Deitel, H. (2017). *C# 6 for Programmers Sixth Edition* 
/// (Sixth, Ser. Deitel Development Series). Pearson Education.
/// </references>
/// 


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;



namespace WDPA05_CLIENT
{
    /// <summary>
    /// Interaction logic for About.xaml
    /// </summary>
    public partial class About : Window
    {
        /// <summary>
        /// Constructor for the About window.
        /// </summary>
        public About()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Event handler for the Close button click event.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CloseWindowButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}




