using System;
using System.Collections.Generic;
using UnityEngine;

namespace CarXStreet.Core.Pooling
{
    public interface IObjectPool<T> where T : Component
    {
        T Get();
        void Return(T instance);
        void Prewarm(int count);
        int ActiveCount { get; }
        int InactiveCount { get; }
    }

    /// <summary>
    /// Generic GameObject pool for high-frequency spawn/despawn (traffic, VFX, projectiles).
    /// </summary>
    public sealed class ObjectPool<T> : IObjectPool<T> where T : Component
    {
        readonly T _prefab;
        readonly Transform _parent;
        readonly Stack<T> _inactive = new();
        readonly HashSet<T> _active = new();

        public ObjectPool(T prefab, Transform parent = null, int prewarmCount = 0)
        {
            _prefab = prefab ?? throw new ArgumentNullException(nameof(prefab));
            _parent = parent;

            if (prewarmCount > 0)
            {
                Prewarm(prewarmCount);
            }
        }

        public int ActiveCount => _active.Count;
        public int InactiveCount => _inactive.Count;

        public T Get()
        {
            var instance = _inactive.Count > 0 ? _inactive.Pop() : CreateInstance();
            _active.Add(instance);
            instance.gameObject.SetActive(true);

            if (instance is Interfaces.IPoolable poolable)
            {
                poolable.OnSpawnedFromPool();
            }

            return instance;
        }

        public void Return(T instance)
        {
            if (instance == null || !_active.Remove(instance))
            {
                return;
            }

            if (instance is Interfaces.IPoolable poolable)
            {
                poolable.OnReturnedToPool();
            }

            instance.gameObject.SetActive(false);
            _inactive.Push(instance);
        }

        public void Prewarm(int count)
        {
            for (var i = 0; i < count; i++)
            {
                var instance = CreateInstance();
                instance.gameObject.SetActive(false);
                _inactive.Push(instance);
            }
        }

        T CreateInstance()
        {
            var instance = UnityEngine.Object.Instantiate(_prefab, _parent);
            return instance;
        }
    }
}
