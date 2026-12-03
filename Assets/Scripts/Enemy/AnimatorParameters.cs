using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AdventureSample.Enemy
{
    public static class AnimatorParameters 
    {
        public const string Run = "RunForward";
        public const string RunPlayback = "RunPlayback";
        public const string Moving = "IsMoving";
        public const string MoveX = "MoveX";
        public const string MoveY = "MoveY";
        public const string Buff = "SeenPlayer"; 
        public const string Attacking = "IsAttacking"; // 是否处于攻击状态
        public const string AttackOne = "Attack01"; // 一段攻击
        public const string AttackTwo = "Attack02"; // 二段攻击
        public const string GetHit = "GetHit"; // 受伤
        public const string Stunned = "Stunned"; // 眩晕
        public const string ArrivedCast = "Arrived"; // 到达目标点
        public const string Death = "Dead";

    
    }
    
}

