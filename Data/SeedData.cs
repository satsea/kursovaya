using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AttendanceApp.Data;

public static class SeedData
{
    private const string SeedPassword = "Password123!";

    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await db.Database.MigrateAsync();

        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        foreach (var role in new[] { "Administrator", "Teacher", "Student" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        await EnsureUser(
            userManager,
            "admin@mail.com",
            "Админов",
            "Администратор",
            "Administrator"
        );
        var teacherUser = await EnsureUser(
            userManager,
            "teacher@mail.com",
            "Иванов",
            "Сергей",
            "Teacher"
        );
        var teacherUser2 = await EnsureUser(
            userManager,
            "teacher2@mail.com",
            "Петрова",
            "Анна",
            "Teacher"
        );
        var studentUser = await EnsureUser(
            userManager,
            "student@mail.com",
            "Сидоров",
            "Иван",
            "Student"
        );
        var studentUser2 = await EnsureUser(
            userManager,
            "student2@mail.com",
            "Кузнецова",
            "Мария",
            "Student"
        );

        if (!await db.StudentGroups.AnyAsync())
        {
            db.StudentGroups.AddRange(
                new StudentGroup
                {
                    GroupName = "ИВТ-21",
                    Course = 2,
                    ProgramName = "Информатика и вычислительная техника",
                    Faculty = "Информатики",
                },
                new StudentGroup
                {
                    GroupName = "ПИ-31",
                    Course = 3,
                    ProgramName = "Прикладная информатика",
                    Faculty = "Информатики",
                },
                new StudentGroup
                {
                    GroupName = "ИС-22",
                    Course = 2,
                    ProgramName = "Информационные системы",
                    Faculty = "Информатики",
                },
                new StudentGroup
                {
                    GroupName = "КБ-11",
                    Course = 1,
                    ProgramName = "Кибербезопасность",
                    Faculty = "Информационной безопасности",
                },
                new StudentGroup
                {
                    GroupName = "АД-41",
                    Course = 4,
                    ProgramName = "Анализ данных",
                    Faculty = "Математики",
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Subjects.AnyAsync())
        {
            db.Subjects.AddRange(
                new Subject
                {
                    SubjectName = "Базы данных",
                    SubjectCode = "БД",
                    Hours = 72,
                },
                new Subject
                {
                    SubjectName = "Web-разработка",
                    SubjectCode = "WEB",
                    Hours = 72,
                },
                new Subject
                {
                    SubjectName = "Объектно-ориентированное программирование",
                    SubjectCode = "ООП",
                    Hours = 108,
                },
                new Subject
                {
                    SubjectName = "Алгоритмы и структуры данных",
                    SubjectCode = "АСД",
                    Hours = 96,
                },
                new Subject
                {
                    SubjectName = "Компьютерные сети",
                    SubjectCode = "КС",
                    Hours = 72,
                },
                new Subject
                {
                    SubjectName = "Машинное обучение",
                    SubjectCode = "ML",
                    Hours = 90,
                },
                new Subject
                {
                    SubjectName = "Информационная безопасность",
                    SubjectCode = "ИБ",
                    Hours = 80,
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Teachers.AnyAsync())
        {
            db.Teachers.AddRange(
                new Teacher
                {
                    LastName = "Иванов",
                    FirstName = "Сергей",
                    Patronymic = "Петрович",
                    Department = "Информационных систем",
                    Position = "Доцент",
                    ApplicationUserId = teacherUser.Id,
                },
                new Teacher
                {
                    LastName = "Петрова",
                    FirstName = "Анна",
                    Patronymic = "Игоревна",
                    Department = "Программной инженерии",
                    Position = "Старший преподаватель",
                    ApplicationUserId = teacherUser2.Id,
                },
                new Teacher
                {
                    LastName = "Николаев",
                    FirstName = "Дмитрий",
                    Patronymic = "Олегович",
                    Department = "Компьютерных сетей",
                    Position = "Профессор",
                },
                new Teacher
                {
                    LastName = "Соколова",
                    FirstName = "Елена",
                    Patronymic = "Викторовна",
                    Department = "Анализа данных",
                    Position = "Доцент",
                }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Students.AnyAsync())
        {
            var groups = await db.StudentGroups.ToDictionaryAsync(x => x.GroupName);
            var students = new[]
            {
                Student("Сидоров", "Иван", "Андреевич", "ЗК-001", "ИВТ-21", studentUser.Id),
                Student("Кузнецова", "Мария", "Сергеевна", "ЗК-002", "ИВТ-21", studentUser2.Id),
                Student("Смирнов", "Павел", "Олегович", "ЗК-003", "ИВТ-21"),
                Student("Волкова", "Дарья", "Ильинична", "ЗК-004", "ИВТ-21"),
                Student("Морозов", "Артём", "Денисович", "ЗК-005", "ИВТ-21"),
                Student("Фёдорова", "Алина", "Павловна", "ЗК-006", "ИВТ-21"),
                Student("Орлов", "Максим", "Владимирович", "ЗК-007", "ПИ-31"),
                Student("Лебедева", "Екатерина", "Романовна", "ЗК-008", "ПИ-31"),
                Student("Новиков", "Георгий", "Алексеевич", "ЗК-009", "ПИ-31"),
                Student("Михайлова", "Полина", "Дмитриевна", "ЗК-010", "ПИ-31"),
                Student("Козлов", "Матвей", "Игоревич", "ЗК-011", "ПИ-31"),
                Student("Зайцева", "Вера", "Андреевна", "ЗК-012", "ПИ-31"),
                Student("Васильев", "Никита", "Сергеевич", "ЗК-013", "ИС-22"),
                Student("Павлова", "София", "Артёмовна", "ЗК-014", "ИС-22"),
                Student("Семёнов", "Руслан", "Олегович", "ЗК-015", "ИС-22"),
                Student("Егорова", "Ксения", "Петровна", "ЗК-016", "ИС-22"),
                Student("Григорьев", "Даниил", "Максимович", "ЗК-017", "ИС-22"),
                Student("Степанова", "Валерия", "Ивановна", "ЗК-018", "ИС-22"),
                Student("Белов", "Михаил", "Николаевич", "ЗК-019", "КБ-11"),
                Student("Комарова", "Анастасия", "Евгеньевна", "ЗК-020", "КБ-11"),
                Student("Андреев", "Кирилл", "Викторович", "ЗК-021", "КБ-11"),
                Student("Макарова", "Юлия", "Романовна", "ЗК-022", "КБ-11"),
                Student("Романов", "Тимофей", "Павлович", "ЗК-023", "КБ-11"),
                Student("Назарова", "Милана", "Денисовна", "ЗК-024", "КБ-11"),
                Student("Титов", "Лев", "Александрович", "ЗК-025", "АД-41"),
                Student("Жукова", "Виктория", "Станиславовна", "ЗК-026", "АД-41"),
                Student("Борисов", "Егор", "Валерьевич", "ЗК-027", "АД-41"),
                Student("Соловьёва", "Надежда", "Михайловна", "ЗК-028", "АД-41"),
                Student("Крылов", "Алексей", "Юрьевич", "ЗК-029", "АД-41"),
                Student("Гусева", "Таисия", "Олеговна", "ЗК-030", "АД-41"),
            };

            foreach (var student in students)
            {
                student.StudentGroupId = groups[student.StudentGroup!.GroupName].StudentGroupId;
                student.StudentGroup = null;
            }

            db.Students.AddRange(students);
            await db.SaveChangesAsync();
        }

        if (!await db.Lessons.AnyAsync())
        {
            var groups = await db.StudentGroups.ToDictionaryAsync(x => x.GroupName);
            var subjects = await db.Subjects.ToDictionaryAsync(x => x.SubjectName);
            var teachers = await db.Teachers.ToListAsync();
            var plans = new[]
            {
                Plan("ИВТ-21", "Базы данных", "Иванов", "Лекция", "Нормализация данных"),
                Plan("ИВТ-21", "Web-разработка", "Петрова", "Практика", "Компоненты Blazor"),
                Plan("ПИ-31", "Машинное обучение", "Соколова", "Лекция", "Классификация"),
                Plan("ПИ-31", "Базы данных", "Иванов", "Практика", "SQL-запросы"),
                Plan("ИС-22", "Алгоритмы и структуры данных", "Петрова", "Лабораторная", "Графы"),
                Plan("ИС-22", "Компьютерные сети", "Николаев", "Лекция", "Маршрутизация"),
                Plan("КБ-11", "Информационная безопасность", "Николаев", "Лекция", "Модели угроз"),
                Plan("КБ-11", "Компьютерные сети", "Николаев", "Практика", "Сетевые протоколы"),
                Plan("АД-41", "Машинное обучение", "Соколова", "Практика", "Оценка моделей"),
                Plan(
                    "АД-41",
                    "Алгоритмы и структуры данных",
                    "Петрова",
                    "Лекция",
                    "Динамическое программирование"
                ),
            };

            var startDate = DateTime.Today.AddDays(-42);
            var pairNumber = 1;
            foreach (var week in Enumerable.Range(0, 6))
            {
                foreach (var plan in plans)
                {
                    var teacher = teachers.Single(x => x.LastName == plan.TeacherLastName);
                    db.Lessons.Add(
                        new Lesson
                        {
                            LessonDate = startDate.AddDays(week * 7 + pairNumber % 5),
                            LessonType = plan.Type,
                            Topic = $"{plan.Topic}: неделя {week + 1}",
                            PairNumber = pairNumber % 6 + 1,
                            StudentGroupId = groups[plan.GroupName].StudentGroupId,
                            SubjectId = subjects[plan.SubjectName].SubjectId,
                            TeacherId = teacher.TeacherId,
                        }
                    );
                    pairNumber++;
                }
            }

            await db.SaveChangesAsync();
        }

        if (!await db.AttendanceRecords.AnyAsync())
        {
            var lessons = await db.Lessons.OrderBy(x => x.LessonDate).ToListAsync();
            var studentsByGroup = await db
                .Students.Where(x => x.IsActive)
                .GroupBy(x => x.StudentGroupId)
                .ToDictionaryAsync(x => x.Key, x => x.OrderBy(s => s.StudentNumber).ToList());

            foreach (var lesson in lessons)
            {
                var students = studentsByGroup[lesson.StudentGroupId];
                foreach (var student in students)
                {
                    db.AttendanceRecords.Add(
                        new AttendanceRecord
                        {
                            LessonId = lesson.LessonId,
                            StudentId = student.StudentId,
                            Status = StatusFor(lesson.LessonId, student.StudentId),
                            Comment = CommentFor(lesson.LessonId, student.StudentId),
                        }
                    );
                }
            }

            await db.SaveChangesAsync();
        }
    }

    private static Student Student(
        string lastName,
        string firstName,
        string patronymic,
        string number,
        string groupName,
        string? userId = null
    )
    {
        return new Student
        {
            LastName = lastName,
            FirstName = firstName,
            Patronymic = patronymic,
            StudentNumber = number,
            StudentGroup = new StudentGroup { GroupName = groupName },
            ApplicationUserId = userId,
            BirthDate = new DateTime(2004, 1, 1).AddDays(number[^2..].GetHashCode() % 900),
            IsActive = true,
        };
    }

    private static LessonPlan Plan(
        string groupName,
        string subjectName,
        string teacherLastName,
        string type,
        string topic
    )
    {
        return new LessonPlan(groupName, subjectName, teacherLastName, type, topic);
    }

    private static string StatusFor(int lessonId, int studentId)
    {
        var seed = Math.Abs((lessonId * 31 + studentId * 17) % 100);
        return seed switch
        {
            < 8 => AttendanceStatuses.Absent,
            < 16 => AttendanceStatuses.Late,
            < 22 => AttendanceStatuses.Excused,
            < 28 => AttendanceStatuses.Remote,
            _ => AttendanceStatuses.Present,
        };
    }

    private static string? CommentFor(int lessonId, int studentId)
    {
        var seed = Math.Abs((lessonId * 13 + studentId * 19) % 100);
        return seed switch
        {
            < 5 => "Предупреждён старостой",
            >= 5 and < 10 => "Отработать на следующем занятии",
            _ => null,
        };
    }

    private static async Task<ApplicationUser> EnsureUser(
        UserManager<ApplicationUser> manager,
        string email,
        string lastName,
        string firstName,
        string role
    )
    {
        var user = await manager.FindByEmailAsync(email);
        if (user is null)
        {
            user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                LastName = lastName,
                FirstName = firstName,
            };
            var result = await manager.CreateAsync(user, SeedPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException(
                    string.Join("; ", result.Errors.Select(x => x.Description))
                );
            }
        }

        if (!await manager.IsInRoleAsync(user, role))
        {
            await manager.AddToRoleAsync(user, role);
        }

        return user;
    }

    private sealed record LessonPlan(
        string GroupName,
        string SubjectName,
        string TeacherLastName,
        string Type,
        string Topic
    );
}
