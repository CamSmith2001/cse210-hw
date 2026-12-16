public class Product
{
    private string _productName;
    private int _productId;
    private int _pricePerUnit;
    private int _productQuantity;

    public Product(string productName, int id, int pricePerUnit, int quantity)
    {
        _productName = productName;
        _productId = id;
        _pricePerUnit = pricePerUnit;
        _productQuantity = quantity;
    }

    public string GetProductName()
    {
        return _productName;
    }

    public int GetProductId()
    {
        return _productId;
    }

    public float GetProductCost()
    {
        return _pricePerUnit * _productQuantity;
    } 
}