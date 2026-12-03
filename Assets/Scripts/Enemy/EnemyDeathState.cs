using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public class EnemyDeathState : IEnemyState
    {
        private EnemyStateMachine _machine;
        private EnemyStateContext _ctx;

        private const int BaseLayer = 0;
        private const string EnemyDeathStateName = "OrcBoss_Death";

        public EnemyDeathState(EnemyStateMachine machine)
        {
            _machine = machine;
            _ctx = _machine.Context;
        }
        public void OnEnter()
        {
            _ctx.Animator.SetTrigger(AnimatorParameters.Death);
            _ctx.EnemyController.Agent.isStopped = true;
        }
        public void OnUpdate()
        {
            var animator = _ctx.Animator;
            var info = animator.GetCurrentAnimatorStateInfo(BaseLayer);
            if(!info.IsName(EnemyDeathStateName)) return;
            if(info.normalizedTime >= 1)
            {
                _ctx.EnemyController.OnDestroy();
            }
        }
        public void OnExit()
        {
            
        }
        
    }
}
