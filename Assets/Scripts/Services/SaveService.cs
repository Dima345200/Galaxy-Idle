using System;
using System.IO;
using UnityEngine;

[DefaultExecutionOrder(-300)]
public class SaveService : MonoBehaviour
{
    public static SaveService Instance { get; private set; }

    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "save.json");

    public void Save()
    {
        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(DataService.Instance.data, true));
            Debug.Log("Сохранение успешно.");
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка сохранения: {e.Message}");
        }
    }

    // Записывает содержимое файла прямо в существующий объект,
    // чтобы ссылки на него в других скриптах не сломались
    public bool LoadInto()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("Файл сохранения отсуствует.");
            return false;
        }

        try
        {
            JsonUtility.FromJsonOverwrite(File.ReadAllText(SavePath), DataService.Instance.data);
            Debug.Log("Загрузка успешна.");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка загрузки: {e.Message}");
            return false;
        }
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        Debug.Log($"Путь сохранения: {Application.persistentDataPath}");
    }

    private float saveTimer;
    private float saveInterval = DataService.Instance.data.saveInterval * 60;

    private void Update()
    {
        saveTimer += (float)TimeService.Instance.RealDeltaTime;
        if (saveTimer >= saveInterval)
        {
            saveTimer = 0;
            Save();
        }
    }
}
