using UnityEngine;
using UnityEditor;

public class PrefabPainterWindow : EditorWindow
{
    private GameObject[] prefabs;
    private int selectedPrefabIndex = 0;
    private Transform parentObject;

    private GameObject lastInstance;

    [MenuItem("Tools/Prefab Painter")]
    public static void ShowWindow()
    {
        GetWindow<PrefabPainterWindow>("Prefab Painter");
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    private void OnGUI()
    {
        EditorGUILayout.LabelField("Prefab Painter Tool", EditorStyles.boldLabel);

        int size = Mathf.Max(0, EditorGUILayout.IntField("Size", prefabs != null ? prefabs.Length : 0));

        if (prefabs == null || prefabs.Length != size)
            System.Array.Resize(ref prefabs, size);

        for (int i = 0; i < size; i++)
        {
            prefabs[i] = (GameObject)EditorGUILayout.ObjectField(prefabs[i], typeof(GameObject), false);
        }

        selectedPrefabIndex = EditorGUILayout.Popup("Prefab Activo", selectedPrefabIndex, GetPrefabNames());

        EditorGUILayout.Space();

        parentObject = (Transform)EditorGUILayout.ObjectField(
            "Parent (Hierarchy)",
            parentObject,
            typeof(Transform),
            true
        );
    }

    private string[] GetPrefabNames()
    {
        if (prefabs == null) return new string[0];

        string[] names = new string[prefabs.Length];

        for (int i = 0; i < prefabs.Length; i++)
        {
            names[i] = prefabs[i] != null ? prefabs[i].name : "None";
        }

        return names;
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        Event e = Event.current;

        if (e.alt) return; // evita interferir con cámara

        Vector3 mouseWorldPos = GetMouseWorldPosition(e.mousePosition, sceneView.camera);

        if (e.type == EventType.MouseDown && e.button == 0)
        {
            PlacePrefab(mouseWorldPos);
            e.Use();
        }

        if (e.type == EventType.MouseDrag && lastInstance != null)
        {
            RotateLastInstance(mouseWorldPos);
            e.Use();
        }

        if (e.type == EventType.MouseUp)
        {
            lastInstance = null;
        }
    }

    
    private Vector3 GetMouseWorldPosition(Vector2 mousePosition, Camera cam)
    {
        Ray ray = HandleUtility.GUIPointToWorldRay(mousePosition);

        float distance = 10f; // profundidad fija

        return ray.GetPoint(distance);
    }

    private void PlacePrefab(Vector3 position)
    {
        if (prefabs == null || prefabs.Length == 0) return;

        GameObject prefab = prefabs[selectedPrefabIndex];
        if (prefab == null) return;

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);

        Undo.RegisterCreatedObjectUndo(instance, "Place Prefab");

        instance.transform.position = position;

        if (parentObject != null)
            instance.transform.SetParent(parentObject, true);

        lastInstance = instance;
    }

    private void RotateLastInstance(Vector3 targetPoint)
    {
        if (lastInstance == null) return;

        Vector3 direction = targetPoint - lastInstance.transform.position;
        direction.y = 0;

        if (direction.sqrMagnitude > 0.001f)
        {
            Undo.RecordObject(lastInstance.transform, "Rotate Prefab");
            lastInstance.transform.rotation = Quaternion.LookRotation(direction);
        }
    }
}