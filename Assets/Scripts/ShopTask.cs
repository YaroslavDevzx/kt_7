using UnityEngine;
using UnityEngine.UI;

public class ShopTask : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button skipDayButton;
    [SerializeField] private Transform shopItemGrid;
    [SerializeField] private GameObject shopItemPrefab;

    [Header("Settings")]
    [SerializeField] private string[] itemNames;
    [SerializeField] private float[] itemPrices;

    void Start()
    {
        skipDayButton.onClick.AddListener(StartNextDay);

        ProcessItems(itemNames, itemPrices);
    }

    void StartNextDay()
    {
        for (int i = 0; i < itemPrices.Length; i++)
        {
            itemPrices[i] *= 2;
        }

        ProcessItems(itemNames, itemPrices);
    }

    void ProcessItems(string[] names, float[] prices)
    {
        foreach (Transform child in shopItemGrid) Destroy(child.gameObject);

        float total = 0;

        for (int i = 0; i < names.Length && i < prices.Length; i++)
        {
            DisplayInfo(name: names[i]);
            DisplayInfo(price: prices[i]);

            total += prices[i];

            ShopButton item = Instantiate(shopItemPrefab, shopItemGrid).GetComponent<ShopButton>();
            item.SetItem(names[i], prices[i]);
        }

        Debug.Log($"Общая суммв товаров: {total}");
    }

    void DisplayInfo(string name = null, float price = -1f)
    {
        if (name != null) Debug.Log($"Товар: {name}");

        if (price >= 0) Debug.Log($"Стоимость: {price}");

    }


}


