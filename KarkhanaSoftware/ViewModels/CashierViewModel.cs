using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace KarkhanaSoftware.ViewModels  // ✅ must match this
{
    public class CashierViewModel : INotifyPropertyChanged  // ✅ must be public
    {
        private string _cashierName = string.Empty;
        public string CashierName
        {
            get => _cashierName;
            set { _cashierName = value; OnPropertyChanged(); }
        }

        private string _mobNumber = string.Empty;
        public string MobNumber
        {
            get => _mobNumber;
            set { _mobNumber = value; OnPropertyChanged(); }
        }

        private decimal _kataInDollar;
        public decimal KataInDollar
        {
            get => _kataInDollar;
            set { _kataInDollar = value; OnPropertyChanged(); }
        }

        private decimal _kataInAfghani;
        public decimal KataInAfghani
        {
            get => _kataInAfghani;
            set { _kataInAfghani = value; OnPropertyChanged(); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged([CallerMemberName] string prop = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(prop));
        }
    }
}
