using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// WeaponDefinition.cs —— 枪械的配置，继承自 ItemDefinition.cs
[CreateAssetMenu(menuName = "AdventureSample/Weapon Definition", fileName = "Weapon_")]
public class WeaponDefinition : ItemDefinition
{
    [Tooltip("生成的枪械 Prefab")]
    public GameObject weaponPrefab;
    
    [Header("子弹参数")]
    public string bulletsId = "bullets"; // 子弹的 Id
    [Tooltip("一次发射多少子弹")]
    public int bulletsShootOnce = 1;
    [Tooltip("弹匣容量")]
    public int bulletsMag = 10;

    [Header("射击参数")]
    public float shootRange = 100;
    [Tooltip("时间间隔")]
    public float fireRate = 1f;
    [Tooltip("枪口火光效果持续时间")]
    public float flashTime = 0.4f;

    [Header("动作配置")]
    public AnimatorOverrideController animatorOverride;

    [Header("射击反馈")]
    public float impulsePower = 0.35f;
    public float impulseDuration = 0.4f;

    [Header("伤害")]
    public float damageCost = 3f;

}
