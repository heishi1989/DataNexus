using DataNexus.EdgeHost.UI.Delegates;
using DataNexus.Shared.Lockups;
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

namespace DataNexus.EdgeHost.UI.View
{
    /// <summary>
    /// Interaction logic for LookupPopup.xaml
    /// </summary>
    public partial class LookupPopup : Window
    {
        private readonly CodeNameSelected.CodeNameSelectedHandler _callback;

        public LookupPopup(CodeNameSelected.CodeNameSelectedHandler callback)
        {
            _callback = callback;

            InitializeComponent();

            // Dữ liệu giả lập → thực tế con có thể bơm từ service
            GridLookup.ItemsSource = FakeData();

        }

        private static IEnumerable<CodeNameDto> FakeData() => new[]
        {
            new CodeNameDto { Code = "SP001", Name = "Sensor Temp" },
            new CodeNameDto { Code = "SP002", Name = "Sensor Humidity" },
            new CodeNameDto { Code = "AC101", Name = "Actuator Fan" },
            new CodeNameDto { Code = "GW001", Name = "Gateway Edge" },
        };

        private void SelectCurrent()
        {
            if (GridLookup.SelectedItem is CodeNameDto dto)
            {
                // Gọi delegate để trả kết quả về
                _callback(dto);
                DialogResult = true;
                Close();
            }
        }

        private void GridLookup_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        => SelectCurrent();

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter) { e.Handled = true; SelectCurrent(); }
            if (e.Key == Key.Escape) { e.Handled = true; Close(); }
        }
    }
}
