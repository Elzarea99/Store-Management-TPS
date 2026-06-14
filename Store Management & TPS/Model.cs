using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace Store_Management__TPS
{
    public class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;
        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
    }

    public class Product : ObservableObject
    {
        private string _name;
        private string _sku;
        private decimal _price;
        private int _stockQuantity;

        public string Name { get => _name; set { _name = value; OnPropertyChanged(); } }
        public string SKU { get => _sku; set { _sku = value; OnPropertyChanged(); } }
        public decimal Price { get => _price; set { _price = value; OnPropertyChanged(); } }
        public int StockQuantity
        {
            get => _stockQuantity;
            set { _stockQuantity = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsLowStock)); }
        }
        public bool IsLowStock => StockQuantity < 5;
    }

    public class CartItem : ObservableObject
    {
        private int _quantity;
        public Product Product { get; set; }
        public int Quantity
        {
            get => _quantity;
            set { _quantity = value; OnPropertyChanged(); OnPropertyChanged(nameof(SubTotal)); }
        }
        public decimal SubTotal => Product.Price * Quantity;
    }

    public class Transaction : ObservableObject
    {
        public DateTime Date { get; set; }
        public decimal TotalAmount { get; set; }
        public ObservableCollection<CartItem> Items { get; set; }
    }
}