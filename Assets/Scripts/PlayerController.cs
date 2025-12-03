using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

public class PlayerController : MonoBehaviour
{
    [Inject]
    private IPlayer player; //VContainer внедряет Player автоматически

    private void Start()
    {
        Setup();
    }

    private void Update()
    {
        if (InputSystem.actions.FindAction("Left Click").IsPressed()) //При нажатии левой кнопки мыши - добавляем предмет в снаряжение
            AddItemToEquipment(new Weapon("Снайперская винтовка", Random.Range(0, 10))); 
        if (InputSystem.actions.FindAction("Right Click").IsPressed()) //При нажатии правой кнопки мыши - выводим информацию о доступном снаряжении
            WriteAllEquipmentToDebug(); 
    }

    private void WriteItemToDebug(IItem item)
    {
        //Здесь просто метод для вывода данных из IItem в Debug.Log
        switch (item)
        {
            case Weapon w:
                Debug.Log("Оружие: " + w.Name + "\nПатроны: " + w.Ammo);
                break;
            case Parachute p:
                Debug.Log("Парашют: " + p.Name);
                break;
            case RocketPack r:
                Debug.Log($"Ракетный ранец: " + r.Name + "\nЗаряд: " + r.Charges);
                break;
            default:
                Debug.Log("Предмет: " + item.Name);
                break;
        }
    }

    private void WriteAllEquipmentToDebug()
    {
        //Здесь просто метод для вывода данных Equipment в Debug.Log
        Debug.Log("Player Equipment:");
        foreach (var item in player.Equipment.Items)
            WriteItemToDebug(item);
    }

    private void Setup()
    {
        // Инициализация игрока
        player.Health = 100;
        player.Lives = 3;
        player.Nickname = "Никита";

        // Добавляем экипировку через DI
        var weapon = player.Equipment; // Equipment уже внедрён
        player.Equipment.AddItem(new Weapon("Автомат", 50));
        player.Equipment.AddItem(new Parachute());
        player.Equipment.AddItem(new RocketPack(3));

        Debug.Log("player.Nickname: " + player.Nickname + ".\nplayer.Health: " + player.Health);

        // Выводим экипировку
        foreach (var item in player.Equipment.Items)
            WriteItemToDebug(item);
    }

    public void AddItemToEquipment(IItem new_item)
    {
        //Метод добавления предмета в снаряжение
        player.Equipment.AddItem(new_item);
        Debug.Log("Добавлено в снаряжение: ");
        WriteItemToDebug(new_item);
    }
}
