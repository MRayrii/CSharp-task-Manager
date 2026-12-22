namespace StudentInformationSystem;

public class Student
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public List<double> Grades { get; set; } = new();

    public double? Average => Grades.Count == 0 ? null : Grades.Average();
    public bool? IsPassing => Average is null ? null : Average >= 50;
}
