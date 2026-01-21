using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Resources;
using System.Xml;

namespace TurboList
{

    /// <summary>
    /// Task class. Defines the Task object, which is what the lists are comprised of.
    /// </summary>
    public class Task : INotifyPropertyChanged
    {

        #region Private members

        private string _description;
        private string _notes;
        private bool _isChecked;

        #endregion //Private members

        #region Properties

        public string Description
        {
            get { return _description; }

            set
            {
                
                _description = value;
                NotifyChanged("Description");
            
            }

        }

        public string Notes
        {
            get { return _notes; }
            set { _notes = value; }
        }

        /// <summary>
        /// Maintains state of checkbox in bound UI control
        /// </summary>
        public bool IsChecked
        {

            get { return _isChecked; }

            set
            {
                
                _isChecked = value;
                NotifyChanged("IsChecked");

            }

        }

        #endregion //Properties

        #region Events

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion //Events

        #region Public methods

        /// <summary>
        /// Creates a new Task object
        /// </summary>
        /// <param name="Task">The task</param>
        /// <param name="Notes">Notes about the task</param>
        public Task(string task, string notes)
        {

            _description = task;
            _notes = notes;
            _isChecked = false;

        }

        /// <summary>
        /// Creates a new Task object
        /// </summary>
        /// <param name="task"></param>
        /// <param name="notes"></param>
        /// <param name="isChecked"></param>
        public Task(string task, string notes, bool isChecked)
        {

            _description = task;
            _notes = notes;
            _isChecked = isChecked;

        }

        #endregion //Public methods

        #region Private methods

        /// <summary>
        /// Fires a notification for property changed event.  Needed so that UI can be updated when
        /// an item is edited/modified
        /// </summary>
        /// <param name="property"></param>
        private void NotifyChanged(string property)
        {

            if (PropertyChanged != null)
            {

                PropertyChanged(this, new PropertyChangedEventArgs(property));

            }

        }

        #endregion //Private methods

    }

    /// <summary>
    /// Tasks class.  This is a list of Task objects.
    /// </summary>
    public class Tasks : ObservableCollection<Task>
    {

        #region Private members

        private int _selectedIndex = -1;
        private string _name;
        private string _xmlFileName;
        private bool _isDirty;


        #endregion //Private members

        #region Properties

        /// <summary>
        /// Member that keeps track of what item on the Task list is currently selected.
        /// -1 means nothing is selected
        /// </summary>
        public int SelectedIndex
        {

            get { return _selectedIndex; }

            set { _selectedIndex = value; }

        }

        /// <summary>
        /// Name of this task list.  Gets set in constructor.
        /// </summary>
        public string Name
        {

            get { return _name; }

        }

        /// <summary>
        /// Flag for keeping track of whether or not the task list has changed.
        /// When the app closes, the XML file will be re-written if the list is dirty.
        /// </summary>
        public bool IsDirty
        {

            get { return _isDirty; }

            set { _isDirty = value; }
        }

        #endregion //Properties

        #region Public methods

        /// <summary>
        /// Constructor.  Set the name of the XML file that we'll read/write from here.
        /// Loads data from an XML file by this name, if present.
        /// </summary>
        /// <param name="taskListName"></param>
        public Tasks(string taskListName)
        {

            _name = taskListName;
            _xmlFileName = _name + ".xml";

            _isDirty = false;

            try
            {
                LoadFromXML();
            }
            catch (Exception e)
            {

                Console.WriteLine(e.ToString());

            }

            // Register for changes in the collection, so that the dirty flag can be set if it changes
            this.CollectionChanged += new System.Collections.Specialized.NotifyCollectionChangedEventHandler(TasksCollectionChanged);

        }

        /// <summary>
        /// Sets the SelectedIndex property, based on the object passed in to it.
        /// </summary>
        /// <param name="sender"></param>
        public void SetSelectedIndex(object sender)
        {

            Type senderType = sender.GetType();

            if (senderType == typeof(System.Windows.Controls.TextBlock))
            {
                System.Windows.Controls.TextBlock data = (System.Windows.Controls.TextBlock)sender;
                _selectedIndex = IndexOf(data.DataContext as Task);
                return;
            }

            if (senderType == typeof(MenuItem))
            {
                MenuItem data = (MenuItem)sender;
                _selectedIndex = IndexOf(data.DataContext as Task);
                return;
            }

            throw (new Exception("Illegal type," + senderType.ToString() + ", passed to SetSelectedIndex"));

        }

        /// <summary>
        /// Saves task list to XML file
        /// </summary>
        public void SaveToXML()
        {

            IsolatedStorageFile _xmlFile = IsolatedStorageFile.GetUserStoreForApplication();

            // First delete it if it already exists
            if (_xmlFile.FileExists(_xmlFileName))
                _xmlFile.DeleteFile(_xmlFileName);

            using (Stream _fileStream = _xmlFile.OpenFile(_xmlFileName, FileMode.OpenOrCreate, FileAccess.Write))
            {

                // Now write it out
                using (XmlWriter xw = XmlWriter.Create(_fileStream))
                {

                    // Capture version information for diagnostics
                    string assembly = System.Reflection.Assembly.GetExecutingAssembly().FullName;
                    string version = assembly.Split('=')[1].Split(',')[0];

                    xw.WriteStartDocument();
                    xw.WriteStartElement("TurboList");
                    xw.WriteAttributeString("Version", version);

                    // Loop through each Task in the Task List
                    foreach (Task thisTask in this.Items)
                    {

                        xw.WriteStartElement("Task");

                        xw.WriteElementString("Description", thisTask.Description);
                        xw.WriteElementString("Notes", thisTask.Notes);
                        xw.WriteElementString("IsChecked", (thisTask.IsChecked ? "1" : "0"));       // Write a 1 if it's checked, a 0 if it's not
                        xw.WriteEndElement();

                    }

                    xw.WriteEndElement();
                    xw.WriteEndDocument();

                }

            }

        }

        #endregion //Public methods

        #region Private methods

        /// <summary>
        /// Load list with values from XML file
        /// </summary>
        private void LoadFromXML()
        {

            // Object for accessing isolated storage
            IsolatedStorageFile _isoStore = IsolatedStorageFile.GetUserStoreForApplication();

            // If the file to load doesn't exist, then we're in a first run situation
            // Load the contents of the sample file
            if (!_isoStore.FileExists(_xmlFileName))
            {

                string _sampleFile = "First Run\\" + CultureInfo.CurrentUICulture.Parent.Name.ToString() + "\\" + _xmlFileName;

                // If we're running on an unsupported language, use the en-US sample file
                if (!File.Exists(_sampleFile))
                    _sampleFile = "First Run\\en\\" + _xmlFileName;

                StreamResourceInfo _sampleResourceInfo = Application.GetResourceStream(new Uri(_sampleFile, UriKind.Relative));

                using (Stream FileStream = _isoStore.OpenFile(_xmlFileName,FileMode.CreateNew,FileAccess.Write))
                {

                    _sampleResourceInfo.Stream.CopyTo(FileStream);

                }

                _isDirty = true;

            }

            using (Stream FileStream = _isoStore.OpenFile(_xmlFileName, FileMode.Open, FileAccess.Read))
            {

                //Create XML Reader
                XmlReader xr = XmlReader.Create(FileStream);

                try
                {

                    //Loop through file
                    while (xr.Read())
                    {

                        if (xr.IsStartElement() && (xr.Name == "Task"))
                        {

                            //Found a task element

                            xr.Read();  //read to Description start element

                            //If we're not at a Description start element, then something is wrong with the XML.  Make note
                            //of this, and move to next Task element
                            if (!xr.IsStartElement() || (xr.Name != "Description"))
                                continue;

                            xr.Read();  //read to Description value

                            string description = xr.Value;

                            xr.Read();  //read to Description end element
                            xr.Read();  //read to Notes start element

                            //If we're not at a Notes start element, then something is wrong with the XML.  Make note
                            //of this, and move to next Task element
                            if (!xr.IsStartElement() || (xr.Name != "Notes"))
                                continue;

                            //Notes can be empty, so we initialize to blank and read it only if it's not empty
                            string notes = "";
                            if (!xr.IsEmptyElement)
                            {

                                xr.Read();  //read to Notes value
                                notes = xr.Value;
                                xr.Read();  //read to Notes end element

                            }

                            xr.Read();  //read to IsChecked start element

                            //If we're not at an IsChecked start element, then something is wrong with the XML.  Make note
                            //of this, and move to next Task element
                            if (!xr.IsStartElement() || (xr.Name != "IsChecked"))
                                continue;

                            xr.Read();  //read to IsChecked value

                            bool isChecked = false;

                            if (xr.Value == "1")
                                isChecked = true;

                            //Load task and note into list
                            Task thisTask = new Task(description, notes, isChecked);

                            Items.Add(thisTask);

                        }

                    }

                }
                catch (Exception e)
                {

                    // Rethrow so that caller knows the XML was invalid
                    throw (e);

                }
                finally
                {
                    if (xr != null)
                        xr.Dispose();
                }

            }

        }

        /// <summary>
        /// Actions to be taken when collection changes
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void TasksCollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {

            // Set the dirty flag, since the collection changed
            _isDirty = true;

        }

        #endregion //Private methods

    }

}
