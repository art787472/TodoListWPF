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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TodoListWPF
{
    /// <summary>
    /// Interaction logic for EditableTextControl.xaml
    /// </summary>
    public partial class EditableTextControl : UserControl
    {
        public EditableTextControl()
        {
            InitializeComponent();
            DataContext = new EditableBoxViewModel();
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            // Switch to Edit Mode
            //TextLabel.Visibility = Visibility.Collapsed;
            //EditBtn.Visibility = Visibility.Collapsed;

            //EditBox.Visibility = Visibility.Visible;
            //EditActionsPanel.Visibility = Visibility.Visible;
            
            // Focus the text box
            EditBox.Focus();
        }

        private void ConfirmBtn_Click(object sender, RoutedEventArgs e)
        {
            // Switch back to Read Mode
            //EditBox.Visibility = Visibility.Collapsed;
            //EditActionsPanel.Visibility = Visibility.Collapsed;

            //TextLabel.Visibility = Visibility.Visible;
            //EditBtn.Visibility = Visibility.Visible;
        }
    }
}
