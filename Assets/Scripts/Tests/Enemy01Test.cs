using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Test
{
    /// <summary>
    /// 测试 Player 的视觉跟随效果
    /// </summary>
    public class Enemy01Test : MonoBehaviour
    {
        [SerializeField] private Transform targetTransform;
        [SerializeField] private float transitionSpeed = 2f;

        private Vector3 _targetPosition;
        private Vector3 _originalPositon;


        private void Awake()
        {
            _originalPositon = transform.position;
            
        }

        private void Update()
        {
            if(Vector3.Distance(transform.position, _targetPosition) <= 0.2f)
            {
                _targetPosition = _originalPositon;
            }
            if(Vector3.Distance(transform.position, _originalPositon) <= 0.2f)
            {
                _targetPosition = targetTransform.position;
            }

            transform.position = Vector3.MoveTowards(transform.position, _targetPosition, transitionSpeed * Time.deltaTime);
            
        }
    }

}
