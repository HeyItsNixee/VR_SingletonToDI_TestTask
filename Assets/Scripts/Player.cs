using UnityEngine;

public class Player : IPlayer
{
    //Player больше не создаёт зависимости сам.
    public int Health { get; set; }      // Здоровье игрока
    public int Lives { get; set; }       // Показатель жизней игрока
    public string Nickname { get; set; } // Имя игрока
    public string[] Skills { get; set; } // Таблица навыков игрока
    public IEquipment Equipment { get; } //Снаряжение (инвентарь) игрока



    public Player(IEquipment equipment) // Player получает экипировку через DI
    {
        Equipment = equipment;
    }
}
