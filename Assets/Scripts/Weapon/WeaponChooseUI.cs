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

    private void OnEnable()
    {
        EventManager<string>.StartListening(GameEvents.ItemAdded, OnWeaponAdded);
        fistButton.onClick.AddListener(ChooseFist);
        pistolButton.onClick.AddListener(ChoosePistol);
        rifleButton.onClick.AddListener(ChooseRifle);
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

    private void ChooseFist()
    {
        EventManager<string>.TriggerEvent(GameEvents.WeaponArmed, WeaponNames.Fist);
    }
    private void ChoosePistol()
    {
        EventManager<string>.TriggerEvent(GameEvents.WeaponArmed, WeaponNames.Pistol);
    }
    private void ChooseRifle()
    {
        EventManager<string>.TriggerEvent(GameEvents.WeaponArmed, WeaponNames.Rifle);
    }


    private void Start()
    {
        weaponChoosePanel.SetActive(false);
        ConfigureButton(fistButton);
        ConfigureButton(pistolButton);
        ConfigureButton(rifleButton);
        AddPointerEnter(fistButton, ChooseFist);
        AddPointerEnter(pistolButton, ChoosePistol);
        AddPointerEnter(rifleButton, ChooseRifle);
        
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

    private void AddPointerEnter(Button button, UnityEngine.Events.UnityAction callback)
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

        var entry = new EventTrigger.Entry
        {
            eventID = EventTriggerType.PointerEnter
        };
        entry.callback.AddListener(_ => callback());
        trigger.triggers.Add(entry);
    }
}
