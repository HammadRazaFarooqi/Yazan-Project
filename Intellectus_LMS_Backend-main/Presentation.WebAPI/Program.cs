using System.Text;
using Business.Helpers;
using Business.Interfaces;
using Business.Services;
using Data.Contexts;
using Data.Entities;
using Data.Interfaces;
using Data.Repositories;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using IAuthService = Business.Interfaces.IAuthService;

var builder = WebApplication.CreateBuilder(args);

#region Database Context
    
    // builder.Services.AddDbContext<AppDbContext>(options =>
    //     options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
    //         .UseLazyLoadingProxies());

#endregion

#region Database Context (Azure-safe)

    builder.Services.AddDbContext<AppDbContext>(options =>
    {
        options.UseSqlServer(
            builder.Configuration.GetConnectionString("DefaultConnection"),
            sql =>
            {
                sql.EnableRetryOnFailure(
                    maxRetryCount: 10,
                    maxRetryDelay: TimeSpan.FromSeconds(10),
                    errorNumbersToAdd: null);
            });

        options.UseLazyLoadingProxies();
    });

#endregion

builder.Services.AddControllers();

#region Swagger Dependencies (Disabled)

    // builder.Services.AddEndpointsApiExplorer();
    // builder.Services.AddSwaggerGen();

#endregion

#region Scalar Dependencies (Enabled in Development)

    builder.Services.AddOpenApi();
    builder.Services.AddEndpointsApiExplorer();

#endregion

builder.Services.AddIdentity<AppUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
    })
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

#region Repositories

    builder.Services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
    builder.Services.AddScoped<IImageRepository, ImageRepository>();
    builder.Services.AddScoped<IAddressRepository, AddressRepository>();
    builder.Services.AddScoped<IUserRepository, UserRepository>();
    builder.Services.AddScoped<ICourseRepository, CourseRepository>();
    builder.Services.AddScoped<ICourseProgressRepository, CourseProgressRepository>();
    builder.Services.AddScoped<ILessonRepository, LessonRepository>();
    builder.Services.AddScoped<ILessonProgressRepository, LessonProgressRepository>();
    builder.Services.AddScoped<IQuizQuestionRepository, QuizQuestionRepository>();
    builder.Services.AddScoped<ICourseParticipantRepository, CourseParticipantRepository>();
    builder.Services.AddScoped<ICourseEnrollmentRepository, CourseEnrollmentRepository>();
   
#endregion

// builder.Services.AddScoped<IImageServiceHelper, ImageServiceHelper>();
builder.Services.AddScoped<JwtTokenGenerator>();


#region Services

    builder.Services.AddScoped<IAuthService, AuthService>();
    builder.Services.AddScoped<IImageService, ImageService>();
    builder.Services.AddScoped<IUserService, UserService>();
    builder.Services.AddScoped<ICourseService, CourseService>();
    builder.Services.AddScoped<ICourseProgressService, CourseProgressService>();
    builder.Services.AddScoped<ILessonService, LessonService>();
    builder.Services.AddScoped<IQuizService, QuizService>();
    builder.Services.AddScoped<ICourseParticipantsService, CourseParticipantsService>();
    builder.Services.AddScoped<ICourseEnrollmentService, CourseEnrollmentService>();

#endregion

#region JWT Authentication

var jwtSettings = builder.Configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"];
        var issuer = jwtSettings["Issuer"];
        var audience = jwtSettings["Audience"];
        
        builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey!)),
                    ClockSkew = TimeSpan.Zero
                };
            });

#endregion

#region Authorization Policies

    builder.Services.AddAuthorization(options =>
    {
        options.AddPolicy("Administrators", policy => policy.RequireRole("Administrator"));
        options.AddPolicy("Teachers", policy => policy.RequireRole("Administrator", "Teacher"));
        options.AddPolicy("Students", policy => policy.RequireRole("Administrator", "Teacher", "Student"));
        options.AddPolicy("Unassigned", policy => policy.RequireRole("Administrator", "Teacher", "Student", "Unassigned"));
    });

#endregion

var app = builder.Build();

#region Swagger (Disabled)

    // if (app.Environment.IsDevelopment())
    // {
    //     app.UseSwagger();
    //     app.UseSwaggerUI(c =>
    //     {
    //         c.SwaggerEndpoint("/swagger/v1/swagger.json", "Intellectus LMS API v1");
    //         c.RoutePrefix = string.Empty; // Swagger at application root
    //     });
    // }

#endregion

#region Scalar (Enabled in Development)

    // if (app.Environment.IsDevelopment())
    // {
        app.MapOpenApi();                // exposes /openapi/v1.json
        app.MapScalarApiReference("/",options =>
        {
            options.Title = "Intellectus LMS API";
            options.Theme = ScalarTheme.Laserwave;
            options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
            options.CustomCss = "";
            options.ShowSidebar = true;
        });
    // }

#endregion

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

// Comment/UnComment if it's to be used or not.
#region IdentityUser - RoleCreation

// This creates roles if they do not exist, BUT, they do this check every time the application is run,
// so one thing that one can do is to create the manual input functionality, and through that just have to use it once,
// OR you can just start it once, and then comment out this whole section to be honest.


    // using (var scope = app.Services.CreateScope())
    // {
    //     #region Create Roles
    //
    //         var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    //         string[] roleNames = ["Administrator", "Teacher", "Student", "User", "Unassigned"];
    //         
    //         foreach (var roleName in roleNames)
    //         {
    //             var roleExists = await roleManager.RoleExistsAsync(roleName);
    //             if (!roleExists)
    //             {
    //                 await roleManager.CreateAsync(new IdentityRole(roleName));
    //             }
    //         }
    //
    //     #endregion
    //     
    //     #region Create Administrator Account
    //
    //         var userManagerAdmin = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    //         var adminUser = new AppUser
    //         {
    //             FirstName = "System", 
    //             LastName = "Administrator", 
    //             UserName = "admin@domain.com", 
    //             Email = "admin@domain.com", 
    //             JobTitle = "Administrator"
    //         };
    //         
    //         var adminExists = await userManagerAdmin.Users.AnyAsync(u => u.Email == adminUser.Email);
    //         if (!adminExists)
    //         {
    //             var result = await userManagerAdmin.CreateAsync(adminUser, "!Scam2014");
    //             if (result.Succeeded)
    //                 await userManagerAdmin.AddToRoleAsync(adminUser, "Administrator");
    //         }
    //
    //     #endregion
    //     
    //     #region Create Teacher Account
    //
    //         var userManagerTeacher = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    //         var teacherUser = new AppUser
    //         {
    //             FirstName = "Platform",
    //             LastName = "Teacher",
    //             UserName = "teacher@domain.com",
    //             Email = "teacher@domain.com",
    //             JobTitle = "Teacher"
    //         };
    //         
    //         var teacherExists = await userManagerTeacher.Users.AnyAsync(u => u.Email == teacherUser.Email);
    //         if (!teacherExists)
    //         {
    //             var result = await userManagerTeacher.CreateAsync(teacherUser, "!Scam2014");
    //             if (result.Succeeded)
    //                 await userManagerTeacher.AddToRoleAsync(teacherUser, "Teacher");
    //         }
    //
    //     #endregion
    //
    //     #region Create Student Account
    //
    //         var userManagerStudent = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
    //         var studentUser = new AppUser
    //         {
    //             FirstName = "Platform",
    //             LastName = "Student",
    //             UserName = "student@domain.com",
    //             Email = "student@domain.com",
    //             JobTitle = "Student"
    //         };
    //         
    //         var studentExists = await userManagerStudent.Users.AnyAsync(u => u.Email == studentUser.Email);
    //         if (!studentExists)
    //         {
    //             var result = await userManagerStudent.CreateAsync(studentUser, "!Scam2014");
    //             if (result.Succeeded)
    //                 await userManagerStudent.AddToRoleAsync(studentUser, "Student");
    //         }
    //
    //     #endregion
    // }

#endregion

app.MapControllers();
app.Run();