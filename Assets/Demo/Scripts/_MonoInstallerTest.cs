using UnityEngine;

namespace andreasnull.Inject.Test
{
    public class _MonoInstallerTest : MonoInstaller
    {
        [SerializeField] Transform m_Transform;

        protected override void InstallBindings()
        {
            container.BindInstance(new A.Settings(name: "transporter", speed: 1f));
            container.Bind<IA,A>(m_Transform); // bind A as single
            container.Bind<IB, B1>(); // bind IB to B as single
            //container.Bind<C>(); // bind C as single
            container.Bind<ID,D>(); // bind D as single

            // I disabled property injections in this version
            // as I strongly believe it's a bad injection pattern.
            //container.Bind<PropertyInjectionTest>();
        }
    }
}