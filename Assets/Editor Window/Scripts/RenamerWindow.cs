using UnityEngine;
using UnityEditor;


public class RenamerWindow : EditorWindow

{
    string baseName = "Object";
    int startIndex = 0;
    string separator = "_";
    [MenuItem("Tools/Object Renamer")]

    public static void ShowWindow()
    {
        GetWindow<RenamerWindow>("Object Renamer");

    }

    private void OnGUI()
    {
        DrawInputs();
        DrawRenameButton();

    }

    void DrawInputs()
    {
        baseName = EditorGUILayout.TextField("Base Name", baseName);
        startIndex = EditorGUILayout.IntField("Start Index", startIndex);
        separator = EditorGUILayout.TextField("Separator", separator);
    }

    void DrawRenameButton()
    {
        if (GUILayout.Button("Rename Selected Objects"))
        {
            RenameSelected();
        }
    }
    private void RenameSelected()
    {
        var selectedObjects = Selection.gameObjects;

        if (selectedObjects.Length == 0)
        {
            Debug.LogWarning("No objects selected.");
            return;
        }

        RenamerService.RenameSelectedObjects(selectedObjects, baseName, startIndex, separator);
    }
}
