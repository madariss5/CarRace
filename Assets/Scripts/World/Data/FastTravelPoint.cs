using System;
using UnityEngine;

namespace CarXStreet.World.Data
{
    /// <summary>
    /// Serializable fast-travel destination configured in world map assets.
    /// </summary>
    [Serializable]
    public struct FastTravelPoint
    {
        public string PointId;
        public string DisplayName;
        public Vector3 WorldPosition;
        public Quaternion WorldRotation;
        public WorldDistrictType District;
        public bool UnlockedByDefault;
    }
}
