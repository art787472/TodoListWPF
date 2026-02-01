using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Xml.Linq;
using PropertyChanged;
using TodoListWPF.Models;
using TodoListWPF.Presenter;
using static TodoListWPF.Contract.TodoContract;

namespace TodoListWPF
{
    [AddINotifyPropertyChangedInterface]
    public class TodoViewModel: ITodoView
    {
        public string Title { get; set; }

        public string TodoText { get; set; }    
        public string EditBoxText { get; set; }
        public ObservableCollection<TodoItem> Todos { get; set; } = new ObservableCollection<TodoItem>();

        public ICommand EditTextCommand { get; set; }
        public ICommand ConfirmEditCommand { get; set; }
        public ICommand AddTodoCommand { get; set; }
        public ICommand CancelCommand { get; set; }
        public ICommand DeleteCommand { get; set; }

        public ITodoPresenter presenter { get; set; }
        public TodoViewModel()
        {
            this.presenter = new TodoPresenter(this);
            AddTodoCommand = new RelayCommand<string>(presenter.AddTodo);
            EditTextCommand = new RelayCommand(EditText);
            ConfirmEditCommand = new RelayCommand<TodoItem>(ConfirmEdit);
            CancelCommand = new RelayCommand(CancelEditText);
            DeleteCommand = new RelayCommand<TodoItem>(RemoveTodo);
        }



        public void RemoveTodo(TodoItem item)
        {
            var todoDTO = new TodoDTO()
            {
                Guid = item.Guid,
                Title = item.Title,
                Done = item.IsDone
            };
            presenter.RemoveTodo(todoDTO);
        }

        public void AddTodo()
        {
            if (string.IsNullOrEmpty(Title))
                return;

            var todoName = Title;
            

            presenter.AddTodo(todoName);
        }

        public void EditText()
        {
            
            EditBoxText = TodoText;

        }

        public void ConfirmEdit(TodoItem item)
        {
            //TodoTxt.Text = EditBoxText
            //TodoText = EditBoxText
            //SetTTodoText(EditBoxText)
            TodoText = EditBoxText;

            var editTodo = new TodoDTO()
            {
                Guid = item.Guid,
                Title = item.Title,
                Done = item.IsDone,
            };

            item.IsEditting = false;
            presenter.EditTodo(editTodo);
        }

        public void CancelEditText()
        {
            
            TodoText = EditBoxText;
            
        }

        

        

        public void RenderTodoItem(List<TodoDTO> items)
        {
                
            var list = items.Select(item => new TodoItem()
            {
                Guid= item.Guid,
                Title = item.Title,
                IsDone = item.Done,

            }).ToList();
            Todos = new ObservableCollection<TodoItem>(list);
        }
    }
}
