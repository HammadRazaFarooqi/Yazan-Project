using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Data.Entities;

[Index(nameof(Token), IsUnique = true)]
public class RefreshTokenEntity
{
    [Key]
    [Column(TypeName = "varchar(36)")]
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [Required]
    [ForeignKey(nameof(User))]
    [Column(TypeName = "varchar(36)")]
    public string UserId { get; set; } = null!;
    
    public virtual AppUser User { get; set; } = null!;

    [Required]
    [Column(TypeName = "nvarchar(256)")]
    public string Token { get; set; } = null!;

    [Required]
    [Column(TypeName = "datetime")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Column(TypeName = "datetime")]
    public DateTime? Expiration { get; set; }

    public bool IsRevoked { get; set; } = false;
    
    [Column(TypeName = "datetime")]
    public DateTime? RevokedAt { get; set; }
    
    [Column(TypeName = "nvarchar(75)")]
    public string? CreatedByIp { get; set; }

    [Column(TypeName = "nvarchar(75)")]
    public string? RevokedByIp { get; set; }

    [Column(TypeName = "nvarchar(256)")]
    public string? ReplacedByToken { get; set; }
}