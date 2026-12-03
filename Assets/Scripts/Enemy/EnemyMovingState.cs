using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public class EnemyMovingState : IEnemyState
    {
        private EnemyStateMachine _machine;
        private EnemyStateContext _ctx;
        private Animator _animator;
        private EnemyController _controller;
        private bool _isBuffed = false;
       

        public EnemyMovingState(EnemyStateMachine machine)
        {
            _machine = machine;
            _ctx = machine.Context;
            _animator = _ctx.Animator;
            _controller = _ctx.EnemyController;
        }
        public void OnEnter()
        {
            _animator.SetBool(AnimatorParameters.Moving, true);

            // 订阅受击状态
            EventManager<string>.StartListening(GameEvents.PlayEnemyGetHitAnim, OnGetHit);

            // 巡逻状态，查找下一个目标点
            if(_controller.movingState == MovingStates.PATROL)
                _controller.GetNewWayPoint();

        }

        private void OnGetHit(string enemyName)
        {
            // if(_ctx.Transform.gameObject.name != enemyName) return;
            _machine.ChangeState(_machine.GetHit);
        }

        public void OnUpdate()
        {
            // 控制奔跑速度和转向，与 agent 同步
            var agent = _controller.Agent;
            // 速度的向量
            Vector3 localVelocity = _ctx.Transform.InverseTransformDirection(agent.velocity);

            float playback = agent.speed > 0.01 ? agent.velocity.magnitude / agent.speed : 0f;

            
            float x = agent.speed > 0.01f ? Mathf.Clamp(localVelocity.x / agent.speed, -1f, 1f) : 0f;
            float y = agent.speed > 0.01f ? Mathf.Clamp(localVelocity.z /agent.speed, -1f, 1f) : 0f;
            
            _animator.SetFloat(AnimatorParameters.RunPlayback, playback, 0.1f, Time.deltaTime);
            _animator.SetFloat(AnimatorParameters.MoveX, x, 0.1f, Time.deltaTime);
            _animator.SetFloat(AnimatorParameters.MoveY, y, 0.1f, Time.deltaTime);

            // 处于追逐状态且暂时未触发 buff 状态，触发buff动画
            if (!_isBuffed && _controller.movingState == MovingStates.CHASE)
            {
                _isBuffed = true;
                _machine.ChangeState(_machine.Buff);
            }

            // 如果处于巡逻状态且到达目标点，消除 buff 状态，触发 cast 动画
            if (_controller.movingState == MovingStates.PATROL && _controller.isArrived)
            {
                _isBuffed = false;
                _machine.ChangeState(_machine.Cast);
            }
            
        }

        public void OnExit()
        {
            EventManager<string>.StopListening(GameEvents.PlayEnemyGetHitAnim, OnGetHit);
            _animator.SetBool(AnimatorParameters.Moving, false);
        }
    
    }
    
}

