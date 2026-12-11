using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Test
{
    /// <summary>
    /// 相对玩家静止的方块
    /// </summary>
    public class FloatStaticCube : MonoBehaviour
    {
        [SerializeField] private Transform playerFollowPosition;
        
        [SerializeField] private Quaternion offsetQuaternion; // 相对玩家位置的角度
        [SerializeField] private float moveSpeed = 1f;
    
        private float _distanceToPlayer;

        private void Start()
        {
            // 保存初始距离
            _distanceToPlayer = Vector3.Distance(transform.position, playerFollowPosition.position);
            
        }
        private void Update()
        {
            // 每帧计算方块相对于玩家的方向
            Vector3 initialOffset = playerFollowPosition.forward.normalized * _distanceToPlayer;
            
            Vector3 target = playerFollowPosition.position + offsetQuaternion * initialOffset;
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
        }
    
    }
}

