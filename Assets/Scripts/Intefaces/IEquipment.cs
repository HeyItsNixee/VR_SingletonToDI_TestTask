using System.Collections.Generic;

public interface IEquipment
{
    public void AddItem(IItem item); //метод добавлени€ предмета в снар€жение
    public IReadOnlyList<IItem> Items { get; } //поле, readonly, позвол€ющее выводить информацию о снар€жении
}