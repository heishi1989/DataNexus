using DataNexus.Shared.Lockups;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataNexus.EdgeHost.UI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string _code = "";
        private string _name = "";

        public string Code
        {
            get => _code;
            set 
            {
                _code = value;
                OnProertyChanged();
            }
        }

        public string Name
        {
            get => _name;
            set 
            { 
                _name = value;
                OnProertyChanged();
            }
        }

        // Day la ham nhan ket qua tu popup
        // Sau do gan vao 2 property Code va Name
        // De hien thi tren UI
        // Ham nay popup se goi khi nguoi dung chon xong qua deleate
        public void OnLockupChosen(CodeNameDto dto)
        {
            Code = dto.Code;
            Name = dto.Name;
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        private void OnProertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
