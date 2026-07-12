using CarXStreet.Core.DI;
using CarXStreet.Core.Interfaces;
using CarXStreet.Core.Data;
using CarXStreet.World.Data;
using CarXStreet.World.ScriptableObjects;
using UnityEngine;

namespace CarXStreet.World.Travel
{
    /// <summary>
    /// Fast travel between unlocked points (garage, gas stations, districts).
    /// </summary>
    public sealed class FastTravelService : MonoBehaviour, IGameService, IInitializable
    {
        [SerializeField] WorldMapDefinition _worldMap;
        [SerializeField] Transform _playerTransform;

        ISaveService _saveService;

        public void Initialize()
        {
            ServiceLocator.Registry.Register<FastTravelService>(this);
            _saveService = ServiceLocator.TryGet<ISaveService>(out var save) ? save : null;
        }

        void Awake() => Initialize();

        public void SetPlayerTransform(Transform player) => _playerTransform = player;

        public bool CanTravelTo(string pointId)
        {
            var point = FindPoint(pointId);
            if (point == null)
            {
                return false;
            }

            return point.Value.UnlockedByDefault || IsDiscovered(pointId);
        }

        public bool TryTravel(string pointId)
        {
            if (_playerTransform == null || !CanTravelTo(pointId))
            {
                return false;
            }

            var point = FindPoint(pointId);
            if (point == null)
            {
                return false;
            }

            var value = point.Value;
            _playerTransform.SetPositionAndRotation(value.WorldPosition, value.WorldRotation);
            DiscoverPoint(pointId);
            return true;
        }

        public void DiscoverPoint(string pointId)
        {
            if (_saveService?.Data == null || string.IsNullOrEmpty(pointId))
            {
                return;
            }

            var data = _saveService.Data;
            if (data.DiscoveredFastTravelIds == null)
            {
                data.DiscoveredFastTravelIds = new[] { pointId };
            }
            else
            {
                foreach (var id in data.DiscoveredFastTravelIds)
                {
                    if (id == pointId)
                    {
                        return;
                    }
                }

                var list = new System.Collections.Generic.List<string>(data.DiscoveredFastTravelIds) { pointId };
                data.DiscoveredFastTravelIds = list.ToArray();
            }

            _saveService.Save();
        }

        bool IsDiscovered(string pointId)
        {
            var ids = _saveService?.Data?.DiscoveredFastTravelIds;
            if (ids == null)
            {
                return false;
            }

            foreach (var id in ids)
            {
                if (id == pointId)
                {
                    return true;
                }
            }

            return false;
        }

        FastTravelPoint? FindPoint(string pointId)
        {
            if (_worldMap?.FastTravelPoints == null)
            {
                return null;
            }

            foreach (var point in _worldMap.FastTravelPoints)
            {
                if (point.PointId == pointId)
                {
                    return point;
                }
            }

            return null;
        }
    }
}
