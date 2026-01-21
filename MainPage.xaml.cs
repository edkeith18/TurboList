using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using TurboList.Resources;

namespace TurboList
{

    public partial class MainPage : PhoneApplicationPage
    {

        #region Public members

        public static Tasks ActiveTasks;

        #endregion //Public members

        #region Public methods

        // Constructor
        public MainPage()
        {

            // Initialize variables
            ActiveTasks = null;

            ApplicationBar = new ApplicationBar();

            // Add the lists as resources so they can be referred to in XAML
            Resources.Add(App.ToDoTasks.Name, App.ToDoTasks);
            Resources.Add(App.RecurringTasks.Name, App.RecurringTasks);
            Resources.Add(App.EventuallyTasks.Name, App.EventuallyTasks);
            Resources.Add(App.CompletedTasks.Name, App.CompletedTasks);

            // Standard code for initialization
            InitializeComponent();

        }
        
        #endregion //Public methods

        #region Private members

        #endregion //Private members

        #region Private methods

        private void AdjustApplicationBar()
        {

            // Clear all buttons
            while (ApplicationBar.Buttons.Count > 0)
                ApplicationBar.Buttons.RemoveAt(0);

            // Clear all menu items
            while (ApplicationBar.MenuItems.Count > 0)
                ApplicationBar.MenuItems.RemoveAt(0);

            // The About menu item
            ApplicationBarMenuItem appBarAboutMenuItem = new ApplicationBarMenuItem(AppResources.ApplicationBarMenuAbout);
            ApplicationBar.MenuItems.Add(appBarAboutMenuItem);
            appBarAboutMenuItem.Click += new EventHandler(appBarAboutMenuItem_Click);

            // Only show this button on the ToDo pane
            if (PivotMain.SelectedIndex == 0)
            {

                // Create Clear Done button
                ApplicationBarIconButton appBarClearDoneButton = new ApplicationBarIconButton(new Uri("/Assets/Icons/appbar.checkmark.pencil.top.png", UriKind.Relative));
                appBarClearDoneButton.Text = AppResources.ApplicationBarButtonClearDone;
                ApplicationBar.Buttons.Add(appBarClearDoneButton);
                appBarClearDoneButton.Click += new EventHandler(AppBarClearDoneButton_Click);

            }

            // Show this button on all panes except Completed
            if (PivotMain.SelectedIndex != 3)
            {

                // Create Add button
                ApplicationBarIconButton appBarAddButton = new ApplicationBarIconButton(new Uri("/Assets/Icons/appbar.add.rest.png", UriKind.Relative));
                appBarAddButton.Text = AppResources.ApplicationBarButtonAdd;
                ApplicationBar.Buttons.Add(appBarAddButton);
                appBarAddButton.Click += new EventHandler(AppBarAddButton_Click);

            }

            // Only show this button on the Completed pane
            if (PivotMain.SelectedIndex == 3)
            {

                // Create Clear all button
                ApplicationBarIconButton appBarClearAllButton = new ApplicationBarIconButton(new Uri("/Assets/Icons/appbar.delete.rest.png", UriKind.Relative));
                appBarClearAllButton.Text = AppResources.ApplicationBarButtonClearAll;
                ApplicationBar.Buttons.Add(appBarClearAllButton);
                appBarClearAllButton.Click += new EventHandler(AppBarClearAllButton_Click);

            }

        }

        /// <summary>
        /// Edit the item defined by menuItem from the Tasks list called taskList
        /// </summary>
        /// <param name="taskList"></param>
        /// <param name="menuItem"></param>
        private void EditItem(Tasks taskList, object sender)
        {

            // Ensure the SelectedIndex is up-to-date, based on the menu item selected
            taskList.SetSelectedIndex(sender);

            // The Edit page works on the ActiveTasks list; assign it here
            ActiveTasks = taskList;

            // Move to the Edit page
            NavigationService.Navigate(new Uri("/EditPage.xaml", UriKind.Relative));

        }

        /// <summary>
        /// Deletes a Task from a Tasks list
        /// </summary>
        /// <param name="taskList"></param>
        /// <param name="menuItem"></param>
        private void DeleteItem(Tasks taskList, object sender)
        {

            // Ensure the SelectedIndex is up-to-date, based on the menu item selected
            taskList.SetSelectedIndex(sender);

            // Remove the item from the list
            taskList.RemoveAt(taskList.SelectedIndex);

        }

        /// <summary>
        /// Deletes a Task from a Tasks list
        /// </summary>
        /// <param name="taskList"></param>
        /// <param name="thisTask"></param>
        private void DeleteItem(Tasks taskList, Task thisTask)
        {

            // Remove the task from the list
            taskList.Remove(thisTask);

        }

        /// <summary>
        /// Copies a Task from one Tasks list to another
        /// </summary>
        /// <param name="sourceTaskList"></param>
        /// <param name="sourceMenuItem"></param>
        /// <param name="destTaskList"></param>
        private void CopyItem(Tasks sourceTaskList, object sender, Tasks destTaskList)
        {

            // Ensure the SelectedIndex is up-to-date, based on the sender
            sourceTaskList.SetSelectedIndex(sender);

            // Add this item to the requested task list
            destTaskList.Add(new Task(
                                        sourceTaskList[sourceTaskList.SelectedIndex].Description,
                                        sourceTaskList[sourceTaskList.SelectedIndex].Notes,
                                        sourceTaskList[sourceTaskList.SelectedIndex].IsChecked));

        }

        /// <summary>
        /// Copies a Task from one Tasks list to another
        /// </summary>
        /// <param name="sourceTaskList"></param>
        /// <param name="sourceTask"></param>
        /// <param name="destTaskList"></param>
        private void CopyItem(Tasks sourceTaskList, Task sourceTask, Tasks destTaskList)
        {

            destTaskList.Add(new Task(
                                        sourceTask.Description,
                                        sourceTask.Notes,
                                        sourceTask.IsChecked));

        }

        #endregion //Private methods

        #region Events

        /// <summary>
        /// Fires wheneever a pivot pane is loaded.  We update the application bar here.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void PivotMain_LoadedPivotItem(object sender, PivotItemEventArgs e)
        {

            AdjustApplicationBar();

        }

        private void AppBarAddButton_Click(object sender, EventArgs e)
        {

            switch (PivotMain.SelectedIndex)
            {
                case 0:
                    ActiveTasks = App.ToDoTasks;
                    break;
                case 1:
                    ActiveTasks = App.RecurringTasks;
                    break;
                case 2:
                    ActiveTasks = App.EventuallyTasks;
                    break;
            }

            // Set SelectedIndex to -1 since this is a new item
            ActiveTasks.SelectedIndex = -1;

            // Move to the Edit page
            NavigationService.Navigate(new Uri("/EditPage.xaml", UriKind.Relative));

        }

        #region ToDo pane

        private void appBarAboutMenuItem_Click(object sender, EventArgs e)
        {

            // Move to the About page
            NavigationService.Navigate(new Uri("/About.xaml", UriKind.Relative));

        }

        // Move all tasks with IsChecked state from ToDo task list to Completed task list
        private void AppBarClearDoneButton_Click(object sender, EventArgs e)
        {

            // Go through the Task List in forward order, copying tasks to Completed list
            foreach (Task thisTask in App.ToDoTasks)
            {

                if (thisTask.IsChecked)
                    CopyItem(App.ToDoTasks, thisTask, App.CompletedTasks);

            }

            // Now go through backwards, removing tasks.  We need to go backwards so that we don't
            // go out of bounds on the task list as items are removed
            foreach (Task thisTask in App.ToDoTasks.Reverse<Task>())
            {
                if (thisTask.IsChecked)
                    DeleteItem(App.ToDoTasks, thisTask);

            }


        }

        private void ToDoCheckBox_Click(object sender, RoutedEventArgs e)
        {

            // Mark list as dirty so that it will be saved to XML
            App.ToDoTasks.IsDirty = true;

        }

        private void ToDoDescription_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {

            EditItem(App.ToDoTasks, sender);

        }

        private void ToDoContextMenuDelete_Click(object sender, RoutedEventArgs e)
        {

            DeleteItem(App.ToDoTasks, sender);

        }

        private void ToDoContextMenuCopyRecurring_Click(object sender, RoutedEventArgs e)
        {

            CopyItem(App.ToDoTasks, sender, App.RecurringTasks);

        }

        private void ToDoContextMenuMoveEventually_Click(object sender, RoutedEventArgs e)
        {

            CopyItem(App.ToDoTasks, sender, App.EventuallyTasks);

            DeleteItem(App.ToDoTasks, sender);

        }

        #endregion //ToDo pane

        #region Recurring pane

        private void RecurringDescription_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {

            EditItem(App.RecurringTasks, sender);

        }

        private void RecurringContextMenuCopyToDo_Click(object sender, RoutedEventArgs e)
        {

            CopyItem(App.RecurringTasks, sender, App.ToDoTasks);

        }

        private void RecurringContextMenuDelete_Click(object sender, RoutedEventArgs e)
        {

            DeleteItem(App.RecurringTasks, sender);

        }

        #endregion //Recurring pane

        #region Eventually pane

        private void EventuallyDescription_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {

            EditItem(App.EventuallyTasks, sender);

        }

        private void EventuallyContextMenuMoveToDo_Click(object sender, RoutedEventArgs e)
        {

            CopyItem(App.EventuallyTasks, sender, App.ToDoTasks);

            DeleteItem(App.EventuallyTasks, sender);

        }

        private void EventuallyContextMenuMoveRecurring_Click(object sender, RoutedEventArgs e)
        {

            CopyItem(App.EventuallyTasks, sender, App.RecurringTasks);

            DeleteItem(App.EventuallyTasks, sender);

        }

        private void EventuallyContextMenuDelete_Click(object sender, RoutedEventArgs e)
        {

            DeleteItem(App.EventuallyTasks, sender);

        }

        #endregion //Eventually pane

        #region Completed Pane

        // Delete all tasks from the Completed list
        private void AppBarClearAllButton_Click(object sender, EventArgs e)
        {

            // Clear list
            App.CompletedTasks.Clear();

        }

        private void CompletedDescription_Tap(object sender, System.Windows.Input.GestureEventArgs e)
        {

            EditItem(App.CompletedTasks, sender);

        }

        private void CompletedContextMenuRestoreToDo_Click(object sender, RoutedEventArgs e)
        {

            // Ensure the SelectedIndex is up-to-date, based on the sender
            App.CompletedTasks.SetSelectedIndex(sender);

            // Uncheck
            App.CompletedTasks[App.CompletedTasks.SelectedIndex].IsChecked = false;

            CopyItem(App.CompletedTasks, sender, App.ToDoTasks);

            DeleteItem(App.CompletedTasks, sender);

        }

        #endregion //Completed pane

        #endregion //Events

    }

}