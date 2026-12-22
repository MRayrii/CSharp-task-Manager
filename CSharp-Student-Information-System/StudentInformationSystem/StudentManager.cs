using System.Text.Json;

namespace StudentInformationSystem;

public class StudentManager
{
    private readonly List<Student> _students = new();
    private readonly string _filePath = Path.Combine(AppContext.BaseDirectory, "students.json");

    public void Load()
    {
        if (!File.Exists(_filePath)) return;

        try
        {
            var json = File.ReadAllText(_filePath);
            var data = JsonSerializer.Deserialize<List<Student>>(json);
            if (data is not null) _students.AddRange(data);
        }
        catch (JsonException)
        {
            Console.WriteLine("Kayıt dosyası okunamadı. Boş listeyle devam ediliyor.");
        }
    }

    public void AddStudent(string? fullName, string? department)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(department))
        {
            Console.WriteLine("Ad soyad ve bölüm boş bırakılamaz.");
            return;
        }

        int id = _students.Count == 0 ? 1 : _students.Max(s => s.Id) + 1;
        _students.Add(new Student { Id = id, FullName = fullName.Trim(), Department = department.Trim() });
        Save();
        Console.WriteLine($"Öğrenci eklendi. Öğrenci numarası: {id}");
    }

    public void ListStudents()
    {
        if (_students.Count == 0)
        {
            Console.WriteLine("Kayıtlı öğrenci bulunamadı.");
            return;
        }

        Console.WriteLine("\n--- ÖĞRENCİ LİSTESİ ---");
        foreach (var student in _students.OrderBy(s => s.Id))
        {
            string average = student.Average?.ToString("0.00") ?? "Not girilmedi";
            string status = student.IsPassing is null ? "Belirsiz" : student.IsPassing.Value ? "Geçti" : "Kaldı";
            Console.WriteLine($"No: {student.Id} | {student.FullName} | {student.Department} | Ortalama: {average} | Durum: {status}");
        }
    }

    public void AddGrade(int id, double grade)
    {
        if (grade < 0 || grade > 100)
        {
            Console.WriteLine("Not 0 ile 100 arasında olmalıdır.");
            return;
        }

        var student = FindById(id);
        if (student is null)
        {
            Console.WriteLine("Öğrenci bulunamadı.");
            return;
        }

        student.Grades.Add(grade);
        Save();
        Console.WriteLine("Not başarıyla eklendi.");
    }

    public void Search(string? keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            Console.WriteLine("Arama ifadesi boş olamaz.");
            return;
        }

        var results = _students.Where(s =>
            s.FullName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            s.Department.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();

        if (results.Count == 0)
        {
            Console.WriteLine("Eşleşen öğrenci bulunamadı.");
            return;
        }

        foreach (var student in results)
            Console.WriteLine($"{student.Id} - {student.FullName} ({student.Department})");
    }

    public void DeleteStudent(int id)
    {
        var student = FindById(id);
        if (student is null)
        {
            Console.WriteLine("Öğrenci bulunamadı.");
            return;
        }

        _students.Remove(student);
        Save();
        Console.WriteLine("Öğrenci silindi.");
    }

    private Student? FindById(int id) => _students.FirstOrDefault(s => s.Id == id);

    private void Save()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        File.WriteAllText(_filePath, JsonSerializer.Serialize(_students, options));
    }
}
