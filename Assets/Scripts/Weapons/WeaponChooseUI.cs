using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using StarterAssets;

/// <summary>
/// 武器选择面板逻辑
/// </summary>
public class WeaponChooseUI : MonoBehaviour
{
    [SerializeField] private GameObject weaponChoosePanel; // 整个武器选择面板

    [Header("按钮")]
    [SerializeField] private Button fistButton; // 无武器状态按钮
    [SerializeField] private Button pistolButton; // 手枪按钮
    [SerializeField] private Button rifleButton; // 步枪按钮

    [Header("玩家输入")]
    [SerializeField] private StarterAssetsInputs playerInput;
    private bool panelOpen;

    private string pendingWeaponId = ""; // 用来暂存当前鼠标悬停的武器

    private void OnEnable()
    {
        EventManager<string>.StartListening(GameEvents.ItemAdded, OnWeaponAdded);

        // 点击只记录，不触发
        fistButton.onClick.AddListener(() => pendingWeaponId = WeaponNames.Fist);
        pistolButton.onClick.AddListener(() => pendingWeaponId = WeaponNames.Pistol);
        rifleButton.onClick.AddListener(() => pendingWeaponId = WeaponNames.Rifle);
    }

    private void OnDisable()
    {
        EventManager<string>.StopListening(GameEvents.ItemAdded, OnWeaponAdded);
        fistButton.onClick.RemoveAllListeners();
        pistolButton.onClick.RemoveAllListeners();
        rifleButton.onClick.RemoveAllListeners();

        SetPanelOpen(false);
    }

    private void OnWeaponAdded(string weaponId)
    {
        RefreshWeaponButtons();
    }

    private void Start()
    {
        weaponChoosePanel.SetActive(false);
        ConfigureButton(fistButton);
        ConfigureButton(pistolButton);
        ConfigureButton(rifleButton);

        // 传入武器 ID
        AddPointerEvents(fistButton, WeaponNames.Fist);
        AddPointerEvents(pistolButton, WeaponNames.Pistol);
        AddPointerEvents(rifleButton, WeaponNames.Rifle);
        
        SetPanelOpen(false);
    }
    
    private void Update()
    {
        if(Keyboard.current == null) return;

        SetPanelOpen(Keyboard.current.tabKey.isPressed);
    }

    // 打开或关闭面板时统一设置
    private void SetPanelOpen(bool open)
    {
        // 防止每帧重复开关逻辑，节省性能
        if(panelOpen == open) return;

        panelOpen = open;
        weaponChoosePanel.SetActive(open);

        if (open)
        {
            if (playerInput != null)
            {
                playerInput.cursorLocked = false;
                playerInput.cursorInputForLook = false;
            }

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.None;

            if (playerInput != null)
            {
                playerInput.LookInput(Vector2.zero);
            }

            RefreshWeaponButtons();
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            if (playerInput != null)
            {
                playerInput.cursorLocked = true;
                playerInput.cursorInputForLook = true;
            }
        }

        // 重点：在面板关闭这一刻，如果有暂存武器才真正执行切换
        if (!string.IsNullOrEmpty(pendingWeaponId))
        {
            EventManager<string>.TriggerEvent(GameEvents.WeaponArmedChanged, pendingWeaponId);
            pendingWeaponId = "";
        }
    }

    // 刷新面板
    private void RefreshWeaponButtons()
    {
        fistButton.gameObject.SetActive(true);
        pistolButton.gameObject.SetActive(ItemInventory.Instance.Has(WeaponNames.Pistol));
        rifleButton.gameObject.SetActive(ItemInventory.Instance.Has(WeaponNames.Rifle));
    }

    // 按钮颜色变化统一设置
    private void ConfigureButton(Button button)
    {
        var colors = button.colors;

        colors.normalColor = new Color(0.2f, 0.2f, 0.2f);
        colors.highlightedColor = new Color(1f, 0.75f, 0.2f);
        colors.pressedColor = new Color(1f, 0.45f, 0.1f);
        colors.selectedColor = new Color(1f, 0.75f, 0.2f);
        colors.disabledColor = new Color(0.15f, 0.15f, 0.15f, 0.5f);
        colors.fadeDuration = 0.05f;

        button.colors = colors;
        button.targetGraphic.raycastTarget = true;
    }

    // 改为处理鼠标进入和离开的事件
    private void AddPointerEvents(Button button, string weaponId)
    {
        var trigger = button.GetComponent<EventTrigger>();
        if (trigger == null)
        {
            trigger = button.gameObject.AddComponent<EventTrigger>();
        }

        if (trigger.triggers == null)
        {
            trigger.triggers = new List<EventTrigger.Entry>();
        }

        var target = button.transform;
        var originalScale = target.localScale;
        // 1. 鼠标悬停进入：暂存选择的武器
        var enterEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enterEntry.callback.AddListener(_ =>
        {
            pendingWeaponId = weaponId;
            target.localScale = originalScale * 1.1f; // 放大效果
        });
        trigger.triggers.Add(enterEntry);

        // 2. 鼠标悬停离开：如果移开了，就清空暂存，防止手滑选错
        var exitEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exitEntry.callback.AddListener(_ => 
        {
            target.localScale = originalScale;
            
            if (pendingWeaponId == weaponId)
            {
                pendingWeaponId = "";
            }
        });
        trigger.triggers.Add(exitEntry);
    }
}
