using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using Unity.Entities;
using TMPro; // Если используете TextMeshPro для UI

// Структура для парсинга JSON (имя поля должно совпадать с ключом в JSON)
[System.Serializable]
public class PlayerConfigData
{
    public float MoveSpeed;
}

public class PlayerConfigLoader : MonoBehaviour
{
    public string GoogleDriveUrl = "https://drive.google.com/uc?export=download&id=1-L-_rmo_2WClFQoVWXn1O9NIkBMO7HCJ";
    public string FileName = "player_config.json";
    public TextMeshProUGUI StatusText;

    private string _localFilePath;

    void Start()
    {
        _localFilePath = Path.Combine(Application.persistentDataPath, FileName);
        StartCoroutine(DownloadAndApplyConfig());
    }

    private IEnumerator DownloadAndApplyConfig()
    {
        UpdateUI("Загрузка конфига с Google Drive...");
        using (UnityWebRequest request = UnityWebRequest.Get(GoogleDriveUrl))
        {
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string jsonContent = request.downloadHandler.text;
                File.WriteAllText(_localFilePath, jsonContent);
                Debug.Log($"[ConfigLoader] Файл сохранен по пути: {_localFilePath}");
            }
            else
            {
                Debug.LogWarning($"[ConfigLoader] Ошибка сети: {request.error}. Пробуем загрузить локальный кэш...");
            }
        }
        LoadFromDiskAndApplyToECS();
    }

    private void LoadFromDiskAndApplyToECS()
    {
        if (!File.Exists(_localFilePath))
        {
            UpdateUI("Ошибка: Локальный файл конфига не найден!");
            return;
        }

        string savedJson = File.ReadAllText(_localFilePath);
        PlayerConfigData config = JsonUtility.FromJson<PlayerConfigData>(savedJson);

        if (config != null)
        {
            StartCoroutine(ApplyToPlayerEntity(config.MoveSpeed));
        }
    }

    private IEnumerator ApplyToPlayerEntity(float newMoveSpeed)
    {
        EntityManager entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
        EntityQuery playerQuery = entityManager.CreateEntityQuery(typeof(PlayerData));
        while (playerQuery.IsEmpty)
        {
            yield return null;
        }
        Entity playerEntity = playerQuery.GetSingletonEntity();
        PlayerData currentData = entityManager.GetComponentData<PlayerData>(playerEntity);
        currentData.MoveSpeed = newMoveSpeed;
        entityManager.SetComponentData(playerEntity, currentData);

        UpdateUI($"Конфиг загружен!\nСкорость игрока (MoveSpeed): {newMoveSpeed}\nПуть: {_localFilePath}");
    }

    private void UpdateUI(string message)
    {
        if (StatusText != null)
        {
            StatusText.text = message;
        }
        Debug.Log(message);
    }
}

