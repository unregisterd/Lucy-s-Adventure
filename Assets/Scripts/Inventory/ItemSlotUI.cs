using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ItemSlotUI : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI itemNameText;
    [SerializeField] private TextMeshProUGUI itemNumberText;

    public void SetData(ItemDefinition item, int count)
    {
        iconImage.sprite = item.icon;
        itemNameText.text = item.displayName;
        itemNumberText.text = count.ToString();
    }
}
