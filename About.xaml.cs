using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using Microsoft.Phone.Tasks;
using TurboList.Resources;

namespace TurboList
{
    public partial class About : PhoneApplicationPage
    {
        public About()
        {
            InitializeComponent();

            //Calculate and display version info
            string assembly = System.Reflection.Assembly.GetExecutingAssembly().FullName;
            string versionNumber = assembly.Split('=')[1].Split(',')[0];

            version.Text = AppResources.AboutPageVersion + " " + versionNumber;

        }

        /// <summary>
        /// Invoke a launcher to send email
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void emailLink_Click(object sender, System.Windows.RoutedEventArgs e)
        {

            EmailComposeTask emailComposeTask = new EmailComposeTask();
            emailComposeTask.Subject = AppResources.AppTitle + " " + AppResources.AboutPageFeedback;
            emailComposeTask.To = "info@ivytronics.com";
            emailComposeTask.Show();

        }

        private void buttonRate_Click(object sender, System.Windows.RoutedEventArgs e)
        {

            MarketplaceReviewTask MPRT = new MarketplaceReviewTask();

            MPRT.Show();

        }
    }
}