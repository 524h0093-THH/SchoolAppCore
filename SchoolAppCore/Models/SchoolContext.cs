using Microsoft.EntityFrameworkCore;

namespace SchoolAppCore.Models
{
    public class SchoolContext(DbContextOptions<SchoolContext> options) : DbContext(options)
    {

        // Khai báo các bảng trong Database để EF Core quản lý
        public DbSet<Department> Departments { get; set; }
        public DbSet<Instructor> Instructors { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
    }
}