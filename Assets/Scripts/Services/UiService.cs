using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

[DefaultExecutionOrder(0)]
public class UiService : MonoBehaviour
{
    [Header("Очки материи")]
    public TextMeshProUGUI matterPoints_Text;
    public TextMeshProUGUI matterPoinsPerSec_Text;

    [Header("Небесные тела")]
    public GameObject[] bodyButtons;
    public TextMeshProUGUI[] bodyCount_Texts;
    public TextMeshProUGUI[] bodyCost_Texts;

    [Header("Расширение")]
    public GameObject expansionButton;

    [Header("Внутреннее")]
    public TextMeshProUGUI versionText;
    public GameObject console;

    private void Start()
    {
        versionText.SetText(Application.version);
    }

    private void Update()
    {
        if (Keyboard.current.backquoteKey.wasPressedThisFrame) { console.SetActive(!console.activeSelf); }

        // MP
        var data = DataService.Instance.data;
        matterPoints_Text.SetText(DataService.Instance.MatterPoints.ToDisplayString());
        matterPoinsPerSec_Text.SetText(EconomyService.Instance.CalculateMPPerSecond().ToDisplayString());

        // Тела
        for (int i = 0; i < EconomyService.Instance.configs.Length; i++)
        {
            bool unlocked = EconomyService.Instance.IsUnlocked(i);
            bodyButtons[i].SetActive(unlocked);
            if (!unlocked) continue;

            bodyCount_Texts[i].SetText(data.GetOwnedCount(i).ToString());
            bodyCost_Texts[i].SetText(EconomyService.Instance.CalculatePrice(i).ToDisplayString());

        }

        // Расширение
        expansionButton.SetActive(EconomyService.Instance.CanExpansion());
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

    public void BuyExpansion_Button()
    {
        EconomyService.Instance.TryExpansion();
    }

    public void Quit()
    {
        #if UNITY_EDITOR
                SaveService.Instance.Save();
                UnityEditor.EditorApplication.isPlaying = false; // Остановка режима Play в Editor
        #else
                SaveService.Instance.Save();
                Application.Quit(); // Выход в собранной версии
        #endif
    }
}
