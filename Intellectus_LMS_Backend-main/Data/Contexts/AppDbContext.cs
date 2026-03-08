#region DIRECTIVES

    using Data.Entities;
    using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
    using Microsoft.EntityFrameworkCore;

    namespace Data.Contexts;
        
    public class AppDbContext(DbContextOptions options) : IdentityDbContext<AppUser>(options)
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                base.OnConfiguring(optionsBuilder);
                optionsBuilder.UseLazyLoadingProxies();
            }
        }
            
        public virtual DbSet<AddressEntity> Addresses { get; set; }
        public virtual DbSet<ImageEntity> ImagePaths { get; set; }
        public virtual DbSet<CourseEntity> Courses { get; set; }
        public virtual DbSet<CourseEnrollmentEntity> CourseEnrollments { get; set; } = null!;
        public virtual DbSet<CourseProgressEntity> CourseProgress { get; set; } = null!;
        public virtual DbSet<LessonEntity> Lessons { get; set; }
        public virtual DbSet<LessonProgressEntity> LessonProgress { get; set; } = null!;
        public virtual DbSet<QuizQuestionEntity> QuizQuestions { get; set; } = null!;
        public virtual DbSet<QuizOptionEntity> QuizOptions { get; set; } = null!;
        public virtual DbSet<QuizAttemptEntity> QuizAttempts { get; set; } = null!;
        public virtual DbSet<StudentQuizAnswerEntity> StudentQuizAnswers { get; set; } = null!;
        public virtual DbSet<RefreshTokenEntity> RefreshTokens { get; set; } = null!;
    }

#endregion