using CameraStockManager.Models;

namespace CameraStockManager.Repositories;

public class InMemoryEquipmentRepository : IEquipmentRepository
{
    private readonly List<Equipment> _data = new();

    public void Add(Equipment item)
    {
        // ⚠️ ต้องเช็ครหัสซ้ำตรงนี้ด้วย — ไม่งั้นจะเพิ่มรหัสซ้ำได้แบบเงียบๆ
        // ต่างจากตอนต่อ SQL Server จริงใน Phase 8 ที่ฐานข้อมูลจะปฏิเสธให้เองอัตโนมัติ
        // (เพราะตั้ง Code เป็น PRIMARY KEY ไว้ใน Phase 7.3) — เขียนเช็คตรงนี้ไว้ก่อน
        // เพื่อให้พฤติกรรมตอนทดสอบด้วย memory เหมือนกับตอนใช้ SQL Server จริงเป๊ะๆ
        if (_data.Any(x => x.Code == item.Code))
            throw new InvalidOperationException($"มีรหัส {item.Code} อยู่แล้ว");

        _data.Add(item);
    }

    public Equipment? GetByCode(string code)
        => _data.FirstOrDefault(x => x.Code == code);

    public List<Equipment> GetAll() => _data;

    public void UpdateQty(string code, int newQty)
    {
        var item = GetByCode(code)
            ?? throw new KeyNotFoundException($"ไม่พบรหัส {code}");
        item.Qty = newQty;
    }

    public void Delete(string code)
    {
        var item = GetByCode(code);
        if (item != null) _data.Remove(item);
    }
}