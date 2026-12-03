using System.Collections;
using System.Collections.Generic;
using AdventureSample.Player;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Analytics;
using UnityEngine.UIElements;

namespace AdventureSample.Enemy
{
    // 移动状态：巡逻、追逐
    public enum MovingStates { PATROL, CHASE };
    public class EnemyController : MonoBehaviour
    {
        [Header("基础参数")]
        [SerializeField] private float originalBloodLevel = 10f;
        [Tooltip("视线范围")]
        [SerializeField] private float sightRadius = 8f; // 视线半径
        [Tooltip("距离目标到达时的最大距离")]
        [SerializeField] private float arriveThreshold = 0.5f; 
        [SerializeField] private LayerMask targetLayer;
        [Tooltip("巡逻总范围")]
        [SerializeField] private float patrolRadius = 12f;
        
        [Header("追逐参数")]
        [SerializeField, Min(0.05f)] private float chaseRepathInterval = 0.25f;
        [SerializeField, Min(0f)] private float chasePathDistance = 0.5f;
        
        private float _nextChaseRepathTime;
        private Vector3 _lastChaseDestination;
        private GameObject _lastPathTarget;
        
        private Vector3 _patrolCenter; // 初始位置
        private  GameObject _targetPlayer;
        private NavMeshAgent _agent;
        private NavMeshQueryFilter _filter;
        private float _damageCost;
        public float currentBloodLevel { get; private set; }

        public MovingStates movingState { get; private set; } // 当前敌人所处的状态，只读
        public NavMeshAgent Agent => _agent;
        public bool isArrived { get; private set; } // 敌人是否到达落脚点，只读

        private void Awake()
        {
            _agent = GetComponent<NavMeshAgent>();
            _filter =  new NavMeshQueryFilter
            {
                agentTypeID = _agent.agentTypeID,
                areaMask = _agent.areaMask
            };
            // 将敌人的初始状态设置为巡逻状态
            movingState = MovingStates.PATROL;
            _patrolCenter = transform.position;
            isArrived = false;
            currentBloodLevel = originalBloodLevel;
        }

        private void OnEnable()
        {
            EventManager<string>.StartListening(GameEvents.EnemyGetHit, OnEnemyGetHit);
            EventManager<float>.StartListening(GameEvents.EnemyGetHit, GetDamageCost);
        }

        private void OnDisable()
        {
            EventManager<string>.StopListening(GameEvents.EnemyGetHit, OnEnemyGetHit);
            EventManager<float>.StopListening(GameEvents.EnemyGetHit, GetDamageCost);
        }

        // 在这里执行受伤逻辑
        private void OnEnemyGetHit(string enemyName)
        {
            if(enemyName != gameObject.name) return;
            currentBloodLevel -= _damageCost;
            Debug.Log(currentBloodLevel);

            EventManager<string>.TriggerEvent(GameEvents.PlayEnemyGetHitAnim, enemyName);
        }

        public void OnDestroy() => Destroy(gameObject);
        

        private void GetDamageCost(float damageCost)
        {
            _damageCost = damageCost;
        }


        private void Update()
        {
            if(_agent == null || !_agent.hasPath || _agent.isStopped) return;
            if(movingState == MovingStates.PATROL && _agent.remainingDistance <= arriveThreshold)
            {
                isArrived = true;
            }
            // 如果找到了玩家
            if (FoundPlayer() && _targetPlayer != null)
            {
                // 设置当前敌人状态为追逐状态
                movingState = MovingStates.CHASE;
            }
            // 如果没有找到玩家
            else
            {
                // 设置当前敌人状态为巡逻状态
                movingState = MovingStates.PATROL;
            }
            
        }

        // 获取敌人初始血量
        public float GetOriginalBloodLevel() => originalBloodLevel;

        public void GetNewWayPoint()
        {
            if(_agent == null || !_agent.isOnNavMesh) return;
            if(_agent.isStopped) return;

            // 设置当前敌人状态为巡逻状态
            movingState = MovingStates.PATROL;
            isArrived = false;
            
            var path = new NavMeshPath();

            for(int i = 0; i < 16; i++)
            {
                Vector2 offset = Random.insideUnitCircle * patrolRadius;

                // 只在以初始点为圆心，patrolRadius 为半径的范围内进行巡逻
                Vector3 randomPoint = _patrolCenter + new Vector3(offset.x, 0f, offset.y);

                if(Vector3.Dot(transform.forward, randomPoint - transform.position) < 0f) continue;

                if(TrySetPath(randomPoint, path)) return;
            }
            // 将敌人拉回原点
            _agent.destination = _patrolCenter;
        }
        
        public bool FoundPlayer()
        {
            // 以当前位置为中心，sightRadius 为半径查找周围所有的碰撞体
            var colliders = Physics.OverlapSphere(transform.position, sightRadius, targetLayer);
            foreach(var target in colliders)
            {
                Vector3 directionToPlayer = target.bounds.center - transform.position;
                if (Vector3.Dot(transform.forward, directionToPlayer) < 0f)
                {
                    continue;
                }
                _targetPlayer = target.gameObject;
                // 获取玩家位置
                Vector3 playerPosition = _targetPlayer.transform.position;

                bool targetChanged = target.gameObject != _lastPathTarget;
                bool moveEnough = (playerPosition - _lastChaseDestination).sqrMagnitude >= chasePathDistance * chasePathDistance;

                // 如果玩家移动或者玩家移动了一定的距离且时间达到刷新时间，就更新目标点
                if(targetChanged || (Time.time >= _nextChaseRepathTime && moveEnough))
                {
                    var path = new NavMeshPath();
                    if(!TrySetPath(playerPosition, path)) continue;

                    _lastPathTarget = _targetPlayer;
                    _lastChaseDestination = playerPosition;
                    // 刷新下次追逐时间
                    _nextChaseRepathTime = Time.time + chaseRepathInterval;    
                }
                return true;                
            }
            _targetPlayer = null;
            return false;
        }

        private bool TrySetPath(Vector3 targetPosition, NavMeshPath path)
        {
            NavMeshHit hit;
            // 只在目标点附近找 NavMesh，避免吸附到障碍另一侧
            if(!NavMesh.SamplePosition(targetPosition, out hit, 1f, _filter)) return false;
            if (!_agent.CalculatePath(hit.position, path) || path.status != NavMeshPathStatus.PathComplete)
                return false;
            if(_agent.SetPath(path)) 
                return true;
            return false;
        }
        

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, sightRadius);
        }
    
    }  
}

