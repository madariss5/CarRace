using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using UnityEngine;

namespace CarXStreet.Core.Bootstrap
{
    /// <summary>
    /// Entry point for the Bootstrap scene. Registers core services and loads the main menu.
    /// Attach to a root GameObject in Bootstrap.unity.
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] bool _dontDestroyOnLoad = true;

        void Awake()
        {
            if (_dontDestroyOnLoad)
            {
                DontDestroyOnLoad(gameObject);
            }

            RegisterCoreServices();
        }

        void Start()
        {
            if (ServiceLocator.TryGet<ISceneFlowService>(out var sceneFlow))
            {
                sceneFlow.LoadMainMenu();
            }
            else
            {
                Debug.LogWarning("[Bootstrap] ISceneFlowService not registered. Add SceneFlowManager to the scene or register it manually.");
            }
        }

        static void RegisterCoreServices()
        {
            var registry = ServiceLocator.Registry;

            if (!registry.TryResolve<IServiceRegistry>(out _))
            {
                registry.Register<IServiceRegistry>(registry);
            }
        }
    }
}
