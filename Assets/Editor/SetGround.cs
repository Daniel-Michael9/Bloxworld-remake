using UnityEngine;

public class SetTagOnChildren
{
    [UnityEditor.MenuItem("Tools/Set Tag On Selected And Children")]
    static void SetTag()
    {
        string tagName = "Ground";   // change this to your tag
        int count = 0;

        foreach (var go in UnityEditor.Selection.gameObjects)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true))
            {
                UnityEditor.Undo.RecordObject(t.gameObject, "Set Tag");
                t.gameObject.tag = tagName;
                count++;
            }
        }
        Debug.Log("Tagged " + count + " objects as " + tagName);
    }
}