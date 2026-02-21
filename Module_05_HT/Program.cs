using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

public sealed class ConfigurationManager
{
    // единственный экземпляр класса
    private static ConfigurationManager _instance;
    // объект для блокировки 
    private static readonly object _lock = new object();
    // хранилище настроек
    private Dictionary<string, string> _settings;

    // приватный конструктор
    private ConfigurationManager()
    {
        _settings = new Dictionary<string, string>();
        LoadSettingsFromFile(); 
    }

    // получение экземпляра 
    public static ConfigurationManager GetInstance()
    {
        if (_instance == null)
        {
            lock (_lock)
            {
                if (_instance == null)
                {
                    _instance = new ConfigurationManager();
                }
            }
        }
        return _instance;
    }

    // загрузка настроек из файла
    private void LoadSettingsFromFile()
    {
        if (File.Exists("settings.txt"))
        {
            foreach (var line in File.ReadAllLines("settings.txt"))
            {
                var parts = line.Split('=');
                if (parts.Length == 2)
                {
                    _settings[parts[0]] = parts[1];
                }
            }
        }
    }

    // получение значения настройки
    public string GetSetting(string key)
    {
        return _settings.ContainsKey(key) ? _settings[key] : null;
    }

    // установка значения настройки
    public void SetSetting(string key, string value)
    {
        _settings[key] = value;
    }

    // сохранение настроек в файл
    public void SaveSettingsToFile()
    {
        var lines = new List<string>();
        foreach (var key in _settings.Keys)
        {
            lines.Add($"{key}={_settings[key]}");
        }
        File.WriteAllLines("settings.txt", lines);
    }
}

class Program
{
    static void Main()
    {
        // получаем экземпляр ConfigurationManager
        var configManager = ConfigurationManager.GetInstance();

        // получаем и выводим настройку
        Console.WriteLine($"Theme: {configManager.GetSetting("Theme") ?? "Не найдена"}");

        // устанавливаем и сохраняем новую настройку
        configManager.SetSetting("Theme", "Dark");
        configManager.SaveSettingsToFile();

        // тестируем в многопоточном режиме
        Thread thread1 = new Thread(() => {
            ConfigurationManager.GetInstance().SetSetting("Language", "Russian");
        });

        Thread thread2 = new Thread(() => {
            ConfigurationManager.GetInstance().SetSetting("Language", "English");
        });

        thread1.Start();
        thread2.Start();
        thread1.Join();
        thread2.Join();

        Console.WriteLine($"Language: {configManager.GetSetting("Language")}");
    }
}