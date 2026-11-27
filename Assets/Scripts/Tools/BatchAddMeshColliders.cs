using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class BatchAddMeshColliders : MonoBehaviour
{
    [MenuItem("Tools/给选中物品批量添加 Mesh 碰撞体")]
    public static void AddMeshCollidersToSelected()
    {
        GameObject[] selectedObjects = Selection.gameObjects;

        int count = 0;
        foreach(GameObject obj in selectedObjects)
        {
            MeshRenderer[] renderers = obj.GetComponentsInChildren<MeshRenderer>();
            foreach(MeshRenderer renderer in renderers)
            {
                GameObject target = renderer.gameObject;
                if(target.GetComponent<Collider>() == null || target.GetComponent<BoxCollider>() != null)
                {
                    target.AddComponent<MeshCollider>();
                    count++;
                }
            }
        }
        Debug.Log($"成功添加了 {count} 个碰撞体！");
    }
    
}
