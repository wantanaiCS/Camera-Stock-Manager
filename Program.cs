using CameraStockManager.Models;

List<Equipment> stock = new()
{
    new Lens("LN-001", "เลนส์ 50mm f/1.8", 6900, 5, 50),
    new CameraBody("CB-001", "กล้อง Z6 III", 89000, 2, 24.5),
    new Tripod("TP-001", "ขาตั้งคาร์บอน", 4500, 3, 8),
};

foreach (var item in stock)
{
    Console.WriteLine(item.GetDisplayInfo());
}