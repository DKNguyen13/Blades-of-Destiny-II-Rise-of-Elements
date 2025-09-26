using MessagePipe;
using VContainer;
using VContainer.Unity;

public class GamePlayLifetimeScope : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // MessagePipe
        var option = builder.RegisterMessagePipe();
        builder.RegisterBuildCallback(c => GlobalMessagePipe.SetProvider(c.AsServiceProvider()));
        builder.RegisterMessageBroker<EnemyHitMessage>(option);
        builder.RegisterMessageBroker<PlayerHitMessage>(option);
        builder.RegisterMessageBroker<CameraShakeMessage>(option);
        builder.RegisterMessageBroker<PlayerDeathMessage>(option);
        builder.RegisterMessageBroker<EnemyDeathMessage>(option);

        // Game System
        builder.Register<ObjectPooling>(Lifetime.Singleton);

        //Camera
        builder.RegisterComponentInHierarchy<CameraShake>();

        //Player system
        builder.RegisterComponentInHierarchy<PlayerView>().As<IPlayerView>();
        builder.Register<PlayerModel>(Lifetime.Scoped).As<IPlayerModel>();
        builder.RegisterEntryPoint<PlayerPresenter>().AsSelf();
        builder.RegisterComponentInHierarchy<PlayerMovement>();

        //Enemy system
        builder.RegisterComponentInHierarchy<EnemySpawner>();
        // builder.RegisterComponentInHierarchy<EnemyView>().As<IEnemyView>();
        // builder.Register<EnemyModel>(Lifetime.Scoped).As<IEnemyModel>();
        // builder.RegisterEntryPoint<EnemyPresenter>().AsSelf();
        // builder.RegisterComponentInHierarchy<EnemyMovement>();
    }
}
