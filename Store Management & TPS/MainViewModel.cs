using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;

namespace Store_Management__TPS
{
    public class MainViewModel : ObservableObject
    {
        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<CartItem> Cart { get; set; }
        public ObservableCollection<Transaction> Transactions { get; set; }

        private Product _selectedProduct;
        public Product SelectedProduct
        {
            get => _selectedProduct;
            set { _selectedProduct = value; OnPropertyChanged(); }
        }

        private Product _selectedPosProduct;
        public Product SelectedPosProduct
        {
            get => _selectedPosProduct;
            set { _selectedPosProduct = value; OnPropertyChanged(); }
        }

        private decimal _subTotal;
        public decimal SubTotal { get => _subTotal; set { _subTotal = value; OnPropertyChanged(); } }

        public decimal Tax => SubTotal * 0.14m;
        public decimal FinalTotal => SubTotal + Tax;

        public ICommand AddProductCommand { get; }
        public ICommand AddToCartCommand { get; }
        public ICommand CheckoutCommand { get; }

        public MainViewModel()
        {
            Products = new ObservableCollection<Product>();
            Cart = new ObservableCollection<CartItem>();
            Transactions = new ObservableCollection<Transaction>();

            // بيانات تجريبية لتبدأ بها الواجهة ممتلئة
            Products.Add(new Product { Name = "Laptop i7", SKU = "LP-990", Price = 25000m, StockQuantity = 8 });
            Products.Add(new Product { Name = "Wireless Mouse", SKU = "MS-202", Price = 450m, StockQuantity = 3 });
            Products.Add(new Product { Name = "Keyboard RGB", SKU = "KB-101", Price = 900m, StockQuantity = 12 });

            AddProductCommand = new RelayCommand(AddProduct);
            AddToCartCommand = new RelayCommand(AddToCart, CanAddToCart);
            CheckoutCommand = new RelayCommand(Checkout, CanCheckout);
        }

        private void AddProduct(object obj)
        {
            Products.Add(new Product { Name = "منتج جديد", SKU = "0000", Price = 0, StockQuantity = 10 });
        }

        private bool CanAddToCart(object obj) => SelectedPosProduct != null && SelectedPosProduct.StockQuantity > 0;
        private void AddToCart(object obj)
        {
            var existingItem = Cart.FirstOrDefault(c => c.Product.SKU == SelectedPosProduct.SKU);
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                Cart.Add(new CartItem { Product = SelectedPosProduct, Quantity = 1 });
            }

            SelectedPosProduct.StockQuantity--;
            UpdateTotals();
        }

        private bool CanCheckout(object obj) => Cart.Any();
        private void Checkout(object obj)
        {
            var newTransaction = new Transaction
            {
                Date = DateTime.Now,
                TotalAmount = FinalTotal,
                Items = new ObservableCollection<CartItem>(Cart)
            };
            Transactions.Add(newTransaction);

            Cart.Clear();
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            SubTotal = Cart.Sum(c => c.SubTotal);
            OnPropertyChanged(nameof(Tax));
            OnPropertyChanged(nameof(FinalTotal));
        }
    }
}