using MessagePipe;
using VContainer;
using VContainer.Unity;

public class GamePlayTime : LifetimeScope
{
    protected override void Configure(IContainerBuilder builder)
    {
        // MessagePipe
        var option = builder.RegisterMessagePipe();
        builder.RegisterBuildCallback(c => GlobalMessagePipe.SetProvider(c.AsServiceProvider()));

        // Game System
        builder.Register<ObjectPooling>(Lifetime.Singleton);

        builder.RegisterComponentInHierarchy<EnemySpawner>();
    }
}
