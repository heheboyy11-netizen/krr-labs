using System.ComponentModel.DataAnnotations;
namespace Part3_UserApi.Models;
public sealed class User{public int Id{get;set;}[Required,MaxLength(50)]public string Login{get;set;}="";[Required,MaxLength(256)]public string PassHash{get;set;}="";}
