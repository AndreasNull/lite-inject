# Lite DI for Unity

A lightweight and easy-to-use Dependency Injection (DI) module for Unity.  
Created to avoid the complexity and overhead of full-featured DI frameworks like Zenject, this module focuses on the essentials—ideal for small to mid-sized Unity projects that want clean and maintainable architecture without unnecessary boilerplate.

## ✨ Features

- **Simple and minimalistic** – drop the module into your project and start clean coding in minutes.
- **Full support for constructor injection** – bind interfaces, concrete classes, or specific instances.
- **Flexible binding configuration**
  - Bind interface → implementation
  - Bind concrete class → itself
  - Bind specific instance (useful for singletons or runtime data)
- **No property injection** – by design, to encourage good DI patterns and avoid ambiguity.

## 🚫 No Property Injection (On Purpose)

This module **intentionally disables property injection**.  
While it’s convenient in some cases, property injection is generally harder to debug and makes dependencies less explicit. Constructor injection is recommended for clarity, testability, and better code architecture.

## 🛠️ Usage Example

```csharp
/// Interfaces
public interface IHello
{
    string hello { get; }
}

public interface IA : IHello { }
public interface IB : IHello { }
public interface ID : IHello { }

/// Implementations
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

public class D : ID
{
    public D(IC c) => Debug.Log($"I'm D -> {c.hello}");
    public string hello => "Hi form D";
}

/// Installer
public class _MonoInstallerTest : MonoInstaller
{
    [SerializeField] Transform m_Transform;

    protected override void InstallBindings()
    {
        container.BindInstance(new A.Settings(name: "transporter", speed: 1f));
        container.Bind<IA,A>(m_Transform); // bind A as single
        container.Bind<IB, B1>(); // bind IB to B as single
        container.Bind<ID,D>(); // bind D as single

        // I disabled property injections in this version
        // as I strongly believe it's a bad injection pattern.
        //container.Bind<PropertyInjectionTest>();
    }
}
```

## 📦 Installation
The module is a local modul under: `Packages\com.andreasnull.module.inject`
TODO: When I feel that this is a mature porject I can publish the package via OpenUPM or another registry.

## 🎯 When to Use
- Small to medium Unity projects
- Prototypes and game jams
- Teams or solo developers who want DI without all the bells and whistles of big frameworks
- Unity developers who value clean architecture and simple code

## 🔧 Roadmap & Contributions

This DI module is intentionally lean, but open for ideas!
Feel free to submit issues, feature requests, or contribute to the repository.

## 📄 License

This project is licensed under the MIT License
.