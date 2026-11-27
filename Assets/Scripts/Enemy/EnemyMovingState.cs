using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public class EnemyMovingState : IEnemyState
    {
        private EnemyStateMachine _machine;
        private EnemyStateContext _ctx;
        private bool _isBuffed = false;
       

        public EnemyMovingState(EnemyStateMachine machine)
        {
            _machine = machine;
            _ctx = machine.Context;
        }
        public void OnEnter()
        {
            _ctx.Animator.SetBool(AnimatorParameters.Moving, true);
            _ctx.EnemyController.GetNewWayPoint();

        }

        public void OnUpdate()
        {
            // 控制奔跑速度和转向，与 agent 同步
            var agent = _ctx.EnemyController.Agent;
            // 速度的向量
            Vector3 localVelocity = _ctx.Transform.InverseTransformDirection(agent.velocity);

            float playback = agent.speed > 0.01 ? agent.velocity.magnitude / agent.speed : 0f;

            
            float x = agent.speed > 0.01f ? Mathf.Clamp(localVelocity.x / agent.speed, -1f, 1f) : 0f;
            float y = agent.speed > 0.01f ? Mathf.Clamp(localVelocity.z /agent.speed, -1f, 1f) : 0f;
            
            _ctx.Animator.SetFloat(AnimatorParameters.RunPlayback, playback, 0.1f, Time.deltaTime);
            _ctx.Animator.SetFloat(AnimatorParameters.MoveX, x, 0.1f, Time.deltaTime);
            _ctx.Animator.SetFloat(AnimatorParameters.MoveY, y, 0.1f, Time.deltaTime);

            // 移动过程中发现玩家————只触发一次
            if (!_isBuffed && _ctx.EnemyController.FoundPlayer())
            {
                _isBuffed = true;
                _machine.ChangeState(_machine.Buff);
            }

            if (_ctx.EnemyController.isArrived)
            {
                _machine.ChangeState(_machine.Cast);
            }
            
        }

        public void OnExit()
        {
            _ctx.Animator.SetBool(AnimatorParameters.Moving, false);
            
        }
    
    }
    
}

