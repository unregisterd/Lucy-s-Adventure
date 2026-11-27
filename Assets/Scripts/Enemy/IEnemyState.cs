using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public interface IEnemyState
    {
        void OnEnter();
        void OnUpdate();
        void OnExit();
    
    }
}
