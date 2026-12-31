using ExamManagement.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExamManagement.DAL.Configurations;

public class QuestionConfiguration : IEntityTypeConfiguration<Question>
{
    public void Configure(EntityTypeBuilder<Question> builder)
    {
        builder.ToTable("Questions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.QuestionType).HasConversion<int>();
        builder.Property(x => x.Difficulty).HasConversion<int>();
        builder.Property(x => x.Content).HasMaxLength(2000).IsRequired();
        builder.Property(x => x.OptionA).HasMaxLength(500);
        builder.Property(x => x.OptionB).HasMaxLength(500);
        builder.Property(x => x.OptionC).HasMaxLength(500);
        builder.Property(x => x.OptionD).HasMaxLength(500);
        builder.Property(x => x.CorrectOption).HasMaxLength(5);
        builder.Property(x => x.EssayAnswerGuide).HasMaxLength(3000);
        builder.Property(x => x.DefaultPoint).HasPrecision(5, 2);

        builder.HasOne(x => x.Subject)
            .WithMany(s => s.Questions)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Chapter)
            .WithMany(c => c.Questions)
            .HasForeignKey(x => x.ChapterId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CreatedByLecturer)
            .WithMany(l => l.AuthoredQuestions)
            .HasForeignKey(x => x.CreatedByLecturerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ExamPaperConfiguration : IEntityTypeConfiguration<ExamPaper>
{
    public void Configure(EntityTypeBuilder<ExamPaper> builder)
    {
        builder.ToTable("ExamPapers");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PaperCode).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.PaperCode).IsUnique();
        builder.Property(x => x.Title).HasMaxLength(200).IsRequired();
        builder.Property(x => x.TotalScore).HasPrecision(5, 2);
        builder.Property(x => x.AcademicYear).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Semester).HasMaxLength(50).IsRequired();
        builder.Property(x => x.Status).HasConversion<int>();

        builder.HasOne(x => x.Subject)
            .WithMany(s => s.ExamPapers)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ParentPaper)
            .WithMany(p => p.ChildVariants)
            .HasForeignKey(x => x.ParentPaperId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.CreatedByLecturer)
            .WithMany(l => l.AuthoredPapers)
            .HasForeignKey(x => x.CreatedByLecturerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ExamPaperQuestionConfiguration : IEntityTypeConfiguration<ExamPaperQuestion>
{
    public void Configure(EntityTypeBuilder<ExamPaperQuestion> builder)
    {
        builder.ToTable("ExamPaperQuestions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Point).HasPrecision(5, 2);
        builder.Property(x => x.ShuffledOptionOrder).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => new { x.ExamPaperId, x.QuestionId }).IsUnique();

        builder.HasOne(x => x.ExamPaper)
            .WithMany(p => p.ExamPaperQuestions)
            .HasForeignKey(x => x.ExamPaperId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.Question)
            .WithMany(q => q.ExamPaperQuestions)
            .HasForeignKey(x => x.QuestionId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ExamPeriodConfiguration : IEntityTypeConfiguration<ExamPeriod>
{
    public void Configure(EntityTypeBuilder<ExamPeriod> builder)
    {
        builder.ToTable("ExamPeriods");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.PeriodCode).HasMaxLength(30).IsRequired();
        builder.HasIndex(x => x.PeriodCode).IsUnique();
        builder.Property(x => x.PeriodName).HasMaxLength(150).IsRequired();
        builder.Property(x => x.AcademicYear).HasMaxLength(30).IsRequired();
        builder.Property(x => x.Semester).HasMaxLength(50).IsRequired();
    }
}

public class ExamSessionConfiguration : IEntityTypeConfiguration<ExamSession>
{
    public void Configure(EntityTypeBuilder<ExamSession> builder)
    {
        builder.ToTable("ExamSessions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SessionCode).HasMaxLength(50).IsRequired();
        builder.HasIndex(x => x.SessionCode).IsUnique();
        builder.Property(x => x.Note).HasMaxLength(500);
        builder.HasIndex(x => new { x.ExamDate, x.ExamRoomId });

        builder.HasOne(x => x.ExamPeriod)
            .WithMany(p => p.ExamSessions)
            .HasForeignKey(x => x.ExamPeriodId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Subject)
            .WithMany(s => s.ExamSessions)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ExamRoom)
            .WithMany(r => r.ExamSessions)
            .HasForeignKey(x => x.ExamRoomId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ExamPaper)
            .WithMany(p => p.ExamSessions)
            .HasForeignKey(x => x.ExamPaperId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Proctor1)
            .WithMany(l => l.Proctor1Sessions)
            .HasForeignKey(x => x.Proctor1Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Proctor2)
            .WithMany(l => l.Proctor2Sessions)
            .HasForeignKey(x => x.Proctor2Id)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.LockedByUser)
            .WithMany()
            .HasForeignKey(x => x.LockedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ExamRegistrationConfiguration : IEntityTypeConfiguration<ExamRegistration>
{
    public void Configure(EntityTypeBuilder<ExamRegistration> builder)
    {
        builder.ToTable("ExamRegistrations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.SeatNumber).HasMaxLength(20).IsRequired();
        builder.Property(x => x.AttendanceStatus).HasConversion<int>();
        builder.Property(x => x.Score).HasPrecision(4, 2);
        builder.Property(x => x.Note).HasMaxLength(300);
        builder.HasIndex(x => new { x.ExamSessionId, x.StudentId }).IsUnique();

        builder.HasOne(x => x.ExamSession)
            .WithMany(s => s.Registrations)
            .HasForeignKey(x => x.ExamSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Student)
            .WithMany(st => st.ExamRegistrations)
            .HasForeignKey(x => x.StudentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class ScoreAuditLogConfiguration : IEntityTypeConfiguration<ScoreAuditLog>
{
    public void Configure(EntityTypeBuilder<ScoreAuditLog> builder)
    {
        builder.ToTable("ScoreAuditLogs");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.OldScore).HasPrecision(4, 2);
        builder.Property(x => x.NewScore).HasPrecision(4, 2);
        builder.Property(x => x.OldStatus).HasConversion<int>();
        builder.Property(x => x.NewStatus).HasConversion<int>();
        builder.Property(x => x.Reason).HasMaxLength(500).IsRequired();

        builder.HasOne(x => x.ExamRegistration)
            .WithMany(r => r.AuditLogs)
            .HasForeignKey(x => x.ExamRegistrationId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(x => x.ChangedByUser)
            .WithMany(u => u.ScoreChanges)
            .HasForeignKey(x => x.ChangedByUserId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
