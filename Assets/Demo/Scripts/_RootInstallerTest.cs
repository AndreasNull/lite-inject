namespace andreasnull.Inject.Test
{
    public class _RootInstallerTest : MonoInstaller
    {
        protected override void InstallBindings()
        {
            container.Bind<IC,C>(); // bind C as single

            container.BindInstance(new C.Settings("Hello from C!"));

            var argument = new Argument();
            container.Bind<IArgumentConsumer, ArgumentConsumer>(argument);
        }
    }
}