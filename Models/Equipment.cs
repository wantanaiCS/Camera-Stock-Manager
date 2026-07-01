namespace CameraStockManager.Models;

public abstract class Equipment
{
    
    public string Code { get; }
    public string Name { get; set; }
    public decimal Price { get; set; }
    public int ReorderPoint { get; set; }

    //Validate Qty
    private int _qty;
    public int Qty
    { 
        get => _qty;
        set
        {
            if (value < 0)
                throw new ArgumentException("จำนวนสินค้าห้ามติดลบ");
            _qty = value;
        }
    }
    
    //Constructor
    protected Equipment(string code, string name, decimal price, int reorderPoint)
    {
        Code = code;
        Name = name;
        Price = price;
        ReorderPoint = reorderPoint;
        Qty = 0;
    }

    // Method ไม่ต้อง Override
    public bool IsLowStock() => Qty <= ReorderPoint;

    public void Restock(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("จำนวนที่เติมต้องมากกว่า 0");
        Qty += amount;
    }

    public void Sell(int amount)
    {
        if (amount <= 0)
            throw new ArgumentException("จำนวนที่ขายต้องมากกว่า 0");
        if (amount > Qty)
            throw new InvalidOperationException("สินค้าในสต็อกไม่เพียงพอ");

        Qty -= amount;
    }

    public abstract string GetDisplayInfo();
}