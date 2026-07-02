namespace CameraStockManager.Models;

public class Lens : Equipment
{
    // property 
    public int FocalLengthMm { get; set; }

    //base ส่งค่าไป constructor ของ Equipment ทำงานก่อน
    public Lens(string code, string name, decimal price, int reorderPoint, int focalLengthMm)
        : base(code, name, price, reorderPoint)
    {
        FocalLengthMm = focalLengthMm;
    }

    // override = เขียนพฤติกรรมของตัวเอง ทับ abstract method ของแม่
    public override string GetDisplayInfo()
        => $"[เลนส์] {Name} ({FocalLengthMm}mm) - คงเหลือ {Qty} ชิ้น";

}