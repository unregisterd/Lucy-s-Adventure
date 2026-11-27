using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace AdventureSample.Enemy
{
    public class EnemyIdleState : IEnemyState
    {
        private EnemyStateMachine _machine;
        private EnemyStateContext _ctx;
        private float maxIdleTime = 2f;
        private float currentCountTime;

        public EnemyIdleState(EnemyStateMachine machine)
        {
            _machine = machine;
            _ctx = _machine.Context;
        }
        public void OnEnter()
        {
            currentCountTime = 0;
        }

        public void OnUpdate()
        {
            if (_ctx.EnemyController.FoundPlayer())
            {
                _machine.ChangeState(_machine.Buff);
            }

            currentCountTime += Time.deltaTime;
            if(currentCountTime >= maxIdleTime)
            {
                _machine.ChangeState(_machine.Moving);
            }
        }

        public void OnExit()
        {
            
        }

    
    }
}
