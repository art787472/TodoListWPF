using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoListWPF.Models
{
    public class TodoDTO
    {
       public Guid Guid { get; set; } = Guid.NewGuid(); 
        public string Title { get; set; }
        public bool Done { get; set; }
    }
}
