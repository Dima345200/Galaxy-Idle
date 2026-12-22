using System;
using System.IO;
using UnityEngine;

public class SaveService : MonoBehaviour
{
    private static string SavePath =>
        Path.Combine(Application.persistentDataPath, "save.json");

    public static void Save(SaveData data)
    {
        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка сохранения: {e.Message}");
        }
    }

    // Записывает содержимое файла прямо в существующий объект,
    // чтобы ссылки на него в других скриптах не сломались
    public static bool LoadInto(SaveData target)
    {
        if (!File.Exists(SavePath))
            return false;

        try
        {
            JsonUtility.FromJsonOverwrite(File.ReadAllText(SavePath), target);
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Ошибка загрузки: {e.Message}");
            return false; // битый файл — играем с дефолтными значениями
        }
    }
}
