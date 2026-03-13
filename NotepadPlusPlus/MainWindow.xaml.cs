using NotepadPlusPlus.Viewmodel;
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
using Microsoft.Win32;
namespace NotepadPlusPlus
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();
        }



        private void TreeView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var tree = sender as TreeView;
            var selectedNode = tree.SelectedItem as DirectoryItemViewModel;

            if (selectedNode != null && !selectedNode.IsFolder)
            {
                var vm = (MainViewModel)this.DataContext;
                vm.OpenFile(selectedNode.FullPath);
            }
        }

        private void NewFile_Click(object sender, RoutedEventArgs e) //tip de date pentru evenimnte 
        {
            var vm = (MainViewModel)this.DataContext;
            vm.AddNewTab();
        }

        private void OpenFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
            if (dialog.ShowDialog() == true)
            {
                var vm = (MainViewModel)this.DataContext;
                vm.OpenFile(dialog.FileName);
            }
        }

        private void SaveFile_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MainViewModel)this.DataContext;
            vm.SaveFile();
        }

        private void SaveFileAs_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MainViewModel)this.DataContext;
            vm.SaveFileAs();

        }

        private void CloseAllFiles_Click(object sender, RoutedEventArgs e)
        {
            var vm = (MainViewModel)this.DataContext;
            vm.CloseAllTabs();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Nume: [Craciun Bianca-Nicoleta]\n Grupa: [10LF341]\n Email: [nicoleta.craciun@student.unitbv.ro]", "About");
        }

        private void CloseTabButton_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            var tabToClose = button.Tag as FileTabViewModel;

            var vm = (MainViewModel)this.DataContext;
            vm.CloseTab(tabToClose);
        }

        private void NewFileInFolder_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as MenuItem;
            var selectedFolder = menuItem.Tag as DirectoryItemViewModel;

            if (selectedFolder != null && selectedFolder.IsFolder)
            {
                var vm = (MainViewModel)this.DataContext;
                vm.CreateNewFileInFolder(selectedFolder);
            }
        }

        private void CopyPath_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as MenuItem;
            var selectedItem = menuItem.Tag as DirectoryItemViewModel;

            if(selectedItem != null)
            {
                var vm = (MainViewModel)this.DataContext;
                vm.CopyPath(selectedItem);
            }
        }

        private void CopyFolder_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as MenuItem;
            var selectedFolder = menuItem.Tag as DirectoryItemViewModel;

            if (selectedFolder != null && selectedFolder.IsFolder)
            {
                var vm = (MainViewModel)this.DataContext;
                vm.CopyFolder(selectedFolder);
            }
        }

        private void PasteFolder_Click(object sender, RoutedEventArgs e)
        {
            var menuItem = sender as MenuItem;
            var targetFolder = menuItem.Tag as DirectoryItemViewModel;

            if (targetFolder != null && targetFolder.IsFolder)
            {
                var vm = (MainViewModel)this.DataContext;
                vm.PasteFolder(targetFolder);
            }
        }
    }
    
}