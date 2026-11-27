using System.Collections;
using System.Collections.Generic;
using AdventureSample.Enemy;
using UnityEngine;
using UnityEngine.Rendering;

namespace AdventureSample.Enemy
{
    /// <summary>
    /// 看到 Player 时的动作
    /// </summary>
    public class EnemyBuffState : IEnemyState
    {
        private EnemyStateMachine _machine;
        private EnemyStateContext _ctx;
        private const int BaseLayer = 0;
        private const string EnemyBuffStateName = "OrcBoss_Buff";

        public EnemyBuffState(EnemyStateMachine machine)
        {
            _machine = machine;
            _ctx = _machine.Context;
        }
        public void OnEnter()
        {
            _ctx.EnemyController.Agent.isStopped = true;
            _ctx.Animator.SetTrigger(AnimatorParameters.Buff);
            
        }
        public void OnUpdate()
        {
            var animator = _ctx.Animator;
            var info = animator.GetCurrentAnimatorStateInfo(BaseLayer);
            if (!info.IsName(EnemyBuffStateName)) return;
            if(info.normalizedTime >= 0.99f)
            {
                _machine.ChangeState(_machine.Moving);
            }
            
            
        }
        public void OnExit()
        {
            _ctx.EnemyController.Agent.isStopped = false;
            
        }
    }
}
