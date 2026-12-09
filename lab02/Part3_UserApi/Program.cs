using Microsoft.EntityFrameworkCore;using Part3_UserApi.Contracts;using Part3_UserApi.Data;using Part3_UserApi.Models;
var builder=WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<UsersDbContext>(o=>o.UseSqlite(builder.Configuration.GetConnectionString("UsersDatabase")));
builder.Services.AddEndpointsApiExplorer();builder.Services.AddSwaggerGen();
var app=builder.Build();
using(var scope=app.Services.CreateScope()){var db=scope.ServiceProvider.GetRequiredService<UsersDbContext>();db.Database.EnsureCreated();}
if(app.Environment.IsDevelopment()){app.UseSwagger();app.UseSwaggerUI();}
app.MapPost("/user",async Task<IResult> (UserWriteRequest request,UsersDbContext db)=>{
if(await db.Users.AnyAsync(x=>x.Login==request.Login))return Results.Conflict(new{message="Пользователь с таким логином уже существует."});
var user=new User{Login=request.Login,PassHash=request.PassHash};db.Users.Add(user);await db.SaveChangesAsync();return Results.Created($"/user/{user.Id}",new UserResponse(user.Id,user.Login));});
app.MapGet("/user/{id:int}",async Task<IResult> (int id,UsersDbContext db)=>{var u=await db.Users.AsNoTracking().FirstOrDefaultAsync(x=>x.Id==id);return u is null?Results.NotFound(new{message="Пользователь не найден."}):Results.Ok(new UserResponse(u.Id,u.Login));});
app.MapPut("/user/{id:int}",async Task<IResult> (int id,UserWriteRequest request,UsersDbContext db)=>{var u=await db.Users.FirstOrDefaultAsync(x=>x.Id==id);if(u is null)return Results.NotFound(new{message="Пользователь не найден."});if(await db.Users.AnyAsync(x=>x.Login==request.Login&&x.Id!=id))return Results.Conflict(new{message="Этот логин уже занят."});u.Login=request.Login;u.PassHash=request.PassHash;await db.SaveChangesAsync();return Results.Ok(new UserResponse(u.Id,u.Login));});
app.MapDelete("/user/{id:int}",async Task<IResult> (int id,UsersDbContext db)=>{var u=await db.Users.FirstOrDefaultAsync(x=>x.Id==id);if(u is null)return Results.NotFound(new{message="Пользователь не найден."});db.Users.Remove(u);await db.SaveChangesAsync();return Results.Ok(new{message="Пользователь удален."});});
app.Run();
