using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Test
{
    // 悬浮的方块，当玩家靠近时也会靠近
    public class FloatAttachCube : MonoBehaviour
    {

        [Header("悬浮参数")]
        [SerializeField] private Vector3 floatOffset = new Vector3(0f, 0.2f, 0f);
        [SerializeField] private float floatSpeed = 0.1f;

        [Header("旋转参数")]
        [SerializeField] private Vector3 rotationDirection = new Vector3(0f, 1f, 0f);
        [SerializeField] private float rotationSpeed = 2f;

        [Header("检测参数")]
        [SerializeField] private LayerMask targetLayer;
        [SerializeField] private float detectRange = 2f;

        [Header("跟随参数")]
        [SerializeField] private float followDistance = 0.3f;
        [SerializeField] private float followSpeed = 0.16f;

        private Transform _followRootTransform;
        private Vector3 _originalPosition;

        private bool _isFollowing;

        private void Awake()
        {
            _isFollowing = false;
            _originalPosition = transform.position;
        }

        private void Update()
        {
            SearchPlayer();
            float wave = Mathf.Sin(Time.time * floatSpeed);
            Vector3 targetPosition;

            if (_isFollowing)
            {
                // 下面执行发现玩家的逻辑
                
                // 保持在玩家周围 followDistance 的位置
                Vector3 awayFromPlayer = transform.position - _followRootTransform.position;
                awayFromPlayer.y = 0f;

                // 朝向与玩家相反的方向
                if (awayFromPlayer.sqrMagnitude < 0.001f)
                awayFromPlayer = -_followRootTransform.forward;

                Vector3 followPosition = _followRootTransform.position + awayFromPlayer.normalized * followDistance;
                targetPosition = followPosition + Vector3.up * (floatOffset.y * wave);
                
            }
            else
            {
                // transform.position = _originalPosition + floatOffset * wave;
                targetPosition = _originalPosition + floatOffset * wave;
            }
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, followSpeed * Time.deltaTime);
            transform.Rotate(rotationDirection * rotationSpeed * Time.deltaTime);
        }

        private void SearchPlayer()
        {
            var colliders = Physics.OverlapSphere(transform.position, detectRange, targetLayer);
            foreach(var target in colliders)
            {
                _followRootTransform = target.gameObject.transform.Find("FollowRoot");
                _isFollowing = true;
                return;
            }    
            _isFollowing = false;
        }

        
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectRange);
        }     
    }
}

