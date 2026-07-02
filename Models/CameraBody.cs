namespace CameraStockManager.Models;

public class CameraBody : Equipment
{
    //property
    public double SensorResolutionMp { get; set; }

    //base ส่งค่ากลับ constuctor ไปทำงานหาแม่
    public CameraBody(string code, string name, decimal price, int reoderPoint, double sensorResolutionMp)
        : base(code, name, price, reoderPoint)
    {
        SensorResolutionMp = sensorResolutionMp;
    }

    // Override เปลื่ยนพฤติกรรม ทับแม่
    public override string GetDisplayInfo()
        => $"[กล้อง] {Name} ({SensorResolutionMp}MP) - คงเหลือ {Qty} ชิ้น";

}