using UnityEngine;
using UnityEditor;

public class AddMeshColliders
{
    [UnityEditor.MenuItem("Tools/Add Mesh Colliders To Selected")]
    static void Add()
    {
        int count = 0;
        foreach (var go in UnityEditor.Selection.gameObjects)
        {
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
            {
                if (mf.sharedMesh == null) continue;
                if (mf.GetComponent<Collider>() != null) continue;
                var col = UnityEditor.Undo.AddComponent<MeshCollider>(mf.gameObject);
                col.sharedMesh = mf.sharedMesh;
                count++;
            }
        }
        Debug.Log("Added " + count + " mesh colliders");
    }
}