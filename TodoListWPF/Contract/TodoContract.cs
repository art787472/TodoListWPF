using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoListWPF.Models;

namespace TodoListWPF.Contract
{
    public class TodoContract
    {
        public interface ITodoView
        {
            void RenderTodoItem(List<TodoDTO> items);
            //void EditTodoItem(TodoDTO item);
            //void DeleteTodoItem(TodoDTO item);
        }

        public interface ITodoPresenter
        {
            void AddTodo(string todoText);
            void RemoveTodo(TodoDTO item);
            void EditTodo(TodoDTO item);
        }
    }
}
