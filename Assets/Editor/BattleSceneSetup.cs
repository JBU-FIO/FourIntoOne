using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using FourIntoOne.Battle;
using FourIntoOne.Managers;

namespace FourIntoOne.EditorTools
{
    /// <summary>
    /// SampleScene에 매니저 오브젝트/스폰 포인트와 BattleUnit 프리팹을 한 번에 세팅하는 도구.
    /// 이미 세팅된 항목은 건너뛰므로 여러 번 실행해도 안전하다(idempotent).
    /// </summary>
    public static class BattleSceneSetup
    {
        private const string ScenePath = "Assets/Scenes/SampleScene.unity";
        private const string PrefabPath = "Assets/Prefabs/BattleUnit.prefab";
        private const string InputActionsPath = "Assets/InputSystem_Actions.inputactions";

        [MenuItem("FourIntoOne/Setup/Create Battle Scene Managers")]
        public static void Run()
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            CreateBattleUnitPrefab();
            SetupManagers();

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);

            Debug.Log("[BattleSceneSetup] 완료: Managers / BattleField / BattleUnit 프리팹이 세팅되었습니다.");
        }

        private static void CreateBattleUnitPrefab()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Prefabs"))
                AssetDatabase.CreateFolder("Assets", "Prefabs");

            if (AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath) != null) return;

            var root = new GameObject("BattleUnit");
            root.AddComponent<BattleUnit>();

            var visual = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            visual.name = "Visual";
            visual.transform.SetParent(root.transform);
            visual.transform.localPosition = Vector3.zero;

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Object.DestroyImmediate(root);
        }

        private static void SetupManagers()
        {
            var root = GameObject.Find("Managers") ?? new GameObject("Managers");

            var unitManager = GetOrCreateManager<UnitManager>(root.transform);
            var battleManager = GetOrCreateManager<BattleManager>(root.transform);
            GetOrCreateManager<TurnManager>(root.transform);
            GetOrCreateManager<UIManager>(root.transform);
            GetOrCreateManager<SoundManager>(root.transform);
            var inputManager = GetOrCreateManager<InputManager>(root.transform);
            GetOrCreateManager<GameManager>(root.transform);

            var unitPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath).GetComponent<BattleUnit>();
            SetObjectField(unitManager, "unitPrefab", unitPrefab);

            var inputAsset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(InputActionsPath);
            SetObjectField(inputManager, "inputActions", inputAsset);

            var battleField = GameObject.Find("BattleField") ?? new GameObject("BattleField");
            var partySpawns = CreateSpawnPoints(battleField.transform, "PartySpawnPoints", 4, new Vector3(-3f, 0f, -3f), Vector3.right * 2f);
            var enemySpawns = CreateSpawnPoints(battleField.transform, "EnemySpawnPoints", 4, new Vector3(-3f, 0f, 3f), Vector3.right * 2f);

            SetTransformListField(battleManager, "partySpawnPoints", partySpawns);
            SetTransformListField(battleManager, "enemySpawnPoints", enemySpawns);
        }

        private static T GetOrCreateManager<T>(Transform parent) where T : MonoBehaviour
        {
            var existing = Object.FindAnyObjectByType<T>();
            if (existing != null) return existing;

            var go = new GameObject(typeof(T).Name);
            go.transform.SetParent(parent);
            return go.AddComponent<T>();
        }

        private static Transform[] CreateSpawnPoints(Transform parent, string groupName, int count, Vector3 origin, Vector3 step)
        {
            var groupTransform = parent.Find(groupName);
            if (groupTransform == null)
            {
                var go = new GameObject(groupName);
                go.transform.SetParent(parent);
                groupTransform = go.transform;
            }

            var points = new Transform[count];
            for (int i = 0; i < count; i++)
            {
                var point = groupTransform.Find($"Point_{i}");
                if (point == null)
                {
                    var go = new GameObject($"Point_{i}");
                    go.transform.SetParent(groupTransform);
                    go.transform.position = origin + step * i;
                    point = go.transform;
                }

                points[i] = point;
            }

            return points;
        }

        private static void SetObjectField(Object target, string fieldName, Object value)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop == null)
            {
                Debug.LogError($"[BattleSceneSetup] {target.GetType().Name}에 필드 '{fieldName}'를 찾지 못했습니다.");
                return;
            }

            prop.objectReferenceValue = value;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void SetTransformListField(Object target, string fieldName, Transform[] values)
        {
            var so = new SerializedObject(target);
            var prop = so.FindProperty(fieldName);
            if (prop == null)
            {
                Debug.LogError($"[BattleSceneSetup] {target.GetType().Name}에 필드 '{fieldName}'를 찾지 못했습니다.");
                return;
            }

            prop.ClearArray();
            for (int i = 0; i < values.Length; i++)
            {
                prop.InsertArrayElementAtIndex(i);
                prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
            }

            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
