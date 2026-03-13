using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotepadPlusPlus.Viewmodel
{
    public class DirectoryItemViewModel
    {
        public string Name { get; set; }
        public string FullPath { get; set; }
        public bool IsFolder { get; set; }

        private bool _isExpanded;

        public bool IsExpanded
        {
            get => _isExpanded;

            set
            {
                _isExpanded = value;
                if (_isExpanded && IsFolder)
                    LoadContent();
            }
        }

        public ObservableCollection<DirectoryItemViewModel> Items { get; set; }

        public DirectoryItemViewModel()
        {
            Items = new ObservableCollection<DirectoryItemViewModel>();
        }

        public void LoadContent()
        {
            this.Items.Clear();
            try
            {
                var foldere = System.IO.Directory.GetDirectories(this.FullPath);

                foreach (var folderPath in foldere)
                {
                    var childNode = new DirectoryItemViewModel();

                    childNode.Name = System.IO.Path.GetFileName(folderPath);
                    childNode.FullPath = folderPath;
                    childNode.IsFolder = true;

                    this.Items.Add(childNode);
                }


                var fisiere = System.IO.Directory.GetFiles(this.FullPath);

                foreach (var filePath in fisiere)
                {
                    var childNode = new DirectoryItemViewModel();
                    childNode.Name = System.IO.Path.GetFileName(filePath);
                    childNode.FullPath = filePath;
                    childNode.IsFolder = false;

                    this.Items.Add(childNode);
                }

            }
             catch
            {

            }


        }
    }
}
