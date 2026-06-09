using AttendanceApp.Data;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AttendanceApp.Services;

public class ApplicationAccessService(
    AuthenticationStateProvider stateProvider,
    UserManager<ApplicationUser> userManager,
    ApplicationDbContext db
)
{
    public async Task<ApplicationUser?> GetUserAsync()
    {
        var state = await stateProvider.GetAuthenticationStateAsync();
        return state.User.Identity?.IsAuthenticated == true
            ? await userManager.GetUserAsync(state.User)
            : null;
    }

    public async Task<bool> IsAdminAsync() => await IsInRoleAsync("Administrator");

    public async Task<bool> IsTeacherAsync() => await IsInRoleAsync("Teacher");

    public async Task<bool> IsInRoleAsync(string role)
    {
        var state = await stateProvider.GetAuthenticationStateAsync();
        return state.User.IsInRole(role);
    }

    public async Task<Teacher?> GetTeacherAsync()
    {
        var user = await GetUserAsync();
        return user is null
            ? null
            : await db.Teachers.FirstOrDefaultAsync(x => x.ApplicationUserId == user.Id);
    }

    public async Task<Student?> GetStudentAsync()
    {
        var user = await GetUserAsync();
        return user is null
            ? null
            : await db.Students.FirstOrDefaultAsync(x => x.ApplicationUserId == user.Id);
    }

    public async Task<bool> CanManageLessonAsync(Lesson lesson)
    {
        if (await IsAdminAsync())
            return true;
        var teacher = await GetTeacherAsync();
        return teacher is not null && lesson.TeacherId == teacher.TeacherId;
    }
}
