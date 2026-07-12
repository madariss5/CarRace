#if UNITY_EDITOR
using CarXStreet.Utilities.Constants;
using UnityEditor;
using UnityEngine;

namespace CarXStreet.Editor
{
    /// <summary>
    /// Applies recommended layer collision rules for open-world racing on mobile.
    /// </summary>
    public static class PhysicsLayerSetup
    {
        const string MenuPath = "CarXStreet/Setup/Apply Physics Layer Matrix";

        [MenuItem(MenuPath)]
        public static void ApplyLayerCollisionMatrix()
        {
            IgnoreLayerCollision("UI");
            IgnoreLayerCollision(GameLayers.Minimap);
            IgnoreLayerCollision("Ignore Raycast");
            IgnoreLayerCollisionBetween(GameLayers.Traffic, GameLayers.Traffic);
            IgnoreLayerCollisionBetween(GameLayers.VFX, GameLayers.PlayerVehicle);
            IgnoreLayerCollisionBetween(GameLayers.VFX, GameLayers.AIVehicle);
            IgnoreLayerCollisionBetween(GameLayers.VFX, GameLayers.Traffic);

            Debug.Log("[Physics] Layer collision matrix updated for mobile racing.");
        }

        static void IgnoreLayerCollision(string layerName)
        {
            var layer = LayerMask.NameToLayer(layerName);
            if (layer < 0)
            {
                return;
            }

            for (var i = 0; i < 32; i++)
            {
                Physics.IgnoreLayerCollision(layer, i, true);
            }
        }

        static void IgnoreLayerCollisionBetween(string layerA, string layerB)
        {
            var a = LayerMask.NameToLayer(layerA);
            var b = LayerMask.NameToLayer(layerB);
            if (a >= 0 && b >= 0)
            {
                Physics.IgnoreLayerCollision(a, b, true);
            }
        }
    }
}
#endif
