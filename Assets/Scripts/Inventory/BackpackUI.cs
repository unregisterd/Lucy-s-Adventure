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
        [Tooltip("预热的格子数量")]
        [SerializeField] private int slotPrewarmNumber = 10;

        [Header("玩家输入")]
        [SerializeField] private StarterAssetsInputs playerInput;
        [SerializeField] private ThirdPersonController playerController;

        private bool _isPanelOpen;

        // 现有物品缓存
        private readonly List<ItemSlotUI> _activeSlots = new List<ItemSlotUI>();

        private void Start()
        {
            backpackPanel.SetActive(false);
            _isPanelOpen = false;
            // 预先生成10个格子
            PoolManager.Instance.Prewarm(slotPrefab.gameObject, slotPrewarmNumber);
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
            // 归还格子
            foreach(var slot in _activeSlots) PoolManager.Instance.Release(slot.gameObject);
            _activeSlots.Clear();
            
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

                // ItemSlotUI slot = GetSlot(index++);
                ItemSlotUI slot = PoolManager.Instance.Get(slotPrefab.gameObject).GetComponent<ItemSlotUI>();
                _activeSlots.Add(slot);
                slot.transform.SetParent(slotParent, false);
                slot.SetData(item, pair.Value);
                slot.gameObject.SetActive(true);
            }
        }
    }
}

