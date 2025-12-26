using System.Collections.Generic;
using UnityEngine;

public class BurgrerTask : MonoBehaviour
{
    private static readonly Dictionary<string, List<string>> BurgerRecipes = new Dictionary<string, List<string>>
    {
        { "Чизбургер", new List<string> { "сыр", "кетчуп", "котлета", "огурец" } },
        { "Биг мак", new List<string> { "специальный соус", "булочка с кунжутом", "две котлеты" } }
    };

    void Start()
    {
        CheckForBurger();
    }

    void CheckForBurger()
    {
        string res;

        BurgerType("сыр", "кетчуп", "котлета", "огурец", out res);
        Debug.Log($"Результат 1: {res}");

        BurgerType("специальный соус", "булочка с кунжутом", "две котлеты", "", out res);
        Debug.Log($"Результат 2: {res}");

        BurgerType("обед", "уютненько", "завтрак", "", out res);
        Debug.Log($"Результат 3: {res}");
    }

    void BurgerType(string a, string b, string c, string d, out string burgerType)
    {
        List<string> ingredients = new List<string>();

        AddIfNotEmpty(a, ingredients);
        AddIfNotEmpty(b, ingredients);
        AddIfNotEmpty(c, ingredients);
        AddIfNotEmpty(d, ingredients);

        foreach (var recipe in BurgerRecipes)
        {
            if (CheckForItems(ingredients, recipe.Value))
            {
                burgerType = recipe.Key;
                return;
            }
        }

        burgerType = "Нет твкого бургера";
    }

    void AddIfNotEmpty(string item, List<string> list)
    {
        if (!string.IsNullOrEmpty(item)) list.Add(item);
    }

    bool CheckForItems(List<string> input, List<string> required)
    {
        foreach (string item in required)
        {
            if (!input.Contains(item))
            {
                return false;
            }
        }
            
        return true;
    }
}