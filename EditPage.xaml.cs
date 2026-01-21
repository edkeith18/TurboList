using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using TurboList.Resources;

namespace TurboList
{
    public partial class EditPage : PhoneApplicationPage
    {

        #region Private members

        private int _selectedIndex;
        private Tasks _activeTasks;

        #endregion //Private members


        #region Public methods

        /// <summary>
        /// Initialize the edit page
        /// </summary>
        public EditPage()
        {

            _activeTasks = MainPage.ActiveTasks;
            _selectedIndex = _activeTasks.SelectedIndex;

            ApplicationBar = new ApplicationBar();

            ApplicationBarIconButton appBarSaveButton = new ApplicationBarIconButton(new Uri("/Assets/Icons/appbar.save.rest.png", UriKind.Relative));
            appBarSaveButton.Text = AppResources.ApplicationBarButtonSave;
            ApplicationBar.Buttons.Add(appBarSaveButton);
            appBarSaveButton.Click += new EventHandler(appBarSaveButton_Click);

            InitializeComponent();

            // Default settings are for a new task
            PageTitle.Text = AppResources.EditPagePageTitleNew;
            Description.Text = "";
            Notes.Text = "";

            // But if something was selected, override with those values
            if (_selectedIndex != -1)
            {

                PageTitle.Text = AppResources.EditPagePageTitleEdit;
                Description.Text = _activeTasks[_selectedIndex].Description;
                Notes.Text = _activeTasks[_selectedIndex].Notes;
           
            }

        }

        #endregion //Public methods

        #region Appbar

        /// <summary>
        /// Save task to Active list.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void appBarSaveButton_Click(object sender, EventArgs e)
        {

            // New task
            if (_selectedIndex == -1)
            {

                // Only save the new task if there's something in it
                if ((Description.Text != "") || (Notes.Text != ""))
                {

                    _activeTasks.Add(new Task(Description.Text, Notes.Text));
                    _activeTasks.IsDirty = true;

                }

            }
            else  // Editing existing task
            {

                Task selectedTask = _activeTasks[_selectedIndex];

                // Only update the description if it has changed
                if (Description.Text != selectedTask.Description)
                {
                    selectedTask.Description = Description.Text;
                    _activeTasks.IsDirty = true;
                }

                // Only update the notes if they have changed
                if (Notes.Text != selectedTask.Notes)
                {
                    selectedTask.Notes = Notes.Text;
                    _activeTasks.IsDirty = true;
                }

            }

            // Go back to the main page
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();

        }

        #endregion //Appbar

    }
}