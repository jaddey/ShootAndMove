using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(Enemy))]
public class EnemyEditor : Editor
{
    private SerializedProperty _waypoints;

    private void OnEnable()
    {
        _waypoints = serializedObject.FindProperty("_patrolWaypoints");
    }

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        serializedObject.Update();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Patrol Route Tools", EditorStyles.boldLabel);

        if (GUILayout.Button("Add Waypoint at Enemy"))
            AddWaypoint();

        using (new EditorGUI.DisabledScope(Selection.activeGameObject == null ||
                                           Selection.activeGameObject.GetComponent<Waypoint>() == null))
        {
            if (GUILayout.Button("Add Selected Waypoint to Route"))
                AddSelectedWaypoint();
        }

        using (new EditorGUI.DisabledScope(_waypoints.arraySize == 0))
        {
            if (GUILayout.Button("Remove Last Waypoint"))
            {
                _waypoints.DeleteArrayElementAtIndex(_waypoints.arraySize - 1);
                serializedObject.ApplyModifiedProperties();
            }
        }

        EditorGUILayout.HelpBox(
            "Select the enemy to see its patrol route and vision sector in the Scene view. " +
            "Waypoint handles can be moved directly in the scene.",
            MessageType.Info
        );

        serializedObject.ApplyModifiedProperties();
    }

    private void AddWaypoint()
    {
        Enemy enemy = (Enemy)target;
        GameObject waypointObject = new GameObject($"Waypoint {_waypoints.arraySize + 1}");
        Undo.RegisterCreatedObjectUndo(waypointObject, "Create Patrol Waypoint");
        waypointObject.transform.position = enemy.transform.position +
                                            enemy.transform.right * Mathf.Max(1f, enemy.PatrolSpeed);
        Waypoint waypoint = waypointObject.AddComponent<Waypoint>();

        serializedObject.Update();
        int index = _waypoints.arraySize;
        _waypoints.InsertArrayElementAtIndex(index);
        _waypoints.GetArrayElementAtIndex(index).objectReferenceValue = waypoint;
        serializedObject.ApplyModifiedProperties();

        Selection.activeGameObject = waypointObject;
        EditorUtility.SetDirty(enemy);
    }

    private void AddSelectedWaypoint()
    {
        Waypoint waypoint = Selection.activeGameObject.GetComponent<Waypoint>();
        if (waypoint == null)
            return;

        serializedObject.Update();
        for (int i = 0; i < _waypoints.arraySize; i++)
        {
            if (_waypoints.GetArrayElementAtIndex(i).objectReferenceValue == waypoint)
                return;
        }

        int index = _waypoints.arraySize;
        _waypoints.InsertArrayElementAtIndex(index);
        _waypoints.GetArrayElementAtIndex(index).objectReferenceValue = waypoint;
        serializedObject.ApplyModifiedProperties();
        EditorUtility.SetDirty(target);
    }

    private void OnSceneGUI()
    {
        Enemy enemy = (Enemy)target;
        serializedObject.Update();

        Handles.color = Color.yellow;
        Vector3 origin = enemy.transform.position;
        Vector3 forward = enemy.transform.right;
        Vector3 left = Quaternion.Euler(0f, 0f, -enemy.DetectionAngle * 0.5f) * forward;
        Vector3 right = Quaternion.Euler(0f, 0f, enemy.DetectionAngle * 0.5f) * forward;

        Handles.DrawWireArc(origin, Vector3.forward, left, enemy.DetectionAngle, enemy.DetectionRadius);
        Handles.DrawLine(origin, origin + left * enemy.DetectionRadius);
        Handles.DrawLine(origin, origin + right * enemy.DetectionRadius);
        Handles.Label(origin + Vector3.up * 0.35f, $"Vision: {enemy.DetectionRadius:0.0} / {enemy.DetectionAngle:0}°");

        Handles.color = Color.cyan;
        for (int i = 0; i < _waypoints.arraySize; i++)
        {
            SerializedProperty element = _waypoints.GetArrayElementAtIndex(i);
            Waypoint waypoint = element.objectReferenceValue as Waypoint;
            if (waypoint == null)
                continue;

            Handles.Label(waypoint.transform.position + Vector3.up * 0.25f, $"WP {i + 1}");
            EditorGUI.BeginChangeCheck();
            Vector3 newPosition = Handles.PositionHandle(waypoint.transform.position, waypoint.transform.rotation);
            if (EditorGUI.EndChangeCheck())
            {
                Undo.RecordObject(waypoint.transform, "Move Patrol Waypoint");
                waypoint.transform.position = newPosition;
                EditorUtility.SetDirty(waypoint.transform);
            }

            if (i + 1 < _waypoints.arraySize)
            {
                Waypoint next = _waypoints.GetArrayElementAtIndex(i + 1).objectReferenceValue as Waypoint;
                if (next != null)
                    Handles.DrawLine(waypoint.transform.position, next.transform.position);
            }
        }

        if (_waypoints.arraySize > 1)
        {
            Waypoint first = _waypoints.GetArrayElementAtIndex(0).objectReferenceValue as Waypoint;
            Waypoint last = _waypoints.GetArrayElementAtIndex(_waypoints.arraySize - 1).objectReferenceValue as Waypoint;
            if (first != null && last != null)
                Handles.DrawDottedLine(last.transform.position, first.transform.position, 4f);
        }

        serializedObject.ApplyModifiedProperties();
    }
}
