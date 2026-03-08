namespace Business.Models;

public class AuthServiceResult<T> : ServiceResult
{
    public T? Result { get; set; }
}

public class AuthServiceResult : ServiceResult
{
    public string? Token { get; set; } // JWT token for frontend
    public DateTime? Expiration { get; set; }  // when the token expires
    public string? RefreshToken { get; set; }  // if you implement refresh tokens

}