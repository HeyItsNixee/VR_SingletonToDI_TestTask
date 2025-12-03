public class Weapon : IItem //Оружие
{
    public string Name { get; }
    public int Ammo { get; } //количество патронов

    public Weapon(string name, int ammo) //конструктор
    {
        Name = name;
        Ammo = ammo;
    }
}
