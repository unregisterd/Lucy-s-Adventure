using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace AdventureSample.Player
{
    public class ArmedState : ICharacterState
    {
        private CharacterStateMachine _machine;
        private CharacterStateContext _ctx;

        public ArmedState(CharacterStateMachine machine) 
        { 
            _machine = machine; 
            _ctx = _machine.Context;
        }



        public void OnEnter()
        {
            _ctx.Animator.SetBool("IsArmed", true);
            _ctx.Animator.SetBool("IsAiming", false);
            
           //  _ctx.WeaponController.ShowWeapon();

            EventManager<string>.StartListening(GameEvents.WeaponArmed, onWeaponArmed); // 订阅

            if (_ctx != null) _machine.Context.LookAt.SetLooking(false); // 持枪时禁用3米视线
            EventManager<string>.TriggerEvent(GameEvents.InArmedState, _ctx.WeaponController.BulletsId);

        }

        public void OnUpdate()
        {
            // 按右键 -> 进入瞄准
            if (Mouse.current != null && Mouse.current.rightButton.isPressed)
            {
                _machine.ChangeState(_machine.Aim);
                return;
            }

            // 进入装弹
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame && _ctx.WeaponController.BulletsLeft > 0 && _ctx.WeaponController.CurrentBullets < _ctx.WeaponController.BulletsMag)
            {
                _ctx.Animator.SetTrigger("Reload");
                // _ctx.WeaponController.ReloadBullets();
            }
        }

        public void OnExit() 
        {
            // _ctx.SpineAdjuster.SetDown(false, 0); // 退出持枪，恢复脊椎
            EventManager<string>.StopListening(GameEvents.WeaponArmed, onWeaponArmed); // 取消订阅
        }

        private void onWeaponArmed(string weaponId)
        {
            if (weaponId == WeaponNames.Fist)
            {
                // 播放收枪动画
                _machine.ChangeState(_machine.PutGunBack);
                return;
                
            }
            else if(weaponId == WeaponNames.Pistol)
            {
                _ctx.SpineAdjuster.SetDown(true, 5); // 持手枪时调整脊椎
            }
            else if(weaponId == WeaponNames.Pistol)
            {
                _ctx.SpineAdjuster.SetDown(false, 0); // 持步枪时不压低脊柱
            }
            _ctx.Animator.runtimeAnimatorController = _ctx.WeaponController.OverrideController;
          
        }
    }
}