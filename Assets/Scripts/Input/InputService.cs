using CarXStreet.Cars.Data;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Input.Interfaces;
using UnityEngine;

namespace CarXStreet.Input
{
    /// <summary>
    /// Central driving input service. Resolves registered <see cref="IDrivingInputSource"/> instances.
    /// </summary>
    public sealed class InputService : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] CompositeDrivingInputProvider _compositeProvider;
        [SerializeField] DrivingInputReader _keyboardReader;

        public void Initialize()
        {
            if (_compositeProvider == null)
            {
                _compositeProvider = GetComponent<CompositeDrivingInputProvider>();
            }

            if (_keyboardReader == null)
            {
                _keyboardReader = GetComponent<DrivingInputReader>();
            }

            if (_compositeProvider != null && _keyboardReader != null)
            {
                _compositeProvider.RegisterSource(_keyboardReader);
            }

            var mobileBridge = GetComponent<Mobile.MobileDrivingInputBridge>();
            if (_compositeProvider != null && mobileBridge != null)
            {
                _compositeProvider.RegisterSource(mobileBridge);
            }

            ServiceLocator.Registry.Register<InputService>(this);
        }

        public DrivingInputState ReadDrivingInput()
        {
            if (_compositeProvider != null)
            {
                return _compositeProvider.ReadInput();
            }

            if (ServiceLocator.TryGet<IDrivingInputSource>(out var source))
            {
                return source.ReadInput();
            }

            return DrivingInputState.Zero;
        }
    }
}
