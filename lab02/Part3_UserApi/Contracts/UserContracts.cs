using System.ComponentModel.DataAnnotations;
namespace Part3_UserApi.Contracts;
public sealed class UserWriteRequest{[Required,StringLength(50,MinimumLength=3)][RegularExpression(@"^[a-zA-Z0-9_.-]+$")]public string Login{get;set;}="";
[Required,StringLength(256,MinimumLength=20)]public string PassHash{get;set;}="";}
public sealed record UserResponse(int Id,string Login);
