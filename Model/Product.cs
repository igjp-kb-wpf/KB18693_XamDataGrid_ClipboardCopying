namespace KB18693_WpfApp1.Model;

/// <summary>
/// 商品データを表すモデルクラス
/// </summary>
public class Product : BindableBase
{
    private int _id;
    public int Id
    {
        get => _id;
        set => SetProperty(ref _id, value);
    }

    private string _productName = "";
    public string ProductName
    {
        get => _productName;
        set => SetProperty(ref _productName, value);
    }

    private decimal _price;
    public decimal Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    private int _stockQuantity;
    public int StockQuantity
    {
        get => _stockQuantity;
        set => SetProperty(ref _stockQuantity, value);
    }
}
