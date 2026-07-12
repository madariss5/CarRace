using UnityEngine;

namespace CarXStreet.Utilities.Extensions
{
    public static class LayerMaskExtensions
    {
        public static bool Contains(this LayerMask mask, int layer) =>
            (mask.value & (1 << layer)) != 0;

        public static void SetLayerRecursively(this GameObject root, int layer)
        {
            if (root == null)
            {
                return;
            }

            root.layer = layer;
            foreach (Transform child in root.transform)
            {
                child.gameObject.SetLayerRecursively(layer);
            }
        }
    }
}
