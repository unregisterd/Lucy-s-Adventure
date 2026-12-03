using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using StarterAssets;
using UnityEngine.InputSystem;

namespace AdventureSample.Player
{
    /// <summary>
    /// 背包面板
    /// </summary>
    public class BackpackUI : MonoBehaviour
    {
        [SerializeField] private GameObject backpackPanel;

        [Header("物品格子")]
        [SerializeField] private ItemSlotUI slotPrefab;
        [SerializeField] private Transform slotParent;
        [SerializeField] private ItemDatabase itemDatabase;

        [Header("玩家输入")]
        [SerializeField] private StarterAssetsInputs playerInput;
        [SerializeField] private ThirdPersonController playerController;

        private bool _isPanelOpen;

        // 简易物品对象池
        private readonly List<ItemSlotUI> _slotPool = new List<ItemSlotUI>();

        private void Start()
        {
            backpackPanel.SetActive(false);
            _isPanelOpen = false;
        }

        private void Update()
        {
            if(Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame)
            {
                _isPanelOpen = !_isPanelOpen;
                backpackPanel.SetActive(_isPanelOpen);

                if (_isPanelOpen)
                {
                    // 移动设置
                    playerController.enabled = false;

                    // 光标设置
                    playerInput.cursorLocked = false;
                    playerInput.cursorInputForLook = false;

                    Cursor.visible = true;
                    Cursor.lockState = CursorLockMode.None;

                    Refresh();
                }
                else
                {
                    playerController.enabled = true;
                    
                    playerInput.cursorLocked = true;
                    playerInput.cursorInputForLook = true;

                    Cursor.visible = false;
                    Cursor.lockState = CursorLockMode.Locked;
                }
            }
        }

        // 刷新物品格子
        private void Refresh()
        {
            foreach(var slot in _slotPool)
            {
                slot.gameObject.SetActive(false);
            }

            int index = 0;
            foreach(var pair in ItemInventory.Instance.GetAllItems())
            {
                // 跳过武器
                if(itemDatabase.FindWeapon(pair.Key) != null) continue;

                ItemDefinition item = itemDatabase.Find(pair.Key);
                
                if(item == null)
                {
                    Debug.Log($"找不到物品定义：{pair.Key}");
                    continue;
                }

                ItemSlotUI slot = GetSlot(index++);
                slot.SetData(item, pair.Value);
                slot.gameObject.SetActive(true);
            }
        }

        // 需要格子时，从对象池中取，池子数量不够再创建新的
        private ItemSlotUI GetSlot(int index)
        {
            while(_slotPool.Count <= index)
            {
                ItemSlotUI slot = Instantiate(slotPrefab, slotParent);
                slot.gameObject.SetActive(false);
                _slotPool.Add(slot);
            }

            return _slotPool[index];
        }
    }
}

