namespace CameraStockManager.Models;

public class Tripod : Equipment
{
    // property แบบ Auto อ่าน และ รับค่า
    public double MaxLoadKg { get; set; }

    // base ส่งค่ากลับไปหา Constuctor ที่คลาสแม่
    public Tripod(string code, string name, decimal price, int reorderPoint, double maxLoadKg)
        : base(code, name, price, reorderPoint)
    {  
        MaxLoadKg = maxLoadKg;
    }

    // override 
    public override string GetDisplayInfo()
        => $"[ขาตั้ง] {Name} (รับน้ำหนัก {MaxLoadKg} kg - คงเหลือ {Qty} ชิ้น)";

}
