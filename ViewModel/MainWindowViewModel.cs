using System.Collections.ObjectModel;
using KB18693_WpfApp1.Model;

namespace KB18693_WpfApp1.ViewModel;

/// <summary>
/// MainWindow のビューモデル
/// </summary>
public class MainWindowViewModel : BindableBase
{
    private ObservableCollection<Product>? _products;
    public ObservableCollection<Product>? Products
    {
        get => _products;
        set => SetProperty(ref _products, value);
    }

    public MainWindowViewModel()
    {
        Products = new ()
        {
            new () { Id = 1, ProductName = "ノートパソコン", Price = 128000m, StockQuantity = 15 },
            new () { Id = 2, ProductName = "デスクトップパソコン", Price = 156000m, StockQuantity = 8 },
            new () { Id = 3, ProductName = "液晶モニター", Price = 32800m, StockQuantity = 25 },
            new () { Id = 4, ProductName = "ワイヤレスキーボード", Price = 4980m, StockQuantity = 50 },
            new () { Id = 5, ProductName = "ワイヤレスマウス", Price = 3280m, StockQuantity = 60 },
            new () { Id = 6, ProductName = "外付けSSD", Price = 12800m, StockQuantity = 30 },
            new () { Id = 7, ProductName = "プリンター", Price = 24800m, StockQuantity = 12 },
            new () { Id = 8, ProductName = "Webカメラ", Price = 6980m, StockQuantity = 40 },
            new () { Id = 9, ProductName = "ヘッドセット", Price = 8980m, StockQuantity = 22 },
            new () { Id = 10, ProductName = "USBハブ", Price = 2980m, StockQuantity = 70 },
        };
    }
}
