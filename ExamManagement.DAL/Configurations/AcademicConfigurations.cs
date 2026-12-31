using ExamManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamManagement.DAL.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Username).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.Username).IsUnique();
        builder.Property(x => x.PasswordHash).HasMaxLength(256).IsRequired();
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.Role).HasConversion<int>();
    }
}

public class StudentClassConfiguration : IEntityTypeConfiguration<StudentClass>
{
    public void Configure(EntityTypeBuilder<StudentClass> builder)
    {
        builder.ToTable("StudentClasses");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ClassCode).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.ClassCode).IsUnique();
        builder.Property(x => x.ClassName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Department).HasMaxLength(150).IsRequired();
        builder.Property(x => x.AcademicYear).HasMaxLength(30).IsRequired();
    }
}

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.ToTable("Students");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.StudentCode).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.StudentCode).IsUnique();
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Gender).HasMaxLength(10).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.Phone).HasMaxLength(20);

        builder.HasOne(x => x.StudentClass)
            .WithMany(c => c.Students)
            .HasForeignKey(x => x.ClassId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.User)
            .WithOne(u => u.StudentProfile)
            .HasForeignKey<Student>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[UserId] IS NOT NULL");
    }
}

public class LecturerConfiguration : IEntityTypeConfiguration<Lecturer>
{
    public void Configure(EntityTypeBuilder<Lecturer> builder)
    {
        builder.ToTable("Lecturers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.LecturerCode).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.LecturerCode).IsUnique();
        builder.Property(x => x.FullName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Department).HasMaxLength(150).IsRequired();
        builder.Property(x => x.Degree).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Email).HasMaxLength(150);
        builder.Property(x => x.Phone).HasMaxLength(20);

        builder.HasOne(x => x.User)
            .WithOne(u => u.LecturerProfile)
            .HasForeignKey<Lecturer>(x => x.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(x => x.UserId)
            .IsUnique()
            .HasFilter("[UserId] IS NOT NULL");
    }
}

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("Subjects");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SubjectCode).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.SubjectCode).IsUnique();
        builder.Property(x => x.SubjectName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.PassScore).HasPrecision(4, 2);
        builder.Property(x => x.Description).HasMaxLength(500);
    }
}

public class ChapterConfiguration : IEntityTypeConfiguration<Chapter>
{
    public void Configure(EntityTypeBuilder<Chapter> builder)
    {
        builder.ToTable("Chapters");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.HasIndex(x => new { x.SubjectId, x.ChapterNumber }).IsUnique();

        builder.HasOne(x => x.Subject)
            .WithMany(s => s.Chapters)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ExamRoomConfiguration : IEntityTypeConfiguration<ExamRoom>
{
    public void Configure(EntityTypeBuilder<ExamRoom> builder)
    {
        builder.ToTable("ExamRooms");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.RoomCode).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.RoomCode).IsUnique();
        builder.Property(x => x.RoomName).HasMaxLength(100).IsRequired();
        builder.Property(x => x.Building).HasMaxLength(100).IsRequired();
    }
}
