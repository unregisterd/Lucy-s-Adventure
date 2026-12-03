using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public class EnemyStunnedState : IEnemyState
    {
        private EnemyStateMachine _machine;
        private EnemyStateContext _ctx;

        private const int BaseLayer = 0;
        private const string EnemyStunnedStateName = "OrcBoss_StunnedLoop";

        public EnemyStunnedState(EnemyStateMachine machine)
        {
            _machine = machine;
            _ctx = _machine.Context;
        }
        public void OnEnter()
        {
            _ctx.Animator.SetTrigger(AnimatorParameters.Stunned);
            _ctx.EnemyController.Agent.isStopped = true;
        }
        public void OnUpdate()
        {
            var animator = _ctx.Animator;
            var info = animator.GetCurrentAnimatorStateInfo(BaseLayer);
            if(!info.IsName(EnemyStunnedStateName)) return;
            if(info.normalizedTime >= 0.95)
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
