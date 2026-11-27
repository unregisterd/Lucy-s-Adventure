using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Analytics;
using UnityEngine.UIElements;

namespace AdventureSample.Enemy
{
    public class EnemyController : MonoBehaviour
    {
        [Header("基础参数")]
        [Tooltip("视线范围")]
        [SerializeField] private float sightRadius = 8f; // 视线半径
        [Tooltip("视线角度")]
        [SerializeField, Range(0f, 360f)] private float sightAngle = 120f;
        [SerializeField] private float arriveThreshold = 0.5f; 
        [SerializeField] private LayerMask targetLayer;

        [Tooltip("巡逻总范围")]
        [SerializeField] private float patrolRadius = 12f;
        
        private Vector3 _patrolCenter;
        private  GameObject targetPlayer;
        private NavMeshAgent _agent;
        public NavMeshAgent Agent => _agent;
        public bool isArrived; // 敌人是否到达落脚点
        private Vector3 _destinationPosition; // 随机落脚点的位置

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _agent.updateRotation = false;
            _patrolCenter = transform.position;
            isArrived = false;
        }


        private void Update()
        {
            if(_agent == null || !_agent.hasPath || _agent.isStopped) return;
            if(_agent.remainingDistance <= arriveThreshold)
            {
                isArrived = true;
            }
        }

        public void GetNewWayPoint()
        {
            if(_agent == null || !_agent.isOnNavMesh) return;
            if(_agent.isStopped) return;

            isArrived = false;
            var filter = new NavMeshQueryFilter
            {
                agentTypeID = _agent.agentTypeID,
                areaMask = _agent.areaMask
            };
            var path = new NavMeshPath();

            for(int i = 0; i < 16; i++)
            {
                Vector2 offset = Random.insideUnitCircle * patrolRadius;

                // 只在以初始点为圆心，patrolRadius 为半径的范围内进行巡逻
                Vector3 randomPoint = _patrolCenter + new Vector3(offset.x, 0f, offset.y);

                if(Vector3.Dot(transform.forward, randomPoint - transform.position) < 0f) continue;

                // 检测随机目标是否适合作为落脚点
                NavMeshHit hit; 

                // 只在候选点附近找 NavMesh，避免吸附到障碍另一侧
                if(!NavMesh.SamplePosition(randomPoint, out hit, 1f, filter)) continue;
                if (!_agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
                    continue;

                if (_agent.SetPath(path))
                {
                    _destinationPosition = hit.position;
                    return;
                }
            }
            // 将敌人拉回原点
            _agent.destination = _patrolCenter;

            // Debug.LogError("找不到合适落脚点!");
        }
        
        public bool FoundPlayer()
        {
            // 以当前位置为中心，sightRadius 为半径查找周围所有的碰撞体
            var colliders = Physics.OverlapSphere(transform.position, sightRadius, targetLayer);

            
            foreach(var target in colliders)
            {
                if (target.CompareTag("Player"))
                {
                    Vector3 directionToPlayer = target.bounds.center - transform.position;
                    if (Vector3.Dot(transform.forward, directionToPlayer) < 0f)
                        continue;
                    
                    targetPlayer = target.gameObject;
                    return true; 
                }
                
            }
            targetPlayer = null;
            return false;
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, sightRadius);
        }
    
    }  
}

