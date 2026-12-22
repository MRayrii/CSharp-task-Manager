using StudentInformationSystem;

var manager = new StudentManager();
manager.Load();

while (true)
{
    Console.Clear();
    Console.WriteLine("====================================");
    Console.WriteLine("      ÖĞRENCİ BİLGİ SİSTEMİ");
    Console.WriteLine("====================================");
    Console.WriteLine("1 - Öğrencileri listele");
    Console.WriteLine("2 - Öğrenci ekle");
    Console.WriteLine("3 - Öğrenciye not ekle");
    Console.WriteLine("4 - Öğrenci ara");
    Console.WriteLine("5 - Öğrenci sil");
    Console.WriteLine("0 - Çıkış");
    Console.Write("\nSeçiminiz: ");

    switch (Console.ReadLine())
    {
        case "1":
            manager.ListStudents();
            break;
        case "2":
            Console.Write("Ad soyad: ");
            string? name = Console.ReadLine();
            Console.Write("Bölüm: ");
            string? department = Console.ReadLine();
            manager.AddStudent(name, department);
            break;
        case "3":
            Console.Write("Öğrenci numarası: ");
            if (int.TryParse(Console.ReadLine(), out int studentId))
            {
                Console.Write("Not (0-100): ");
                if (double.TryParse(Console.ReadLine(), out double grade))
                    manager.AddGrade(studentId, grade);
                else
                    Console.WriteLine("Geçerli bir not giriniz.");
            }
            else Console.WriteLine("Geçerli bir öğrenci numarası giriniz.");
            break;
        case "4":
            Console.Write("Ad veya bölüm: ");
            manager.Search(Console.ReadLine());
            break;
        case "5":
            Console.Write("Silinecek öğrenci numarası: ");
            if (int.TryParse(Console.ReadLine(), out int deleteId))
                manager.DeleteStudent(deleteId);
            else
                Console.WriteLine("Geçerli bir öğrenci numarası giriniz.");
            break;
        case "0":
            Console.WriteLine("Programdan çıkılıyor...");
            return;
        default:
            Console.WriteLine("Geçersiz seçim.");
            break;
    }

    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
    Console.ReadKey();
}
