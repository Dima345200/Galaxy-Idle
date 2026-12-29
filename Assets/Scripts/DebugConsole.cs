using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class DebugConsole : MonoBehaviour
{
    public TMP_InputField inputField;
    public TextMeshProUGUI outputText;

    private void Update()
    {
        if (Keyboard.current.rightShiftKey.wasPressedThisFrame && inputField.isFocused)
        {
            Debug.Log("Enter");
            Execute(inputField.text.Trim());
            inputField.text = "";
        }
    }

    public void Execute(string command)
    {
        if (string.IsNullOrEmpty(command)) return;

        string[] parts = command.Split(' ');
        string cmd = parts[0].ToLower();

        switch (cmd)
        {
            case "mp":
                // mp 1e15 → 1e15 MP
                if (parts.Length >= 2)
                {
                    var num = parts[1].Split(new[] {'e', 'E'});
                    DataService.Instance.data.matterPoints = new BigNumber(float.Parse(num[0], CultureInfo.InvariantCulture), int.Parse(num[1], CultureInfo.InvariantCulture));
                    Log($"MP = {float.Parse(num[0], CultureInfo.InvariantCulture)}e{int.Parse(num[1], CultureInfo.InvariantCulture)}");
                }
                break;

            case "add":
                // add 1 10 → +1e10 MP
                if (parts.Length >= 3 &&
                    float.TryParse(parts[1], out float am) &&
                    int.TryParse(parts[2], out int ae))
                {
                    DataService.Instance.AddMatterPoints(am, ae);
                    Log($"+{am}e{ae} MP");
                }
                break;

            case "owned":
                // owned 0 100 → 100 красных карликов
                if (parts.Length >= 3 &&
                    int.TryParse(parts[1], out int idx) &&
                    int.TryParse(parts[2], out int cnt))
                {
                    if (idx >= 0 && idx < DataService.Instance.data.ownedCounts.Length)
                    {
                        DataService.Instance.data.ownedCounts[idx] = cnt;
                        Log($"owned[{idx}] = {cnt}");
                    }
                }
                break;

            case "reset":
                DataService.Instance.data.ownedCounts = new int[EconomyService.Instance.configs.Length];
                DataService.Instance.data.matterPoints = new BigNumber(1f, 0);
                DataService.Instance.data.expansionCount = 0;
                Log("Сброс");
                break;

            case "save":
                SaveService.Instance.Save();
                Log("Сохранено");
                break;

            case "load":
                SaveService.Instance.LoadInto();
                Log("Загружено");
                break;

            default:
                Log($"Неизвестная команда: {cmd}");
                break;
        }
    }

    private void Log(string msg)
    {
        if (outputText != null)
            outputText.text = msg;
        Debug.Log($"[Console] {msg}");
    }
}