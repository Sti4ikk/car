using UnityEngine;
using System.IO;

/// <summary>
/// Сериализуемые данные о положении и повороте машины игрока.
/// </summary>
[System.Serializable]
public class CarData
{
    /// <summary>Координата X позиции машины.</summary>
    public float posX;
    /// <summary>Координата Y позиции машины.</summary>
    public float posY;
    /// <summary>Координата Z позиции машины.</summary>
    public float posZ;
    /// <summary>Угол Эйлера X поворота машины (тангаж).</summary>
    public float rotX;
    /// <summary>Угол Эйлера Y поворота машины (рыскание).</summary>
    public float rotY;
    /// <summary>Угол Эйлера Z поворота машины (крен).</summary>
    public float rotZ;
}

/// <summary>
/// Система сохранения данных о последнем местоположении машины игрока в одиночном режиме.
/// Сохраняет позицию и поворот в JSON-файл при выходе и восстанавливает при запуске.
/// </summary>
public class CarSaveSystem : MonoBehaviour
{
    /// <summary>Трансформ автомобиля игрока, данные которого сохраняются и загружаются.</summary>
    [SerializeField] private Transform carTransform;

    /// <summary>Пользовательский путь к файлу сохранения. Если не задан — используется путь по умолчанию.</summary>
    private string customSavePath = null;

    /// <summary>Итоговый путь к JSON-файлу сохранения.</summary>
    private string savePath;

    /// <summary>
    /// Формирует путь к файлу сохранения. Если customSavePath не задан — использует Application.dataPath.
    /// </summary>
    private void Awake()
    {
        if (string.IsNullOrEmpty(customSavePath))
        {
            savePath = Path.Combine(Application.dataPath, "_Project\\Car\\CarSaveSystem\\carSave.json");
        }
        else
        {
            savePath = customSavePath;
        }
        Debug.Log($"Путь сохранения: {savePath}");
    }

    /// <summary>Загружает сохранённые данные машины при старте.</summary>
    private void Start()
    {
        LoadCarData();
    }

    /// <summary>Сохраняет данные машины при выходе из приложения.</summary>
    private void OnApplicationQuit()
    {
        SaveCarData();
    }

    /// <summary>
    /// Сохраняет текущую позицию и поворот машины в JSON-файл.
    /// </summary>
    public void SaveCarData()
    {
        try
        {
            CarData data = new CarData
            {
                posX = carTransform.position.x,
                posY = carTransform.position.y,
                posZ = carTransform.position.z,
                rotX = carTransform.rotation.eulerAngles.x,
                rotY = carTransform.rotation.eulerAngles.y,
                rotZ = carTransform.rotation.eulerAngles.z
            };
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);

            GameLogger.Log(GameLogger.LogCategory.System,
                $"Данные машины сохранены: Pos({data.posX:F2}, {data.posY:F2}, {data.posZ:F2})");
            GameLogger.LogEvent("CarDataSaved", $"Position: {carTransform.position}");
        }
        catch (System.Exception e)
        {
            GameLogger.LogError(GameLogger.LogCategory.Error,
                $"Ошибка сохранения данных машины: {e.Message}");
        }
    }

    /// <summary>
    /// Загружает позицию и поворот машины из JSON-файла.
    /// Если файл не найден — логирует предупреждение и оставляет машину на позиции по умолчанию.
    /// </summary>
    public void LoadCarData()
    {
        if (File.Exists(savePath))
        {
            try
            {
                string json = File.ReadAllText(savePath);
                CarData data = JsonUtility.FromJson<CarData>(json);
                carTransform.position = new Vector3(data.posX, data.posY, data.posZ);
                carTransform.rotation = Quaternion.Euler(data.rotX, data.rotY, data.rotZ);

                GameLogger.Log(GameLogger.LogCategory.System,
                    $"Данные машины загружены: Pos({data.posX:F2}, {data.posY:F2}, {data.posZ:F2})");
                GameLogger.LogEvent("CarDataLoaded", $"Position: {carTransform.position}");
            }
            catch (System.Exception e)
            {
                GameLogger.LogError(GameLogger.LogCategory.Error,
                    $"Ошибка загрузки данных машины: {e.Message}");
            }
        }
        else
        {
            GameLogger.LogWarning(GameLogger.LogCategory.System,
                "Файл сохранения не найден, используются параметры по умолчанию");
        }
    }

    /// <summary>Удаляет файл сохранения с диска.</summary>
    public void DeleteSave()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            GameLogger.Log(GameLogger.LogCategory.System, "Сохранение удалено");
        }
    }

    /// <summary>
    /// Задаёт произвольный путь к файлу сохранения. Используется в тестах.
    /// </summary>
    /// <param name="path">Абсолютный путь к целевому JSON-файлу.</param>
    public void SetSavePath(string path)
    {
        customSavePath = path;
        savePath = path;
    }
}