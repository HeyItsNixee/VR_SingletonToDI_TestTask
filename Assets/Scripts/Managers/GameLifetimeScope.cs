using VContainer;
using VContainer.Unity;

public class GameLifetimeScope : LifetimeScope //контейнер IoC
{
    protected override void Configure(IContainerBuilder builder)
    {
        //Регистрация экипировки (инвентаря) как Singleton
        builder.Register<IEquipment, Equipment>(Lifetime.Singleton);

        //Регистрация Player как Singleton
        //Контейнер гарантирует, что будет один экземпляр объекта Player
        builder.Register<IPlayer, Player>(Lifetime.Singleton);

        //Регистрация предметов для экипировки (инвентаря)
        builder.RegisterInstance(new Weapon("Автомат", 50));
        builder.RegisterInstance(new Parachute());
        builder.RegisterInstance(new RocketPack(3));
    }
}
