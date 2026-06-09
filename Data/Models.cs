using System.ComponentModel.DataAnnotations;

namespace AttendanceApp.Data;

public class StudentGroup
{
    public int StudentGroupId { get; set; }

    [Required, StringLength(50), Display(Name = "Название группы")]
    public string GroupName { get; set; } = string.Empty;

    [Range(1, 6), Display(Name = "Курс")]
    public int Course { get; set; } = 1;

    [StringLength(150), Display(Name = "Направление подготовки")]
    public string? ProgramName { get; set; }

    [StringLength(100), Display(Name = "Факультет")]
    public string? Faculty { get; set; }
    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}

public class Student
{
    public int StudentId { get; set; }

    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Фамилия")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Имя")]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100), Display(Name = "Отчество")]
    public string? Patronymic { get; set; }

    [Required, StringLength(30), Display(Name = "Номер зачётной книжки")]
    public string StudentNumber { get; set; } = string.Empty;

    [Display(Name = "Дата рождения")]
    public DateTime? BirthDate { get; set; }

    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;
    public int StudentGroupId { get; set; }

    [Display(Name = "Группа")]
    public virtual StudentGroup? StudentGroup { get; set; }

    [Display(Name = "Аккаунт пользователя")]
    public string? ApplicationUserId { get; set; }
    public virtual ApplicationUser? ApplicationUser { get; set; }
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } =
        new List<AttendanceRecord>();
    public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();
}

public class Subject
{
    public int SubjectId { get; set; }

    [Required, StringLength(150), Display(Name = "Дисциплина")]
    public string SubjectName { get; set; } = string.Empty;

    [StringLength(30), Display(Name = "Код дисциплины")]
    public string? SubjectCode { get; set; }

    [Range(0, 1000), Display(Name = "Количество часов")]
    public int Hours { get; set; }
    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
}

public class Teacher
{
    public int TeacherId { get; set; }

    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Фамилия")]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 2), Display(Name = "Имя")]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100), Display(Name = "Отчество")]
    public string? Patronymic { get; set; }

    [StringLength(100), Display(Name = "Должность")]
    public string? Position { get; set; }

    [StringLength(100), Display(Name = "Кафедра")]
    public string? Department { get; set; }

    [Display(Name = "Аккаунт пользователя")]
    public string? ApplicationUserId { get; set; }
    public virtual ApplicationUser? ApplicationUser { get; set; }
    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();
    public string FullName => $"{LastName} {FirstName} {Patronymic}".Trim();
}

public class Lesson
{
    public int LessonId { get; set; }

    [Display(Name = "Дата занятия")]
    public DateTime LessonDate { get; set; } = DateTime.Today;

    [Required, StringLength(50), Display(Name = "Тип занятия")]
    public string LessonType { get; set; } = "Лекция";

    [StringLength(250), Display(Name = "Тема занятия")]
    public string? Topic { get; set; }

    [Range(1, 12), Display(Name = "Номер пары")]
    public int PairNumber { get; set; } = 1;
    public int StudentGroupId { get; set; }

    [Display(Name = "Группа")]
    public virtual StudentGroup? StudentGroup { get; set; }
    public int SubjectId { get; set; }

    [Display(Name = "Дисциплина")]
    public virtual Subject? Subject { get; set; }
    public int TeacherId { get; set; }

    [Display(Name = "Преподаватель")]
    public virtual Teacher? Teacher { get; set; }
    public virtual ICollection<AttendanceRecord> AttendanceRecords { get; set; } =
        new List<AttendanceRecord>();
}

public class AttendanceRecord
{
    public int AttendanceRecordId { get; set; }
    public int LessonId { get; set; }

    [Display(Name = "Занятие")]
    public virtual Lesson? Lesson { get; set; }
    public int StudentId { get; set; }

    [Display(Name = "Студент")]
    public virtual Student? Student { get; set; }

    [Required, StringLength(30), Display(Name = "Статус")]
    public string Status { get; set; } = AttendanceStatuses.Present;

    [StringLength(250), Display(Name = "Комментарий")]
    public string? Comment { get; set; }
}

public static class AttendanceStatuses
{
    public const string Present = "Присутствовал";
    public const string Absent = "Отсутствовал";
    public const string Late = "Опоздал";
    public const string Excused = "Уважительная причина";
    public const string Remote = "Дистанционно";
    public static readonly string[] All = [Present, Absent, Late, Excused, Remote];

    public static bool IsValid(string value) => All.Contains(value);

    public static bool CountsAsAttendance(string value) => value is Present or Excused or Remote;
}
