using System.Collections.Generic;

public class Equipment : IEquipment
{
    private readonly List<IItem> _items = new List<IItem>(); //список предметов в снар€жении
    public IReadOnlyList<IItem> Items => _items.AsReadOnly(); //метод, позвол€ющий получить список предметов, readonly

    public void AddItem(IItem item) //метод добавл€ющий предмет в снар€жение
    {
        _items.Add(item);
    }
}
