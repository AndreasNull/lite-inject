using UnityEngine;

namespace andreasnull.Inject.Test
{
    public interface ID : IHello { }
    public interface IB : IHello { }

    public interface IC : IHello { }

    public interface IA : IHello { }


    public interface IHello
    {
        string hello { get; }
    }

    public class A : IA, ITickable
    {
        readonly Transform m_Transform;
        readonly Settings m_Settings;

        public A(IB b, Settings settings, Transform transform)
        {
            Debug.Log($"I'm {settings.name} -> {b.hello}");
            m_Transform = transform;
            m_Settings = settings;
        }

        public string hello => "Hi form A";

        public void Tick(float deltaTime, float unscaledDeltaTime)
        {
            m_Transform.position += Vector3.up * Time.deltaTime * m_Settings.speed;
        }

        [System.Serializable]
        public class Settings
        {
            public string name;
            public float speed;

            public Settings(string name, float speed)
            {
                this.name = name;
                this.speed = speed;
            }
        }
    }

    public class B1 : IB
    {
        public string hello => "Hi form B1";
        public B1(IC c, ID d, C.Settings cSettings) 
            => Debug.Log($"I'm B1 -> {c.hello}, {d.hello}. {cSettings.hello}");

    }

    public class B2 : IB
    {
        public string hello => "Hi form B2";
        public B2(C c, D d) => Debug.Log($"I'm B2 -> {c.hello}, {d.hello}");
    }

    public class C : IC
    {
        private readonly Settings m_Settings;

        public class Settings
        {
            public string hello { get; private set; }

            public Settings(string hello)
            {
                this.hello = hello;
            }
        }

        public C(Settings settings)
        {
            Debug.Log($"I'm C");
            m_Settings = settings;
        }
        public string hello => m_Settings.hello;
    }

    public class D : ID
    {
        public D(IC c) => Debug.Log($"I'm D -> {c.hello}");
        public string hello => "Hi form D";
    }

    public interface IArgument
    {
        void Run();
    }

    public class Argument : IArgument
    {
        public void Run() => Debug.Log("I am an argument!");
    }

    public interface IArgumentConsumer
    {
        
    }
    
    public class ArgumentConsumer
    {
        public ArgumentConsumer(IArgument argument)
        {
            argument.Run();
        }
    }

    public class PropertyInjectionTest : IInitializable
    {
        [Inject]
        public D dProperty { get; set; }

        public void Initialize()
        {
            Debug.Log($"Hello from propert:: {dProperty.hello}");
        }
    }

}
