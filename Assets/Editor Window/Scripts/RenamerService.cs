using UnityEngine;
using UnityEditor;

public class RenamerService
{
    public static void RenameSelectedObjects(GameObject[] objects, string baseName, int startIndex, string seperator)
    {
        int index = startIndex;
        foreach (var obj in objects)
        {
            Undo.RecordObject(obj, "Rename Object");

            string newName = baseName + seperator + index;
            obj.name = newName;

            index++;
        }

    }
}
