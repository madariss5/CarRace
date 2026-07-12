using CarXStreet.Cars.ScriptableObjects;
using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Gameplay.Garage;
using CarXStreet.Player;
using CarXStreet.Utilities.Constants;
using UnityEngine;

namespace CarXStreet.Player.Spawning
{
    /// <summary>
    /// Spawns the player's selected garage car and applies saved customization.
    /// </summary>
    public sealed class PlayerVehicleSpawner : MonoBehaviour
    {
        [Header("Spawn")]
        [SerializeField] GameObject _vehiclePrefab;
        [SerializeField] CarCatalogService _catalogService;
        [SerializeField] Transform _spawnPoint;
        [SerializeField] CarDefinition _carDefinitionOverride;
        [SerializeField] bool _useSavedGarageLoadout = true;

        [Header("Services")]
        [SerializeField] Camera.CameraRigService _cameraRigService;
        [SerializeField] UI.Vehicle.VehicleHudController _hudController;
        [SerializeField] GarageLoadoutApplier _loadoutApplier;

        PlayerVehicleController _activePlayer;

        public PlayerVehicleController ActivePlayer => _activePlayer;

        void Start() => Spawn();

        public PlayerVehicleController Spawn()
        {
            var prefab = ResolvePrefab();
            if (prefab == null)
            {
                Debug.LogError("[PlayerVehicleSpawner] Vehicle prefab is not assigned.");
                return null;
            }

            var point = _spawnPoint != null ? _spawnPoint : transform;
            var instance = Instantiate(prefab, point.position, point.rotation);
            instance.tag = GameTags.PlayerVehicle;

            _activePlayer = instance.GetComponent<PlayerVehicleController>();
            if (_activePlayer == null)
            {
                _activePlayer = instance.AddComponent<PlayerVehicleController>();
            }

            if (_useSavedGarageLoadout && _loadoutApplier != null)
            {
                _loadoutApplier.ApplyToVehicle(instance);
            }
            else if (_carDefinitionOverride != null)
            {
                _activePlayer.SetCarDefinition(_carDefinitionOverride);
            }

            _cameraRigService?.SetFollowTarget(instance.transform);
            _hudController?.BindVehicle(_activePlayer.Vehicle);

            var openWorld = FindFirstObjectByType<Gameplay.OpenWorld.OpenWorldModeController>();
            openWorld?.BindPlayer(instance.transform);

            return _activePlayer;
        }

        GameObject ResolvePrefab()
        {
            if (!_useSavedGarageLoadout || _catalogService == null)
            {
                return _vehiclePrefab;
            }

            if (!ServiceLocator.TryGet<ISaveService>(out var save))
            {
                return _vehiclePrefab;
            }

            var entry = _catalogService.GetEntry(save.GetSelectedCarId());
            if (entry?.PreviewPrefab != null)
            {
                return entry.PreviewPrefab;
            }

            return _vehiclePrefab;
        }
    }
}
