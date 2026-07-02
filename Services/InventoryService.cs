using CameraStockManager.Models;

namespace CameraStockManager.Models;

public class InventoryService
{
    // List หลักสำหรับเก็บอุปกรณ์ทั้งหมด
    // เหมาะกับการวนลูป แสดงรายการ หรือคำนวณข้อมูลต่าง ๆ
    private readonly List<Equipment> _items = new();

    // Dictionary ใช้ค้นหาสินค้าจาก Code ได้รวดเร็ว
    // Key = รหัสสินค้า (เช่น L001)
    // Value = Object ตัวเดียวกับที่อยู่ใน _items (เป็น Reference เดียวกัน)
    // จึงไม่ทำให้ข้อมูลซ้ำในหน่วยความจำ
    private readonly Dictionary<string, Equipment> _lookup = new();

    // เพิ่มอุปกรณ์เข้า Inventory
    public void Add(Equipment item)
    {
        // ตรวจสอบก่อนว่ามีรหัสนี้อยู่แล้วหรือไม่
        // ถ้ามี แสดงว่าเป็นสินค้าซ้ำ
        if (_lookup.ContainsKey(item.Code))
            throw new InvalidOperationException($"มีรหัส {item.Code} อยู่แล้ว");

        // เพิ่มลง List เพื่อเก็บรายการทั้งหมด
        _items.Add(item);

        // เพิ่มลง Dictionary เพื่อค้นหาด้วย Code ได้เร็ว
        _lookup.Add(item.Code, item);
    }

    // ค้นหาสินค้าจาก Code
    public Equipment? FindByCode(string code)
        // TryGetValue จะคืน true ถ้าเจอ
        // ถ้าเจอจะเก็บ Object ไว้ในตัวแปร item
        // ถ้าไม่เจอ คืนค่า null
        => _lookup.TryGetValue(code, out var item) ? item : null;

    // คืนรายการสินค้าทั้งหมด
    // ใช้ IReadOnlyList เพื่อให้ภายนอกอ่านข้อมูลได้
    // แต่ไม่สามารถ Add() หรือ Remove() ได้
    public IReadOnlyList<Equipment> GetAll() => _items;

    // คืนเฉพาะสินค้าที่ใกล้หมด
    public List<Equipment> GetLowStockItems()
        // Where() จะวนดูทีละตัว
        // ถ้า IsLowStock() เป็น true จะเก็บไว้
        => _items.Where(x => x.IsLowStock()).ToList();

    // ตรวจสอบสถานะของสินค้า
    public string GetStockStatus(Equipment item) => item.Qty switch
    {
        // จำนวนเป็น 0
        0 => "หมด",

        // น้อยกว่าหรือเท่าจุดสั่งซื้อ
        var q when q <= item.ReorderPoint => "น้อย",

        // มากกว่าจุดสั่งซื้อ แต่ยังไม่เกิน 3 เท่า
        var q when q <= item.ReorderPoint * 3 => "พอ",

        // มากกว่า 3 เท่าของจุดสั่งซื้อ
        _ => "เกิน"
    };
}