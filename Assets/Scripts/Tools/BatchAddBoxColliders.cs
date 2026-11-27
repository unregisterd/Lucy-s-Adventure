using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class BatchAddBoxColliders : MonoBehaviour
{
    [MenuItem("Tools/给选中物品批量添加 Box 碰撞体")]
    public static void AddBoxCollidersToSelected()
    {
        GameObject[] selectedObjects = Selection.gameObjects;

        int count = 0;
        foreach(GameObject obj in selectedObjects)
        {
            MeshRenderer[] renderers = obj.GetComponentsInChildren<MeshRenderer>();
            foreach(MeshRenderer renderer in renderers)
            {
                GameObject target = renderer.gameObject;
                if(target.GetComponent<Collider>() == null)
                {
                    target.AddComponent<BoxCollider>();
                    count++;
                }
            }
        }
        Debug.Log($"成功添加了 {count} 个碰撞体！");
    }
}
