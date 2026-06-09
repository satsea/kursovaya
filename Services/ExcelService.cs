using System.Diagnostics;
using System.Globalization;
using AttendanceApp.Data;
using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;

namespace AttendanceApp.Services;

public record ImportResult(
    int Groups,
    int Students,
    int Subjects,
    int Teachers,
    int Lessons,
    int AttendanceRecords,
    TimeSpan Elapsed
);

public class ExcelImportException(string sheet, int row, string message)
    : Exception($"Ошибка импорта. Лист: {sheet}. Строка: {row}. Причина: {message}");

public class ExcelService(ApplicationDbContext db)
{
    public async Task<byte[]> ExportAsync()
    {
        using var workbook = new XLWorkbook();
        Write(
            workbook,
            "StudentGroups",
            ["StudentGroupId", "GroupName", "Course", "ProgramName", "Faculty"],
            await db.StudentGroups.AsNoTracking().ToListAsync(),
            x => [x.StudentGroupId, x.GroupName, x.Course, x.ProgramName, x.Faculty]
        );
        Write(
            workbook,
            "Students",
            [
                "StudentId",
                "LastName",
                "FirstName",
                "Patronymic",
                "StudentNumber",
                "BirthDate",
                "IsActive",
                "StudentGroupId",
            ],
            await db.Students.AsNoTracking().ToListAsync(),
            x =>
                [
                    x.StudentId,
                    x.LastName,
                    x.FirstName,
                    x.Patronymic,
                    x.StudentNumber,
                    x.BirthDate,
                    x.IsActive,
                    x.StudentGroupId,
                ]
        );
        Write(
            workbook,
            "Subjects",
            ["SubjectId", "SubjectName", "SubjectCode", "Hours"],
            await db.Subjects.AsNoTracking().ToListAsync(),
            x => [x.SubjectId, x.SubjectName, x.SubjectCode, x.Hours]
        );
        Write(
            workbook,
            "Teachers",
            ["TeacherId", "LastName", "FirstName", "Patronymic", "Position", "Department"],
            await db.Teachers.AsNoTracking().ToListAsync(),
            x => [x.TeacherId, x.LastName, x.FirstName, x.Patronymic, x.Position, x.Department]
        );
        Write(
            workbook,
            "Lessons",
            [
                "LessonId",
                "LessonDate",
                "LessonType",
                "Topic",
                "PairNumber",
                "StudentGroupId",
                "SubjectId",
                "TeacherId",
            ],
            await db.Lessons.AsNoTracking().ToListAsync(),
            x =>
                [
                    x.LessonId,
                    x.LessonDate,
                    x.LessonType,
                    x.Topic,
                    x.PairNumber,
                    x.StudentGroupId,
                    x.SubjectId,
                    x.TeacherId,
                ]
        );
        Write(
            workbook,
            "AttendanceRecords",
            ["AttendanceRecordId", "LessonId", "StudentId", "Status", "Comment"],
            await db.AttendanceRecords.AsNoTracking().ToListAsync(),
            x => [x.AttendanceRecordId, x.LessonId, x.StudentId, x.Status, x.Comment]
        );
        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<ImportResult> ImportAsync(Stream stream)
    {
        var watch = Stopwatch.StartNew();
        using var workbook = new XLWorkbook(stream);
        await using var transaction = await db.Database.BeginTransactionAsync();
        try
        {
            var groups = Read(
                workbook,
                "StudentGroups",
                ["StudentGroupId", "GroupName", "Course", "ProgramName", "Faculty"]
            );
            var groupMap = new Dictionary<int, int>();
            foreach (var r in groups)
            {
                var e = new StudentGroup
                {
                    GroupName = Text(r, "GroupName"),
                    Course = Int(r, "Course"),
                    ProgramName = Optional(r, "ProgramName"),
                    Faculty = Optional(r, "Faculty"),
                };
                db.Add(e);
                await db.SaveChangesAsync();
                groupMap[Int(r, "StudentGroupId")] = e.StudentGroupId;
            }
            var subjects = Read(
                workbook,
                "Subjects",
                ["SubjectId", "SubjectName", "SubjectCode", "Hours"]
            );
            var subjectMap = new Dictionary<int, int>();
            foreach (var r in subjects)
            {
                var e = new Subject
                {
                    SubjectName = Text(r, "SubjectName"),
                    SubjectCode = Optional(r, "SubjectCode"),
                    Hours = Int(r, "Hours"),
                };
                db.Add(e);
                await db.SaveChangesAsync();
                subjectMap[Int(r, "SubjectId")] = e.SubjectId;
            }
            var teachers = Read(
                workbook,
                "Teachers",
                ["TeacherId", "LastName", "FirstName", "Patronymic", "Position", "Department"]
            );
            var teacherMap = new Dictionary<int, int>();
            foreach (var r in teachers)
            {
                var e = new Teacher
                {
                    LastName = Text(r, "LastName"),
                    FirstName = Text(r, "FirstName"),
                    Patronymic = Optional(r, "Patronymic"),
                    Position = Optional(r, "Position"),
                    Department = Optional(r, "Department"),
                };
                db.Add(e);
                await db.SaveChangesAsync();
                teacherMap[Int(r, "TeacherId")] = e.TeacherId;
            }
            var students = Read(
                workbook,
                "Students",
                [
                    "StudentId",
                    "LastName",
                    "FirstName",
                    "Patronymic",
                    "StudentNumber",
                    "BirthDate",
                    "IsActive",
                    "StudentGroupId",
                ]
            );
            var studentMap = new Dictionary<int, int>();
            foreach (var r in students)
            {
                var e = new Student
                {
                    LastName = Text(r, "LastName"),
                    FirstName = Text(r, "FirstName"),
                    Patronymic = Optional(r, "Patronymic"),
                    StudentNumber = Text(r, "StudentNumber"),
                    BirthDate = Date(r, "BirthDate"),
                    IsActive = Bool(r, "IsActive"),
                    StudentGroupId = Map(r, "StudentGroupId", groupMap),
                };
                db.Add(e);
                await db.SaveChangesAsync();
                studentMap[Int(r, "StudentId")] = e.StudentId;
            }
            var lessons = Read(
                workbook,
                "Lessons",
                [
                    "LessonId",
                    "LessonDate",
                    "LessonType",
                    "Topic",
                    "PairNumber",
                    "StudentGroupId",
                    "SubjectId",
                    "TeacherId",
                ]
            );
            var lessonMap = new Dictionary<int, int>();
            foreach (var r in lessons)
            {
                var e = new Lesson
                {
                    LessonDate = Date(r, "LessonDate") ?? throw Error(r, "обязательная дата пуста"),
                    LessonType = Text(r, "LessonType"),
                    Topic = Optional(r, "Topic"),
                    PairNumber = Int(r, "PairNumber"),
                    StudentGroupId = Map(r, "StudentGroupId", groupMap),
                    SubjectId = Map(r, "SubjectId", subjectMap),
                    TeacherId = Map(r, "TeacherId", teacherMap),
                };
                db.Add(e);
                await db.SaveChangesAsync();
                lessonMap[Int(r, "LessonId")] = e.LessonId;
            }
            var records = Read(
                workbook,
                "AttendanceRecords",
                ["AttendanceRecordId", "LessonId", "StudentId", "Status", "Comment"]
            );
            foreach (var r in records)
            {
                var status = Text(r, "Status");
                if (!AttendanceStatuses.IsValid(status))
                    throw Error(r, $"недопустимый статус: {status}");
                db.Add(
                    new AttendanceRecord
                    {
                        LessonId = Map(r, "LessonId", lessonMap),
                        StudentId = Map(r, "StudentId", studentMap),
                        Status = status,
                        Comment = Optional(r, "Comment"),
                    }
                );
            }
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
            watch.Stop();
            return new(
                groups.Count,
                students.Count,
                subjects.Count,
                teachers.Count,
                lessons.Count,
                records.Count,
                watch.Elapsed
            );
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    private static void Write<T>(
        XLWorkbook w,
        string name,
        string[] headers,
        IEnumerable<T> rows,
        Func<T, object?[]> values
    )
    {
        var s = w.Worksheets.Add(name);
        for (var i = 0; i < headers.Length; i++)
            s.Cell(1, i + 1).Value = headers[i];
        var row = 2;
        foreach (var item in rows)
        {
            var cells = values(item);
            for (var i = 0; i < cells.Length; i++)
                s.Cell(row, i + 1).Value = XLCellValue.FromObject(cells[i]);
            row++;
        }
        s.Columns().AdjustToContents();
    }

    private sealed record Row(string Sheet, int Number, Dictionary<string, string> Values);

    private static List<Row> Read(XLWorkbook w, string name, string[] required)
    {
        var s =
            w.Worksheets.FirstOrDefault(x => x.Name == name)
            ?? throw new ExcelImportException(name, 1, "лист не найден");
        var headers = s.Row(1)
            .CellsUsed()
            .ToDictionary(x => x.GetString().Trim(), x => x.Address.ColumnNumber);
        foreach (var h in required)
            if (!headers.ContainsKey(h))
                throw new ExcelImportException(name, 1, $"не найден столбец {h}");
        return s.RowsUsed()
            .Skip(1)
            .Where(x => !x.IsEmpty())
            .Select(x => new Row(
                name,
                x.RowNumber(),
                headers.ToDictionary(h => h.Key, h => x.Cell(h.Value).GetFormattedString().Trim())
            ))
            .ToList();
    }

    private static string Text(Row r, string key) =>
        string.IsNullOrWhiteSpace(r.Values[key])
            ? throw Error(r, $"столбец {key} пуст")
            : r.Values[key];

    private static string? Optional(Row r, string key) =>
        string.IsNullOrWhiteSpace(r.Values[key]) ? null : r.Values[key];

    private static int Int(Row r, string key) =>
        int.TryParse(r.Values[key], out var value)
            ? value
            : throw Error(r, $"{key} не является целым числом");

    private static bool Bool(Row r, string key) =>
        bool.TryParse(r.Values[key], out var value)
            ? value
            : throw Error(r, $"{key} не является логическим значением");

    private static DateTime? Date(Row r, string key) =>
        string.IsNullOrWhiteSpace(r.Values[key]) ? null
        : DateTime.TryParse(
            r.Values[key],
            CultureInfo.CurrentCulture,
            DateTimeStyles.None,
            out var value
        )
            ? value
        : throw Error(r, $"{key} не является датой");

    private static int Map(Row r, string key, Dictionary<int, int> map)
    {
        var old = Int(r, key);
        return map.TryGetValue(old, out var value)
            ? value
            : throw Error(r, $"не найден {key} = {old} в импортируемых данных");
    }

    private static ExcelImportException Error(Row r, string message) =>
        new(r.Sheet, r.Number, message);
}
