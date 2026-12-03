using UnityEngine;
using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.PlayerLoop;
using UnityEngine.InputSystem.LowLevel;

namespace AdventureSample.Player
{
    public class WeaponController : MonoBehaviour
    {
        /// <summary>
        /// 动画控制器
        /// </summary>
        private AnimatorOverrideController _overrideController;
        public AnimatorOverrideController OverrideController => _overrideController;

        /// <summary>
        /// 武器设置
        /// </summary>
        [Tooltip("WeaponSocket")]
        [SerializeField] private Transform weaponSocket;
        public string currentWeaponId { get; private set; } // 当前所使用的武器 Id
        private GameObject _weaponPrefab;
        private GameObject _currentWeapon;
        private Transform _muzzlePoint;

        /// <summary>
        /// 武器缓存
        /// </summary>
        private readonly Dictionary<string, GameObject> _weaponInstances = new Dictionary<string, GameObject>();

        [Header("生成并移动视觉弹道")]
        [SerializeField] GameObject bulletTrail; // 子弹的轨迹
        [SerializeField] GameObject muzzleFlashPrefab; // 枪口火光效果
        [SerializeField] private float tracerSpeed = 120f; // 轨迹速度
        private float _flashTime; // 火光时间
        public string currentBulletsId { get; private set; } // 当前武器所使用的子弹Id
        public int bulletsMag { get; private set; } // 当前武器的弹匣容量
        public int bulletsLeft { get; private set; } = 0; // 剩余子弹数
        
        public int currentBulletsNumber { get; private set; } = 0; // 当前子弹数量
        private int _bulletsShootOnce;

        /// <summary> 用字典保存弹匣中的子弹数量 </summary>
        private readonly Dictionary<string, int> _ammoInMagazines = new Dictionary<string, int>();
        
        /// <summary>
        /// 射击参数
        /// </summary>
        [SerializeField] private LayerMask shootLayer;
        private float _shootRange;
        private float _fireRate; 
        public float _damageCost;

        [Header("射击反馈")]
        [SerializeField] private CinemachineImpulseSource _impulse;
        private float _impulsePower; // 相机的冲量强度
        private float _impulseDuration; // 反馈的持续时间

        [Tooltip("物品信息总表")]
        [SerializeField] private ItemDatabase itemDatabase;

        private Camera _camera;
        private float _nextFireTime = 0f; // 下一次开火时间
        private bool _canShoot = true; // 是否可以开火

        
        private void OnEnable()
        {
            EventManager<string>.StartListening(GameEvents.WeaponArmedChanged, OnWeaponArmed);
        }

        private void OnDisable()
        {
            EventManager<string>.StopListening(GameEvents.WeaponArmedChanged, OnWeaponArmed);
        }

        private void OnWeaponArmed(string weaponId)
        {
            // 查找背包，看看有没有这个武器
            if(!ItemInventory.Instance.Has(weaponId))
            {
                return;
            }

            // 切换武器时保存之前的武器弹匣
            if (!string.IsNullOrEmpty(currentBulletsId))
            {
                _ammoInMagazines[currentWeaponId] = currentBulletsNumber;
            }

            // 查总表，获取关键信息参数
            var def = itemDatabase.FindWeapon(weaponId);
            if(def == null)
            {
                Debug.LogError($"找不到武器定义：{weaponId}", this);
                return;
            }

            // 切换武器时确保隐藏之前的武器
            if(_currentWeapon != null)
            {
                HideWeapon();
            }

            _weaponPrefab = def.weaponPrefab;
            
            currentWeaponId = weaponId;

            if(!_weaponInstances.TryGetValue(currentWeaponId, out _currentWeapon))
            {
                _currentWeapon = Instantiate(_weaponPrefab, weaponSocket, false);
                _weaponInstances.Add(currentWeaponId, _currentWeapon);
            }

            _muzzlePoint = _currentWeapon.transform.Find("MuzzlePoint");
            ShowWeapon();

            // 更新弹匣数量
            currentBulletsNumber = _ammoInMagazines.ContainsKey(currentWeaponId) ? _ammoInMagazines[currentWeaponId] : 0;

            EventManager<int>.TriggerEvent(GameEvents.AmmoChanged, currentBulletsNumber);
            

            currentBulletsId = def.bulletsId;
            bulletsMag = def.bulletsMag;
            _shootRange = def.shootRange;
            _fireRate = def.fireRate;
            this._damageCost = def.damageCost;
            EventManager<float>.TriggerEvent(GameEvents.EnemyGetHit, _damageCost);
            _impulsePower = def.impulsePower;
            _impulseDuration = def.impulseDuration;
            _overrideController = def.animatorOverride;
            _bulletsShootOnce = def.bulletsShootOnce;
            _flashTime = def.flashTime;


            if (ItemInventory.Instance.Has(currentBulletsId))
            {
                bulletsLeft = ItemInventory.Instance.GetCount(currentBulletsId);
            }
                
        }

        private void Awake()
        {
            _camera = Camera.main;
        }

        private void Update()
        {
            _nextFireTime += Time.deltaTime;
            if (_nextFireTime >= _fireRate) _canShoot = true;

            UpdataLeftBullets();
        }

        // 更新剩余和现有子弹
        public void UpdataLeftBullets()
        {
            // 实时检查背包中剩余的子弹数量
            bulletsLeft = ItemInventory.Instance.Has(currentBulletsId) 
                ? ItemInventory.Instance.GetCount(currentBulletsId) : 0;
        }
    
        
        public void Shoot()
        {
            if (_camera == null || !_canShoot) return;
            
            if(currentBulletsNumber <= 0)
            {
                Debug.Log("<color=yellow>[开火]</color> 没子弹了");
                return;
            }

            currentBulletsNumber -= _bulletsShootOnce; // 减去一发射出的子弹数
            _nextFireTime = 0f;
            _canShoot = false;

            // 武器状态改变(子弹)
            EventManager<int>.TriggerEvent(GameEvents.AmmoChanged, currentBulletsNumber); // 触发开火事件

            _impulse.m_ImpulseDefinition.m_ImpulseDuration = _impulseDuration;
            _impulse?.GenerateImpulse(_impulsePower);
            
            
            // 相机中心射线：决定「我想打哪」
            Ray ray = _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            Vector3 aimPoint = ray.origin + ray.direction * _shootRange;
            Collider aimCollider = null;

            if (Physics.Raycast(ray, out RaycastHit aimHit, _shootRange, shootLayer,
                                QueryTriggerInteraction.Ignore))
            {
                aimPoint = aimHit.point;
                aimCollider = aimHit.collider;
            }
            if(aimCollider != null)
            {
                Debug.Log($"<color = red>[开火]</color> 击中了：{aimCollider.gameObject.name}");
                // 下面处理伤害等命中逻辑
                EventManager<string>.TriggerEvent(GameEvents.EnemyGetHit, aimCollider.gameObject.name);
                
            }
            else Debug.Log("[开火] 打空了");

            
            Vector3 muzzle = _muzzlePoint.position;
            Vector3 direction = (aimPoint - muzzle).normalized;

            // 从 muzzle 发射粒子/视觉弹道，朝 direction

            // 粒子效果：取特效火光用对象池生成
            GameObject flash = PoolManager.Instance.Get(muzzleFlashPrefab, _muzzlePoint.position, _muzzlePoint.rotation);
            StartCoroutine(MoveFlash(flash.transform));

            // 弹道效果：白色轨迹
            if(bulletTrail != null && direction.sqrMagnitude > 0.0001f)
            {
                GameObject tracer = PoolManager.Instance.Get(bulletTrail, muzzle, Quaternion.LookRotation(direction));
                StartCoroutine(MoveTracer(tracer.transform, aimPoint));
            }
            
        }

        private IEnumerator MoveFlash(Transform flash)
        {
            // 持续更新 muzzlePoint 的位置，确保火光跟随武器移动
            float countTime = 0f;

            while((countTime += Time.deltaTime) <= _flashTime)
            {
                _muzzlePoint = _currentWeapon.transform.Find("MuzzlePoint");
                flash.position = _muzzlePoint.position;
                yield return null;
            }
            if(flash != null)
                PoolManager.Instance.Release(flash.gameObject);
        }

        private IEnumerator MoveTracer(Transform tracer, Vector3 target)
        {
            while(tracer != null && (target - tracer.position).sqrMagnitude > 0.0025f)
            {
                tracer.position = Vector3.MoveTowards(tracer.position, target, tracerSpeed * Time.deltaTime);
                yield return null;
            }
            // 归还弹道特效
            if(tracer != null)
                PoolManager.Instance.Release(tracer.gameObject); 
        }
       

        public void ReloadBullets()
        {
            if(!canReload()) return;
            int bulletsCanReload = 0;
            if (bulletsLeft >= bulletsMag - currentBulletsNumber)
            {
                bulletsCanReload = bulletsMag - currentBulletsNumber; // 装满弹匣
            }
            else
            {
                bulletsCanReload = bulletsLeft; // 未装满弹匣
            }
            bulletsLeft -= bulletsCanReload;
            ItemInventory.Instance.Remove(currentBulletsId, bulletsCanReload); // 更新背包
            currentBulletsNumber += bulletsCanReload;

            // 更新背包
            ItemInventory.Instance.Remove(currentBulletsId, bulletsCanReload);
            
            // 武器状态改变（子弹数量改变
            EventManager<int>.TriggerEvent(GameEvents.AmmoChanged, currentBulletsNumber);
        }

        // 判断是否可以装弹，背包子弹数大于 0 并且当前弹匣子弹数量小于弹匣容量时返回true
        public bool canReload() => bulletsLeft > 0 && currentBulletsNumber < bulletsMag;
        
        public void ShowWeapon()
        {
            if (_currentWeapon != null) _currentWeapon.SetActive(true);
        }

        public void HideWeapon()
        {
            if (_currentWeapon != null) _currentWeapon.SetActive(false);
        }
    }
}