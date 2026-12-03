using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public class EnemyGetHitState : IEnemyState
    {
        private EnemyStateMachine _machine;
        private EnemyStateContext _ctx;
        private EnemyController _controller;

        private const int BaseLayer = 0;
        private const string EnemyGetHitStateName = "OrcBoss_GetHit";

        private float _currentBloodLevel;

        public EnemyGetHitState(EnemyStateMachine machine)
        {
            _machine = machine;
            _ctx = _machine.Context;
            _controller = _ctx.EnemyController;
        }
        public void OnEnter()
        {
            _ctx.Animator.SetTrigger(AnimatorParameters.GetHit);
            _controller.Agent.isStopped = true;
            // 获取 enemy 当前血量
            _currentBloodLevel = _controller.currentBloodLevel;
        }
        public void OnUpdate()
        {
            var animator = _ctx.Animator;
            var info = animator.GetCurrentAnimatorStateInfo(BaseLayer);
            if(!info.IsName(EnemyGetHitStateName)) return;
            
            if(info.normalizedTime >= 1f)
            {
                if(_currentBloodLevel <= 0) _machine.ChangeState(_machine.Death);
                else if(_currentBloodLevel == _controller.GetOriginalBloodLevel()/2) _machine.ChangeState(_machine.Stunned);
                else _machine.ChangeState(_machine.Moving);
            }
        }
        public void OnExit()
        {
            _controller.Agent.isStopped = false;
        }   
    
    }
}

