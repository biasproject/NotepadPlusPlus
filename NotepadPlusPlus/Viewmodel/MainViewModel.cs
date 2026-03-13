using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace NotepadPlusPlus.Viewmodel
{
    public class MainViewModel
    {
        public ObservableCollection<DirectoryItemViewModel> RootNodes { get; set; }
        public ObservableCollection<FileTabViewModel> OpenTabs { get; set; } = new
        ObservableCollection<FileTabViewModel>();

        public FileTabViewModel SelectedTab { get; set; }
       
        public DirectoryItemViewModel CopiedFolder { get; set; }

        public MainViewModel()
        {
            RootNodes = new ObservableCollection<DirectoryItemViewModel>();

            AddNewTab();

            foreach (var drive in DriveInfo.GetDrives())
            {
                var node = new DirectoryItemViewModel();
                node.Name = drive.Name;
                node.FullPath = drive.Name;
                node.IsFolder = true;

                RootNodes.Add(node);


                try
                {
                    node.LoadContent();

                }
                catch {
                }  
            }
        }

        public void AddNewTab(string name = "New File", string content = "", string path = "")
        {
            var newTab = new FileTabViewModel {Title = name, Content = content, FilePath = path};
            OpenTabs.Add(newTab);
            SelectedTab = newTab;
        }

        public void OpenFile(string filePath)
        {
            if (System.IO.File.Exists(filePath))
            {
                string content = System.IO.File.ReadAllText(filePath);
                string name = System.IO.Path.GetFileName(filePath);

                AddNewTab(name, content, filePath);
            }
        }

        public void SaveFileAs()
        {
            if (SelectedTab == null)
                return;

            var dialog = new SaveFileDialog();
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";

            if (dialog.ShowDialog() == true)
            {
                System.IO.File.WriteAllText(dialog.FileName, SelectedTab.Content);

                SelectedTab.Title = System.IO.Path.GetFileName(dialog.FileName);
                SelectedTab.FilePath = dialog.FileName;
                SelectedTab.IsDirty = false;

            }
        }
       public void SaveFile()
        {
            if (SelectedTab == null)
                return;
        
           if(!string.IsNullOrEmpty(SelectedTab.FilePath))
            {
                System.IO.File.WriteAllText(SelectedTab.FilePath, SelectedTab.Content);
                SelectedTab.IsDirty = false;

            }
            else
            {
                SaveFileAs();
            }
        }

        public void CloseTab(FileTabViewModel tabToClose)
        {
            if (tabToClose == null)
                return;

            if (tabToClose.IsDirty)
            {
                var result = MessageBox.Show($"Save changes to {tabToClose.Title}?", "Notepad++", MessageBoxButton.YesNoCancel);

                if (result == MessageBoxResult.Cancel)
                    return;

                if (result == MessageBoxResult.Yes)
                {
                    SelectedTab = tabToClose;
                    SaveFile();
                }
            }
            OpenTabs.Remove(tabToClose);
            if (OpenTabs.Count == 0)
                AddNewTab();
        }

        public void CloseAllTabs()
        {
            foreach (var tab in OpenTabs.ToList())
            {
                CloseTab(tab);
            }
        }

        public void CreateNewFileInFolder(DirectoryItemViewModel folder)
        {
            string newFilleName = "New Document.txt";
            string newFilePath = Path.Combine(folder.FullPath, newFilleName);

            try
            {
                File.WriteAllText(newFilePath, string.Empty);
                folder.LoadContent();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not create the file: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void CopyPath(DirectoryItemViewModel item)
        {
            System.Windows.Clipboard.SetText(item.FullPath);

            MessageBox.Show($"Path copied to clipboard:\n{item.FullPath}", "Copied", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void CopyFolder(DirectoryItemViewModel folderToCopy)
        {
            CopiedFolder = folderToCopy;
            MessageBox.Show($"Folder copied: {folderToCopy.Name}\n(Ready for Paste)", "Copied", MessageBoxButton.OK, MessageBoxImage.Information);

        }
      
        public void PasteFolder(DirectoryItemViewModel targetFolder)
        {
            if (CopiedFolder == null)
            {
                MessageBox.Show("No folder to paste. Please use 'Copy folder' first.", "Warning", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string sourcePath = CopiedFolder.FullPath;
            string destinationPath = Path.Combine(targetFolder.FullPath, CopiedFolder.Name);

            try
            {
                if (destinationPath.StartsWith(sourcePath, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("Cannot paste a folder into itself!", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    return; 
                }
                if (Directory.Exists(sourcePath))
                {
                    CopyDirectory(sourcePath, destinationPath, true);
                    targetFolder.LoadContent();
                    MessageBox.Show($"Folder '{CopiedFolder.Name}' pasted successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
                    CopiedFolder = null;
                }
                else
                {
                    MessageBox.Show("Source folder does not exist or cannot paste into itself.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Could not paste folder: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CopyDirectory(string sourceDir, string destinationDir, bool recursive)
        {
            var dir = new DirectoryInfo(sourceDir);

            if(!dir.Exists)
               throw new DirectoryNotFoundException($"Source directory not found: {dir.FullName}");

                DirectoryInfo[] dirs = dir.GetDirectories();

                Directory.CreateDirectory(destinationDir);

                foreach(FileInfo file in dir.GetFiles())
                {
                    string targetFilePath = Path.Combine(destinationDir, file.Name);
                    file.CopyTo(targetFilePath);
                }

                if(recursive)
                {
                    foreach(DirectoryInfo subDir in dirs)
                    {
                        string newDestinationDir = Path.Combine(destinationDir, subDir.Name);
                        CopyDirectory(subDir.FullName, newDestinationDir, true);
                    }
                }
        }
    }
}
