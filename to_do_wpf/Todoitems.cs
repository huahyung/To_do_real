using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace to_do_wpf
{
    
    public  class TodoItems
    {


        public int idToDoItems { get; set; }
        public int idUsers { get; set; }
        public string Title { get; set; } = string.Empty;
        
        public bool Iscompleted { get; set; }
        public DateTime TimeCreated { get; set; }
     
        public Users Users { get; set; } = null!;
    }
}
