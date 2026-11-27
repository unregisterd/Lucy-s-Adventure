using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

namespace AdventureSample.Enemy
{
    public class EnemyStateDriver : MonoBehaviour
    {
        private EnemyStateContext _ctx;
        private EnemyStateMachine _machine;

        private void Awake() 
        {
            _ctx = new EnemyStateContext(
                GetComponent<Animator>(),
                GetComponent<Transform>(),
                GetComponent<EnemyController>()
            );

            _machine = new EnemyStateMachine(_ctx);
            
        }

        private void Start() => _machine.ChangeState(_machine.Idle);
        private void Update() => _machine.Tick();
    
    }

}
