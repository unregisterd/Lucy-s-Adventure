using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public class EnemyCastState : IEnemyState
    {
        private EnemyStateMachine _machine;
        private EnemyStateContext _ctx;
        private const int BaseLayer = 0;
        private const string EnemyCastStateName = "OrcBoss_CastLoop";
        public EnemyCastState(EnemyStateMachine machine)
        {
            _machine = machine;
            _ctx = _machine.Context;
        }
        public void OnEnter()
        {
            _ctx.EnemyController.Agent.isStopped = true;
            _ctx.Animator.SetTrigger(AnimatorParameters.ArrivedCast);
            EventManager<string>.StartListening(GameEvents.PlayEnemyGetHitAnim, OnGetHit);
            
        }

        private void OnGetHit(string enemyName)
        {
            // if(_ctx.Transform.gameObject.name != enemyName) return;
            _machine.ChangeState(_machine.GetHit);
        }
        
        public void OnUpdate()
        {
            var animator = _ctx.Animator;
            var info = animator.GetCurrentAnimatorStateInfo(BaseLayer);
            if(!info.IsName(EnemyCastStateName)) return;
            if(info.normalizedTime >= 2f)
            {
                _machine.ChangeState(_machine.Moving);
            }
            
        }
        public void OnExit()
        {
            EventManager<string>.StopListening(GameEvents.PlayEnemyGetHitAnim, OnGetHit);
            _ctx.EnemyController.Agent.isStopped = false;
        }
    
    }

}
