public interface IPlayer
{
    int Health { get; set; }        // Здоровье игрока
    int Lives { get; set; }         // Жизни игрока
    string Nickname { get; set; }   // Имя игрока
    string[] Skills { get; set; }   // Набор навыков игрока
    IEquipment Equipment { get; }   // Снаряжение игрока
}
