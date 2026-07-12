using System;
using UnityEngine;

namespace CarXStreet.Cars.ScriptableObjects
{
    /// <summary>
    /// Rim option available in the garage for a vehicle or globally.
    /// </summary>
    [Serializable]
    public sealed class RimOption
    {
        [SerializeField] string _rimId = "stock";
        [SerializeField] string _displayName = "Stock";
        [SerializeField] Material _rimMaterial;
        [SerializeField] Mesh _rimMesh;
        [SerializeField] Vector3 _rimScale = Vector3.one;
        [SerializeField] int _price;

        public string RimId => _rimId;
        public string DisplayName => _displayName;
        public Material RimMaterial => _rimMaterial;
        public Mesh RimMesh => _rimMesh;
        public Vector3 RimScale => _rimScale;
        public int Price => _price;
    }
}
