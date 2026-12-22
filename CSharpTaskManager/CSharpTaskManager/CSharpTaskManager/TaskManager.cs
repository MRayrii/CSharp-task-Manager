using System.Text.Json;

namespace CSharpTaskManager;

public class TaskManager
{
    private readonly List<TaskItem> _tasks = new();
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "tasks.json");

    public void AddTask(string? title, string? description)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("Görev başlığı boş bırakılamaz.");
            return;
        }

        int nextId = _tasks.Count == 0 ? 1 : _tasks.Max(t => t.Id) + 1;

        _tasks.Add(new TaskItem
        {
            Id = nextId,
            Title = title.Trim(),
            Description = description?.Trim() ?? string.Empty
        });

        Save();
        Console.WriteLine("Görev başarıyla eklendi.");
    }

    public void ListTasks()
    {
        if (_tasks.Count == 0)
        {
            Console.WriteLine("Henüz kayıtlı görev bulunmuyor.");
            return;
        }

        Console.WriteLine("\n--- GÖREV LİSTESİ ---");
        foreach (var task in _tasks.OrderBy(t => t.Id))
        {
            string status = task.IsCompleted ? "Tamamlandı" : "Devam ediyor";
            Console.WriteLine($"ID: {task.Id} | {task.Title} | {status}");
            Console.WriteLine($"Açıklama: {task.Description}");
            Console.WriteLine($"Oluşturulma: {task.CreatedAt:g}\n");
        }
    }

    public void CompleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null)
        {
            Console.WriteLine("Bu ID ile görev bulunamadı.");
            return;
        }

        task.IsCompleted = true;
        Save();
        Console.WriteLine("Görev tamamlandı olarak işaretlendi.");
    }

    public void DeleteTask(int id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task is null)
        {
            Console.WriteLine("Bu ID ile görev bulunamadı.");
            return;
        }

        _tasks.Remove(task);
        Save();
        Console.WriteLine("Görev silindi.");
    }

    public void SearchTasks(string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            Console.WriteLine("Arama kelimesi boş olamaz.");
            return;
        }

        var results = _tasks.Where(t =>
            t.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

        if (results.Count == 0)
        {
            Console.WriteLine("Aramanızla eşleşen görev bulunamadı.");
            return;
        }

        foreach (var task in results)
            Console.WriteLine($"{task.Id} - {task.Title} [{(task.IsCompleted ? "Tamamlandı" : "Devam ediyor")}]");
    }

    public void Load()
    {
        if (!File.Exists(_filePath))
            return;

        try
        {
            string json = File.ReadAllText(_filePath);
            var savedTasks = JsonSerializer.Deserialize<List<TaskItem>>(json);
            if (savedTasks is not null)
                _tasks.AddRange(savedTasks);
        }
        catch (JsonException)
        {
            Console.WriteLine("Kayıt dosyası okunamadı. Yeni listeyle devam ediliyor.");
        }
    }

    public void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(_tasks, options);
        File.WriteAllText(_filePath, json);
    }
}
