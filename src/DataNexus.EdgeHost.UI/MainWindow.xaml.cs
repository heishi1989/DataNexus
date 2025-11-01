using DataNexus.EdgeHost.UI.Delegates;
using DataNexus.EdgeHost.UI.View;
using DataNexus.EdgeHost.UI.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DataNexus.EdgeHost.UI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly MainViewModel _vm = new();
        public MainWindow()
        {
            InitializeComponent();
            DataContext = _vm;
        }

        private void TxtCode_OnPreviewKeyDown(Object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;

                // Tao deltedate nhan ket qua tra ve tu view model
                CodeNameSelected.CodeNameSelectedHandler callback = _vm.OnLockupChosen;

                // Goi popup, truyen vao delegate
                var popup = new LookupPopup(callback);
                popup.Owner = this;
                popup.WindowStartupLocation = WindowStartupLocation.CenterOwner;
                popup.ShowDialog();
            }
        }
    }
}