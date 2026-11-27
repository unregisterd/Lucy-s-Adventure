using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class BatchRemoveBoxColliders : MonoBehaviour
{
    [MenuItem("Tools/给选中物体批量移除Box碰撞体")]
    public static void RemoveCollidersFromSelected()
    {
        // 获取当前选中的所有物体
        GameObject[] selectedObjects = Selection.gameObjects;

        if (selectedObjects.Length == 0)
        {
            Debug.LogWarning("请先在 Hierarchy 窗口中选中要移除碰撞体的物体！");
            return;
        }

        int count = 0;
        foreach (GameObject obj in selectedObjects)
        {
            // 获取选中物体及其所有子物体上的 BoxCollider（包括隐藏的）
            BoxCollider[] colliders = obj.GetComponentsInChildren<BoxCollider>(true);
            
            foreach (BoxCollider collider in colliders)
            {
                // 使用 DestroyImmediate 在编辑器模式下立即销毁
                // 并且在 Unity 编辑器中按 Ctrl+Z 是可以撤销的
                DestroyImmediate(collider, true);
                count++;
            }
        }
        
        Debug.Log($"成功移除了 {count} 个 BoxCollider！");
    }
}
