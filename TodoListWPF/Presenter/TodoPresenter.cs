using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListWPF.Models;
using static TodoListWPF.Contract.TodoContract;

namespace TodoListWPF.Presenter
{
    public class TodoPresenter : ITodoPresenter
    {
        List<TodoDTO> _todoList = new List<TodoDTO>();

        ITodoView _todoView;
        public TodoPresenter(ITodoView view)
        {
            _todoView = view;   
        }
        public void AddTodo(string todoText)
        {
            var todoDTO = new TodoDTO()
            {
                Title = todoText,
                Done = false
            };
            _todoList.Add(todoDTO);

            _todoView.RenderTodoItem(_todoList);
        }

        public void EditTodo(TodoDTO item)
        {
            var todoItem = _todoList.FirstOrDefault(todo => todo.Guid == item.Guid);
            
            todoItem.Title = item.Title;
            todoItem.Done = item.Done;
            _todoView.RenderTodoItem(_todoList);
        }

        public void RemoveTodo(TodoDTO item)
        {
            var todoItem = _todoList.FirstOrDefault(todo => todo.Guid == item.Guid);
            _todoList.Remove(todoItem);
            _todoView.RenderTodoItem(_todoList);
        }
    }
}
