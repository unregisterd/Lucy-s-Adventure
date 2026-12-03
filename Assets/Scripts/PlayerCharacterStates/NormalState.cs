using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AdventureSample.Player
{
    public class NormalState : ICharacterState
    {
        private readonly CharacterStateMachine _machine;
        private readonly CharacterStateContext _ctx;
        private float _idleTimer;
        private const float _sadIdleThreshold = 6f;
        private const float _lookFollowThreshold = 1.2f;

        public NormalState(CharacterStateMachine machine)
        {
            _machine = machine;
            _ctx = machine.Context;
        }



        public void OnEnter()
        {
            // 确保恢复初始动画
            _ctx.Animator.runtimeAnimatorController = _ctx.InitialAnimatorController;
            // 确保关闭所有动画层
            _ctx.Animator.SetBool("IsArmed", false);
            _ctx.Animator.SetBool("IsAiming", false);
            // 确保关闭武器显示
            _ctx.WeaponController.HideWeapon();
            // 确保关闭脊椎不压低
            _ctx.SpineAdjuster.SetDown(false, 0);

            // 订阅武器变化
            EventManager<string>.StartListening(GameEvents.WeaponArmedChanged, onWeaponArmed);
            
            _idleTimer = 0f;
            _ctx.LookAt.SetLooking(false);
        }

        public void OnUpdate()
        {
            bool isMoving = _ctx.Input.move.sqrMagnitude > 0.01f;
            bool isGrounded = _ctx.Controller.Grounded;
            
            if (!isMoving && isGrounded)
            {
                _idleTimer += Time.deltaTime;
                if(_idleTimer >= _lookFollowThreshold)
                {
                    _ctx.LookAt.SetLooking(true);
                }
                if (_idleTimer >= _sadIdleThreshold)
                {
                    _machine.ChangeState(_machine.SadIdle);
                }

            }
            else
            {
                _ctx.LookAt.SetLooking(false);
                _idleTimer = 0f;
            }
        }

        public void OnExit()
        {
            // 取消订阅
            EventManager<string>.StopListening(GameEvents.WeaponArmedChanged, onWeaponArmed);
        }

        private void onWeaponArmed(string weaponId)
        {
            if(weaponId == WeaponNames.Fist) return;
            if(weaponId == WeaponNames.Pistol)
            {
                _ctx.SpineAdjuster.SetDown(true, 5);
            }
            _ctx.Animator.runtimeAnimatorController = _ctx.WeaponController.OverrideController;
            _machine.ChangeState(_machine.Armed); 
        }
    }
}
