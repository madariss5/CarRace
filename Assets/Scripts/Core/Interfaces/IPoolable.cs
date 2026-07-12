namespace CarXStreet.Core.Interfaces
{
    /// <summary>
    /// Implemented by objects that participate in object pooling.
    /// </summary>
    public interface IPoolable
    {
        void OnSpawnedFromPool();
        void OnReturnedToPool();
    }
}
