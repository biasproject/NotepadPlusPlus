using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.CompilerServices; // Important pentru [CallerMemberName]

namespace NotepadPlusPlus.Viewmodel
{
    public class FileTabViewModel : INotifyPropertyChanged
    {
        private string _title;
        private string _content;
        private bool _isDirty;


        public string Title
        {
            get => _isDirty ? _title + "*" : _title;
            set { _title = value; OnPropertyChanged();

            }
        }

        public string Content
        {
            get => _content;
            set
            {
                if(_content != value)
                {
                    _content = value;
                    IsDirty = true;
                    OnPropertyChanged();
                }
            }
        }

        public bool IsDirty
        {
            get => _isDirty;
            set
            {
                _isDirty = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        public string FilePath { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
