namespace CameraStockManager.Models;

public class CameraBody : Equipment
{
    public double SensorResolutionMp { get; set; }

    public CameraBody(string code, string name, decimal price, int reoderPoint, double sensorResolutionMp)
        : base(code, name, price, reoderPoint)
    {
        SensorResolutionMp = sensorResolutionMp;
    }

    public override string GetDisplayInfo()
        => $"[กล้อง] {Name} ({SensorResolutionMp}MP) - คงเหลือ {Qty} ชิ้น";

}