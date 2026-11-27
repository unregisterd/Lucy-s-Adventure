using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 敌人状态机的上下文类，只存储数据，不管具体的状态逻辑
/// </summary>
namespace AdventureSample.Enemy
{
    public class EnemyStateContext
    {
        public Animator Animator { get; private set; }
        public Transform Transform { get; private set; }
        public EnemyController EnemyController { get;}

        public EnemyStateContext(Animator Animator, Transform Transform, EnemyController EnemyController)
        {
            this.Animator = Animator;
            this.Transform = Transform;
            this.EnemyController = EnemyController;
        }
   
    }  
}
