using CameraStockManager.Models;

namespace CameraStockManager.Repositories;

//interface = สัญญาว่าต้องมี method อะไรบ้าง ไม่สนว่าข้างในเก็บข้อมูลอะไรบ้าง
public interface IEquipmentRepository
{
    void Add(Equipment item);
    Equipment? GetByCode(string code);
    List<Equipment> GetAll();
    void UpdateQty(string code, int newQty);
    void Delete(string code); 
}