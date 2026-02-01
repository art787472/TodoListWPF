using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using PropertyChanged;

namespace TodoListWPF
{
    [AddINotifyPropertyChangedInterface]
    public class TodoItem
    {
        public TodoItem() 
        {
            EditCommand = new RelayCommand(Edit);
            //DeleteCommand = new RelayCommand(Delete);
            
        }

        public Guid Guid { get; set; } = Guid.NewGuid();
        public string Title { get; set; }

        [AlsoNotifyFor(nameof(Status))]
        public bool IsDone { get; set; }
        public string Status => IsDone ? "完成" : "未完成";
        public bool IsEditting { get; set; }

        public ICommand EditCommand { get; set; }

        public void Edit()
        {
            IsEditting = !IsEditting;
        }

        

    }
}
