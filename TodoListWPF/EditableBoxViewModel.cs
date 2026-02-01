using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace TodoListWPF
{
    public class EditableBoxViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

        private bool _isEditting = false;
        public bool IsEditting 
        {
            get => _isEditting;
            set
            {
                _isEditting = value;
                OnPropertyChanged(nameof(IsEditting));
            }
        
        }
        private string _todoText;
        public string TodoText
        {
            get => _todoText;
            set
            {
                _todoText = value;
                OnPropertyChanged(nameof(TodoText));
            }
        }

        private string _editBoxText = string.Empty;
        public string EditBoxText 
        {
            get => _editBoxText;          
            set
            {
                _editBoxText = value;
                OnPropertyChanged(nameof(EditBoxText));
            }
        }

        public ICommand EditTextCommand { get; set; }
        public ICommand ConfirmEditCommand { get; set; }
        public ICommand CancelCommand { get; set; }

        public EditableBoxViewModel()
        {
            EditTextCommand = new RelayCommand(EditText);
            ConfirmEditCommand = new RelayCommand(ConfirmEdit);
            CancelCommand = new RelayCommand(CancelEditText);
            _todoText = "Test text";
        }

        public void EditText()
        {
            IsEditting = !IsEditting;
            EditBoxText = TodoText;

        }

        public void ConfirmEdit()
        {IsEditting = !IsEditting;
            
        }

        public void CancelEditText()
        {IsEditting = !IsEditting;
            TodoText = EditBoxText;

        }

    }
}
