using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;
using AdventureSample.Player;

public class InventoryPromptUI : MonoBehaviour
{
    [SerializeField] private GameObject promptRoot;   // 整个提示面板
    [SerializeField] private TextMeshProUGUI backpackText;   // 拖一个 Text 进来（物品添加提示
    [SerializeField] private TextMeshProUGUI promptText;     // 拖一个 Text 进来（子弹提示
    [SerializeField] private ItemDatabase database;
    [SerializeField] private WeaponController weaponController;

    private string _weaponId; // 缓存武器Id
    private void OnEnable()
    {
        // TODO 4：订阅 GameEvents.ItemAdded。
        //         接口：EventManager<string>.StartListening(事件名, 方法名);
        EventManager<string>.StartListening(GameEvents.ItemAdded, OnItemAdded);
        EventManager<int>.StartListening(GameEvents.AmmoChanged, OnBulletsChanged);
        EventManager<string>.StartListening(GameEvents.WeaponArmedChanged, ShowBullets);
        EventManager<string>.StartListening(GameEvents.WeaponPutBack, HideBullets);
    }

    private void OnDisable()
    {
        // TODO 5：退订，接口同理，换成 StopListening。
        EventManager<string>.StopListening(GameEvents.ItemAdded, OnItemAdded);
        EventManager<int>.StopListening(GameEvents.AmmoChanged, OnBulletsChanged);
        EventManager<string>.StopListening(GameEvents.WeaponArmedChanged, ShowBullets);
        EventManager<string>.StopListening(GameEvents.WeaponPutBack, HideBullets);
    }

    private void Awake()
    {
        promptRoot.SetActive(true);

    }

    private void OnItemAdded(string itemId)
    {
        
        var def = database.Find(itemId) ?? database.FindWeapon(itemId);
        
        if (def == null) return;
        backpackText.text = "获得：" + def.displayName + "*" + def.itemNumber.ToString();

        // 启动协程，4秒后隐藏文字
        StartCoroutine(HideAfterDelay());
    }

    private IEnumerator HideAfterDelay()
    {
        yield return new WaitForSeconds(4.0f);
        backpackText.text = "";
    }
    
    // 实时更新子弹名称（静态参数
    private void ShowBullets(string weaponId)
    {
        var defWeapon = database.FindWeapon(weaponId);
        // 如果面板关闭，选择的是空手，该方法依旧会被调用
        if(defWeapon == null) return;

        _weaponId = weaponId;

        string bulletsId = defWeapon.bulletsId;

        var defBullets = database.Find(bulletsId);
        
        promptText.text = defBullets.displayName + " : " + weaponController.currentBulletsNumber.ToString() + "/" + defWeapon.bulletsMag.ToString();
    }

    // 实时更新子弹数量（动态参数
    private void OnBulletsChanged(int currentBulletsNumber)
    {
        ShowBullets(_weaponId);
    }

    // 隐藏子弹提示
    private void HideBullets(string itemId)
    {
        promptText.text = "";
    }
}