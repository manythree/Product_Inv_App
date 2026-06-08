namespace ProductInventoryApp
{
    using ProductInventoryApp.Repositories;
    using ProductInventoryApp.Services;
    using ProductInventoryApp.UI;

    /// <summary>
    /// Application entry point with dependency injection container setup.
    /// Demonstrates the Service Locator pattern and Dependency Injection.
    /// </summary>
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Setup Dependency Injection Container
            var container = new SimpleServiceContainer();
            container.Register<IProductRepository, InMemoryProductRepository>();
            container.Register<IProductService, ProductService>();

            // Create and run the main form
            var mainForm = container.Resolve<MainForm>();
            Application.Run(mainForm);
        }
    }

    /// <summary>
    /// Simple Service Container for Dependency Injection.
    /// Provides a lightweight IoC container for managing object creation and dependencies.
    /// Demonstrates the Service Locator pattern with manual registration.
    /// </summary>
    public class SimpleServiceContainer
    {
        private readonly Dictionary<Type, Type> _registrations = new();
        private readonly Dictionary<Type, object> _singletons = new();

        /// <summary>
        /// Registers a service interface with its implementation.
        /// </summary>
        public void Register<TInterface, TImplementation>()
            where TImplementation : TInterface
        {
            _registrations[typeof(TInterface)] = typeof(TImplementation);

        }

        /// <summary>
        /// Registers a singleton instance.
        /// </summary>
        public void RegisterSingleton<TInterface>(TInterface instance) 
            where TInterface : class
        {
            _singletons[typeof(TInterface)] = instance;
        }

        /// <summary>
        /// Resolves a registered service, creating an instance with all dependencies.
        /// </summary>
        public T Resolve<T>() where T : class
        {
            var type = typeof(T);

            // Check if singleton exists
            if (_singletons.TryGetValue(type, out var singleton))
            {
                return (T)singleton;
            }

            // Check if type is registered
            if (_registrations.TryGetValue(type, out var implementationType))
            {
                return (T)CreateInstance(implementationType);
            }

            // Try to create instance directly if it's a concrete type
            if (!type.IsInterface && !type.IsAbstract)
            {
                return (T)CreateInstance(type);
            }

            throw new InvalidOperationException($"Unable to resolve type {type.Name}. Type not registered.");
        }

        private object CreateInstance(Type type)
        {
            var constructors = type.GetConstructors();

            if (constructors.Length == 0)
                throw new InvalidOperationException($"No public constructors found for type {type.Name}.");

            // Use the constructor with the most parameters (greedy constructor)
            var constructor = constructors.OrderByDescending(c => c.GetParameters().Length).First();
            var parameters = constructor.GetParameters();

            var parameterInstances = new object[parameters.Length];
            for (int i = 0; i < parameters.Length; i++)
            {
                var parameterType = parameters[i].ParameterType;
                parameterInstances[i] = Resolve(parameterType) 
                    ?? throw new InvalidOperationException($"Unable to resolve dependency of type {parameterType.Name}");
            }

            return Activator.CreateInstance(type, parameterInstances)
                ?? throw new InvalidOperationException($"Failed to create instance of type {type.Name}");
        }

        private object? Resolve(Type type)
        {
            // Check if singleton exists
            if (_singletons.TryGetValue(type, out var singleton))
            {
                return singleton;
            }

            // Check if type is registered
            if (_registrations.TryGetValue(type, out var implementationType))
            {
                return CreateInstance(implementationType);
            }

            // Try to create instance directly if it's a concrete type
            if (!type.IsInterface && !type.IsAbstract)
            {
                return CreateInstance(type);
            }

            return null;
        }
    }
}
