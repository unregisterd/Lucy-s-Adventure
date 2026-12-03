using System;
using System.Collections;
using System.Collections.Generic;
using AdventureSample.Player;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public class EnemyStateMachine
    {
        public IEnemyState CurrentState { get; private set; }
        public IEnemyState PreviousState { get; private set; }
        public EnemyStateContext Context { get; private set; }

        // 敌人的所有状态如下
        public IEnemyState Idle { get; }
        public IEnemyState Moving { get; }
        public IEnemyState Buff { get; }
        public IEnemyState Cast { get; }
        public IEnemyState GetHit { get; }
        public IEnemyState Stunned { get; }
        public IEnemyState Death { get; }

        // 构建构造函数
        public EnemyStateMachine(EnemyStateContext Context)
        {
            this.Context = Context;

            Idle = new EnemyIdleState(this);
            Moving = new EnemyMovingState(this);
            Buff = new EnemyBuffState(this);
            Cast = new EnemyCastState(this);
            GetHit = new EnemyGetHitState(this);
            Stunned = new EnemyStunnedState(this);
            Death = new EnemyDeathState(this);
        }

        public void Tick() => CurrentState ?.OnUpdate();

        public void ChangeState(IEnemyState newState)
        {
            if(newState == null || newState == CurrentState) return;

            PreviousState = CurrentState;
            CurrentState?.OnExit();

            CurrentState = newState;
            CurrentState?.OnEnter();
        }
    
    }
}

