using System.ComponentModel.DataAnnotations.Schema;
using Castle.Components.DictionaryAdapter;
using Microsoft.AspNetCore.Identity;

namespace Data.Entities;

public class AppUser : IdentityUser
{
    [Column(TypeName = "varchar(36)")]
    public override string Id { get; set; } = Guid.NewGuid().ToString();
    
    [ProtectedPersonalData]
    [Column(TypeName = "nvarchar(75)")]
    public string? FirstName { get; set; }

    [ProtectedPersonalData] 
    [Column(TypeName = "nvarchar(75)")]
    public string? LastName { get; set; }
    
    [ProtectedPersonalData]
    [Column(TypeName = "nvarchar(50)")]
    public string? JobTitle { get; set; }
    
    // Strict ONE TO ONE RELATIONSHIP
    [ForeignKey(nameof(Image)), Column(TypeName = "varchar(36)")]
    public string? ImageId { get; set; }
    public virtual ImageEntity? Image { get; set; }
    
    [ForeignKey(nameof(Address)), Column(TypeName = "varchar(36)")]
    public string? AddressId { get; set; }
    public virtual AddressEntity? Address { get; set; }

    // public virtual ICollection<CourseEntity> Courses { get; set; } = [];
    // public virtual ICollection<NotificationDismissedEntity> DismissedNotifications { get; set; } = [];
    public virtual ICollection<CourseEnrollmentEntity> CourseEnrollments { get; set; } = new List<CourseEnrollmentEntity>();

    public virtual ICollection<RefreshTokenEntity> RefreshTokens { get; set; } = new List<RefreshTokenEntity>();

}