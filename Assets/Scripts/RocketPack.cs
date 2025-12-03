public class RocketPack : IItem //Ракетный ранец
{
    public string Name => "RocketPack";
    public int Charges { get; } // количество зарядов для ранца

    public RocketPack(int charges) //конструктор
    {
        Charges = charges;
    }
}
