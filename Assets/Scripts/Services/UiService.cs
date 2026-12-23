using System;
using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.STP;

[DefaultExecutionOrder(0)]
public class UiService : MonoBehaviour
{
    public TextMeshProUGUI matterPoints_Text;

    public GameObject[] bodyButtons;
    public TextMeshProUGUI[] bodyCount_Texts;
    public TextMeshProUGUI[] bodyCost_Texts;


    void Update()
    {
        // MP
        var data = DataService.Instance.data;
        matterPoints_Text.SetText(DataService.Instance.MatterPoints.ToDisplayString());

        // Тела
        for (int i = 0; i < EconomyService.Instance.configs.Length; i++)
        {
            bool unlocked = EconomyService.Instance.IsUnlocked(i);
            bodyButtons[i].SetActive(unlocked);
            if (!unlocked) continue;

            bodyCount_Texts[i].SetText(data.GetOwnedCount(i).ToString());
            bodyCost_Texts[i].SetText(EconomyService.Instance.CalculatePrice(i).ToDisplayString());
        }
    }

    public void BuyRedDwarf_Button()
    {
        EconomyService.Instance.TryBuy(0);
    }

    public void BuyYellowDwarf_Button()
    {
        EconomyService.Instance.TryBuy(1);
    }

    public void BuyBlueGiant_Button()
    {
        EconomyService.Instance.TryBuy(2);
    }

    public void BuyRedGiant_Button()
    {
        EconomyService.Instance.TryBuy(3);
    }

    public void BuyNeutronStar_Button()
    {
        EconomyService.Instance.TryBuy(4);
    }

    public void BuyBlackHole_Button()
    {
        EconomyService.Instance.TryBuy(5);
    }
}
