using CSharpTaskManager;

var manager = new TaskManager();
manager.Load();

while (true)
{
    Console.Clear();
    Console.WriteLine("================================");
    Console.WriteLine("       C# TASK MANAGER");
    Console.WriteLine("================================");
    Console.WriteLine("1 - Görevleri listele");
    Console.WriteLine("2 - Yeni görev ekle");
    Console.WriteLine("3 - Görevi tamamlandı yap");
    Console.WriteLine("4 - Görev sil");
    Console.WriteLine("5 - Görev ara");
    Console.WriteLine("0 - Çıkış");
    Console.Write("\nSeçiminiz: ");

    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            manager.ListTasks();
            break;
        case "2":
            Console.Write("Görev başlığı: ");
            var title = Console.ReadLine();
            Console.Write("Açıklama: ");
            var description = Console.ReadLine();
            manager.AddTask(title, description);
            break;
        case "3":
            Console.Write("Tamamlanacak görev ID: ");
            if (int.TryParse(Console.ReadLine(), out int completeId))
                manager.CompleteTask(completeId);
            else
                Console.WriteLine("Geçerli bir ID giriniz.");
            break;
        case "4":
            Console.Write("Silinecek görev ID: ");
            if (int.TryParse(Console.ReadLine(), out int deleteId))
                manager.DeleteTask(deleteId);
            else
                Console.WriteLine("Geçerli bir ID giriniz.");
            break;
        case "5":
            Console.Write("Aranacak kelime: ");
            manager.SearchTasks(Console.ReadLine());
            break;
        case "0":
            manager.Save();
            Console.WriteLine("Veriler kaydedildi. Görüşmek üzere!");
            return;
        default:
            Console.WriteLine("Geçersiz seçim.");
            break;
    }

    Console.WriteLine("\nDevam etmek için bir tuşa basın...");
    Console.ReadKey();
}
