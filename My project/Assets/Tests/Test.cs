using NUnit.Framework;
using UnityEngine;
using System.IO;

/// <summary>
/// Unit-тесты для системы сохранения позиции машины
/// </summary>
public class CarSaveSystemTests
{
    private GameObject testCarObject;
    private CarSaveSystem carSaveSystem;
    private string testSavePath;

    [SetUp]
    public void Setup()
    {
        // Создаем тестовый объект машины
        testCarObject = new GameObject("TestCar");
        carSaveSystem = testCarObject.AddComponent<CarSaveSystem>();

        // Устанавливаем тестовый путь сохранения
        testSavePath = Path.Combine(Application.temporaryCachePath, "test_car_save.json");

        // Используем рефлексию для установки carTransform
        var transformField = typeof(CarSaveSystem).GetField("carTransform",
            System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        transformField.SetValue(carSaveSystem, testCarObject.transform);

        // Устанавливаем тестовый путь
        carSaveSystem.SetSavePath(testSavePath);

        // Удаляем старый тестовый файл если существует
        if (File.Exists(testSavePath))
        {
            File.Delete(testSavePath);
        }

        // Инициализируем GameLogger если его нет
        if (GameLogger.Instance == null)
        {
            GameObject loggerObj = new GameObject("GameLogger");
            loggerObj.AddComponent<GameLogger>();
        }
    }

    [TearDown]
    public void Teardown()
    {
        // Удаляем тестовый файл
        if (File.Exists(testSavePath))
        {
            File.Delete(testSavePath);
        }

        // Удаляем тестовый объект
        if (testCarObject != null)
        {
            Object.DestroyImmediate(testCarObject);
        }
    }

    [Test]
    public void CarSaveSystem_SavesCarPosition()
    {
        // Устанавливаем позицию машины
        testCarObject.transform.position = new Vector3(100f, 5f, 200f);
        testCarObject.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        // Сохраняем
        carSaveSystem.SaveCarData();

        // Проверяем что файл создан
        Assert.IsTrue(File.Exists(testSavePath),
            "Файл сохранения должен быть создан");
    }

    [Test]
    public void CarSaveSystem_LoadsCarPosition()
    {
        // Сохраняем позицию
        Vector3 savedPosition = new Vector3(50f, 10f, 75f);
        Vector3 savedRotation = new Vector3(0f, 45f, 0f);

        testCarObject.transform.position = savedPosition;
        testCarObject.transform.rotation = Quaternion.Euler(savedRotation);
        carSaveSystem.SaveCarData();

        // Меняем позицию
        testCarObject.transform.position = Vector3.zero;
        testCarObject.transform.rotation = Quaternion.identity;

        // Загружаем
        carSaveSystem.LoadCarData();

        // Проверяем что позиция восстановилась
        Assert.AreEqual(savedPosition.x, testCarObject.transform.position.x, 0.01f,
            "Позиция X должна совпадать");
        Assert.AreEqual(savedPosition.y, testCarObject.transform.position.y, 0.01f,
            "Позиция Y должна совпадать");
        Assert.AreEqual(savedPosition.z, testCarObject.transform.position.z, 0.01f,
            "Позиция Z должна совпадать");
    }

    [Test]
    public void CarSaveSystem_LoadsCarRotation()
    {
        // Сохраняем поворот
        Vector3 savedRotation = new Vector3(10f, 90f, 5f);

        testCarObject.transform.position = Vector3.zero;
        testCarObject.transform.rotation = Quaternion.Euler(savedRotation);
        carSaveSystem.SaveCarData();

        // Сбрасываем поворот
        testCarObject.transform.rotation = Quaternion.identity;

        // Загружаем
        carSaveSystem.LoadCarData();

        // Проверяем поворот
        Vector3 loadedRotation = testCarObject.transform.rotation.eulerAngles;
        Assert.AreEqual(savedRotation.x, loadedRotation.x, 0.1f, "Rotation X должна совпадать");
        Assert.AreEqual(savedRotation.y, loadedRotation.y, 0.1f, "Rotation Y должна совпадать");
        Assert.AreEqual(savedRotation.z, loadedRotation.z, 0.1f, "Rotation Z должна совпадать");
    }

    [Test]
    public void CarSaveSystem_DeleteSave_RemovesFile()
    {
        // Создаем сохранение
        testCarObject.transform.position = new Vector3(10f, 20f, 30f);
        carSaveSystem.SaveCarData();

        Assert.IsTrue(File.Exists(testSavePath), "Файл должен существовать");

        // Удаляем
        carSaveSystem.DeleteSave();

        // Проверяем что файл удален
        Assert.IsFalse(File.Exists(testSavePath),
            "Файл должен быть удален");
    }

    [Test]
    public void CarSaveSystem_LoadWithoutFile_DoesNotThrow()
    {
        // Убеждаемся что файла нет
        if (File.Exists(testSavePath))
        {
            File.Delete(testSavePath);
        }

        // Загрузка без файла не должна вызывать исключение
        Assert.DoesNotThrow(() => {
            carSaveSystem.LoadCarData();
        }, "Загрузка без файла не должна вызывать исключение");
    }

    [Test]
    public void CarSaveSystem_SaveLoadMultipleTimes()
    {
        // Первое сохранение
        testCarObject.transform.position = new Vector3(10f, 5f, 15f);
        carSaveSystem.SaveCarData();
        carSaveSystem.LoadCarData();
        Assert.AreEqual(10f, testCarObject.transform.position.x, 0.01f);

        // Второе сохранение
        testCarObject.transform.position = new Vector3(20f, 10f, 25f);
        carSaveSystem.SaveCarData();
        testCarObject.transform.position = Vector3.zero;
        carSaveSystem.LoadCarData();
        Assert.AreEqual(20f, testCarObject.transform.position.x, 0.01f,
            "Должна загружаться последняя сохраненная позиция");
    }

    [Test]
    public void CarData_SerializesCorrectly()
    {
        // Проверяем сериализацию CarData
        CarData data = new CarData
        {
            posX = 100f,
            posY = 50f,
            posZ = 200f,
            rotX = 0f,
            rotY = 90f,
            rotZ = 0f
        };

        string json = JsonUtility.ToJson(data);
        CarData deserialized = JsonUtility.FromJson<CarData>(json);

        Assert.AreEqual(data.posX, deserialized.posX, "PosX должна совпадать");
        Assert.AreEqual(data.posY, deserialized.posY, "PosY должна совпадать");
        Assert.AreEqual(data.posZ, deserialized.posZ, "PosZ должна совпадать");
        Assert.AreEqual(data.rotY, deserialized.rotY, "RotY должна совпадать");
    }
}

/// <summary>
/// Unit-тесты для системы логирования
/// </summary>
public class GameLoggerTests
{
    private string testLogPath;

    [SetUp]
    public void Setup()
    {
        // Создаем тестовую папку для логов
        testLogPath = Path.Combine(Application.temporaryCachePath, "TestLogs");
        if (!Directory.Exists(testLogPath))
        {
            Directory.CreateDirectory(testLogPath);
        }
    }

    [TearDown]
    public void Teardown()
    {
        // Очищаем тестовые логи
        if (Directory.Exists(testLogPath))
        {
            Directory.Delete(testLogPath, true);
        }
    }

    [Test]
    public void GameLogger_LogsMessages()
    {
        // Простой тест что логирование не вызывает исключений
        Assert.DoesNotThrow(() => {
            GameLogger.Log(GameLogger.LogCategory.System, "Тестовое сообщение");
        }, "Логирование не должно вызывать исключения");
    }

    [Test]
    public void GameLogger_LogsWarnings()
    {
        Assert.DoesNotThrow(() => {
            GameLogger.LogWarning(GameLogger.LogCategory.System, "Тестовое предупреждение");
        }, "Логирование предупреждения не должно вызывать исключения");
    }

    [Test]
    public void GameLogger_LogsEvents()
    {
        Assert.DoesNotThrow(() => {
            GameLogger.LogEvent("TestEvent", "param1", "param2");
        }, "Логирование события не должно вызывать исключения");
    }

    [Test]
    public void GameLogger_LogsCollision()
    {
        Assert.DoesNotThrow(() => {
            GameLogger.LogCollision("TestObject", 15.5f);
        }, "Логирование столкновения не должно вызывать исключения");
    }

    [Test]
    public void GameLogger_LogsSceneLoad()
    {
        Assert.DoesNotThrow(() => {
            GameLogger.LogSceneLoad("TestScene");
        }, "Логирование загрузки сцены не должно вызывать исключения");
    }

    [Test]
    public void GameLogger_LogsNetworkEvent()
    {
        Assert.DoesNotThrow(() => {
            GameLogger.LogNetworkEvent("Connect", "Test connection");
        }, "Логирование сетевого события не должно вызывать исключения");
    }

    [Test]
    public void GameLogger_LogsPerformance()
    {
        Assert.DoesNotThrow(() => {
            GameLogger.LogPerformance("FPS", 60.5f);
        }, "Логирование производительности не должно вызывать исключения");
    }
}

/// <summary>
/// Unit-тесты для валидатора комнат
/// </summary>
public class RoomValidatorTests
{
    private GameObject validatorObject;
    private RoomValidator validator;

    [SetUp]
    public void Setup()
    {
        validatorObject = new GameObject("RoomValidator");
        validator = validatorObject.AddComponent<RoomValidator>();

        // Инициализируем GameLogger
        if (GameLogger.Instance == null)
        {
            GameObject loggerObj = new GameObject("GameLogger");
            loggerObj.AddComponent<GameLogger>();
        }
    }

    [TearDown]
    public void Teardown()
    {
        if (validatorObject != null)
        {
            Object.DestroyImmediate(validatorObject);
        }
    }

    [Test]
    public void RoomValidator_AcceptsValidName()
    {
        var result = validator.ValidateRoomName("MyRoom123");
        Assert.IsTrue(result.isValid, "Валидное название должно быть принято");
    }

    [Test]
    public void RoomValidator_RejectsEmptyName()
    {
        var result = validator.ValidateRoomName("");
        Assert.IsFalse(result.isValid, "Пустое название должно быть отклонено");
    }

    [Test]
    public void RoomValidator_RejectsShortName()
    {
        var result = validator.ValidateRoomName("AB");
        Assert.IsFalse(result.isValid, "Слишком короткое название должно быть отклонено");
        Assert.IsTrue(result.errorMessage.Contains("короткое"),
            "Должно быть сообщение о короткой длине");
    }

    [Test]
    public void RoomValidator_RejectsLongName()
    {
        var result = validator.ValidateRoomName("ThisIsAReallyLongRoomNameThatExceedsTheLimit");
        Assert.IsFalse(result.isValid, "Слишком длинное название должно быть отклонено");
    }

    [Test]
    public void RoomValidator_RejectsSpecialCharacters()
    {
        var result = validator.ValidateRoomName("Room@#$");
        Assert.IsFalse(result.isValid, "Название со спецсимволами должно быть отклонено");
    }

    [Test]
    public void RoomValidator_RejectsOnlyNumbers()
    {
        var result = validator.ValidateRoomName("12345");
        Assert.IsFalse(result.isValid, "Название из одних цифр должно быть отклонено");
    }

    [Test]
    public void RoomValidator_RejectsRepeatingCharacters()
    {
        var result = validator.ValidateRoomName("Rooooom");
        Assert.IsFalse(result.isValid, "Название с повторяющимися символами должно быть отклонено");
    }

    [Test]
    public void RoomValidator_RejectsBannedWords()
    {
        var result = validator.ValidateRoomName("admin");
        Assert.IsFalse(result.isValid, "Запрещенное слово должно быть отклонено");
    }

    [Test]
    public void RoomValidator_RejectsNonLatinChars()
    {
        var result = validator.ValidateRoomName("Комната123");
        Assert.IsFalse(result.isValid, "Нелатинские символы должны быть отклонены");
    }

    [Test]
    public void RoomValidator_TrimWhitespace()
    {
        var result = validator.ValidateRoomName("  MyRoom  ");
        Assert.IsTrue(result.isValid, "Пробелы по краям должны быть обрезаны");
        Assert.AreEqual("MyRoom", result.sanitizedValue, "Очищенное значение не должно содержать пробелов");
    }

    [Test]
    public void RoomValidator_ValidatesNickname()
    {
        var result = validator.ValidateNickname("Player123");
        Assert.IsTrue(result.isValid, "Валидный никнейм должен быть принят");
    }

    [Test]
    public void RoomValidator_RejectsEmptyNickname()
    {
        var result = validator.ValidateNickname("");
        Assert.IsFalse(result.isValid, "Пустой никнейм должен быть отклонен");
    }

    [Test]
    public void RoomValidator_SanitizesInput()
    {
        string dirty = "Room@#$123";
        string clean = validator.SanitizeInput(dirty);

        Assert.IsFalse(clean.Contains("@"), "Спецсимволы должны быть удалены");
        Assert.IsFalse(clean.Contains("#"), "Спецсимволы должны быть удалены");
        Assert.IsTrue(clean.Contains("Room"), "Обычный текст должен остаться");
    }

    [Test]
    public void RoomValidator_GeneratesRandomName()
    {
        string randomName = validator.GenerateRandomRoomName();

        Assert.IsFalse(string.IsNullOrEmpty(randomName),
            "Случайное название не должно быть пустым");

        var result = validator.ValidateRoomName(randomName);
        Assert.IsTrue(result.isValid,
            "Случайное название должно быть валидным");
    }

    [Test]
    public void RoomValidator_ChecksUniqueness()
    {
        string[] existingRooms = { "Room1", "Room2", "Room3" };

        Assert.IsFalse(validator.IsRoomNameUnique("Room1", existingRooms),
            "Существующее название не должно быть уникальным");

        Assert.IsTrue(validator.IsRoomNameUnique("Room4", existingRooms),
            "Новое название должно быть уникальным");
    }

    [Test]
    public void RoomValidator_ExtractsTag()
    {
        var (tag, name) = validator.ExtractRoomTag("[RU] MyRoom");

        Assert.AreEqual("RU", tag, "Тег должен быть извлечен");
        Assert.AreEqual("MyRoom", name, "Название должно быть извлечено");
    }

    [Test]
    public void RoomValidator_HandlesNoTag()
    {
        var (tag, name) = validator.ExtractRoomTag("MyRoom");

        Assert.AreEqual("", tag, "Тег должен быть пустым");
        Assert.AreEqual("MyRoom", name, "Название должно остаться без изменений");
    }

    [Test]
    public void RoomValidator_RejectsSQLInjection()
    {
        var result = validator.ValidateRoomName("Room' OR '1'='1");
        Assert.IsFalse(result.isValid, "SQL инъекция должна быть отклонена");
    }

    [Test]
    public void RoomValidator_CaseInsensitiveBannedWords()
    {
        var result1 = validator.ValidateRoomName("ADMIN");
        var result2 = validator.ValidateRoomName("Admin");
        var result3 = validator.ValidateRoomName("admin");

        Assert.IsFalse(result1.isValid, "ADMIN должен быть отклонен");
        Assert.IsFalse(result2.isValid, "Admin должен быть отклонен");
        Assert.IsFalse(result3.isValid, "admin должен быть отклонен");
    }
}