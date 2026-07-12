#if UNITY_EDITOR
using CarXStreet.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace CarXStreet.Editor
{
    public static class FreeCoinsSceneSetup
    {
        const string ScenePath = "Assets/Racing_Game/Scene/Garage.unity";
        const string FreeCoinsButtonName = "Free Coins";

        [MenuItem("CarXStreet/Setup/Wire Free Coins Coming Soon")]
        public static void WireFreeCoinsButton()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            var popup = Object.FindFirstObjectByType<ComingSoonPopup>();
            if (popup == null)
            {
                var canvas = GameObject.Find("Canvas");
                if (canvas == null)
                {
                    Debug.LogError("[Overtake] Canvas not found in Garage scene.");
                    return;
                }

                popup = canvas.AddComponent<ComingSoonPopup>();
            }

            var freeCoins = GameObject.Find(FreeCoinsButtonName);
            if (freeCoins == null)
            {
                Debug.LogError($"[Overtake] Button '{FreeCoinsButtonName}' not found.");
                return;
            }

            var button = freeCoins.GetComponent<Button>();
            if (button == null)
            {
                Debug.LogError("[Overtake] Free Coins button component missing.");
                return;
            }

            MonoBehaviour mainUtility = null;
            foreach (var behaviour in Object.FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            {
                if (behaviour.GetType().Name == "MainUtility")
                {
                    mainUtility = behaviour;
                    break;
                }
            }

            var serializedButton = new SerializedObject(button);
            var calls = serializedButton.FindProperty("m_OnClick.m_PersistentCalls.m_Calls");
            calls.ClearArray();

            if (mainUtility != null)
            {
                AddVoidListener(calls, mainUtility, "Click_Sound");
            }

            AddVoidListener(calls, popup, nameof(ComingSoonPopup.Show));
            serializedButton.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
            Debug.Log("[Overtake] Free Coins button wired to Coming Soon popup.");
        }

        static void AddVoidListener(SerializedProperty calls, Object target, string methodName)
        {
            var index = calls.arraySize;
            calls.InsertArrayElementAtIndex(index);
            var call = calls.GetArrayElementAtIndex(index);
            call.FindPropertyRelative("m_Target").objectReferenceValue = target;
            call.FindPropertyRelative("m_TargetAssemblyTypeName").stringValue = target.GetType().AssemblyQualifiedName;
            call.FindPropertyRelative("m_MethodName").stringValue = methodName;
            call.FindPropertyRelative("m_Mode").enumValueIndex = 1;
            call.FindPropertyRelative("m_CallState").enumValueIndex = 2;
        }
    }
}
#endif
