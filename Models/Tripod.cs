namespace CameraStockManager.Models;

public class Tripod : Equipment
{
    public double MaxLoadKg { get; set; }

    public Tripod(string code, string name, decimal price, int reorderPoint, double maxLoadKg)
        : base(code, name, price, reorderPoint)
    {  
        MaxLoadKg = maxLoadKg;
    }

    public override string GetDisplayInfo()
        => $"[ขาตั้ง] {Name} (รับน้ำหนัก {MaxLoadKg} kg - คงเหลือ {Qty} ชิ้น)";

}
