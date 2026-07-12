using UnityEngine;

namespace CarXStreet.Core.Interfaces
{
  /// <summary>
  /// Components that follow or react to the active player transform (minimap, GPS, etc.).
  /// </summary>
  public interface IPlayerTransformReceiver
  {
    void SetPlayerTransform(Transform player);
  }
}
