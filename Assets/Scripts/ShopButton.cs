using TMPro;
using UnityEngine;

public class ShopButton : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text priceText;

    public void SetItem(string title, float price)
    {
        SetItem(title: title);
        SetItem(price: price);
    }

    public void SetItem(string title)
    {
        titleText.text = title;
    }

    public void SetItem(float price)
    {
        priceText.text = price.ToString("F2") + " Р";
    }
}
