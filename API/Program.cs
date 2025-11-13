using API.Middleware;
using Application.Activities.Queries;
using Application.Activities.Validators;
using Application.Core;
using Application.Interfaces;
using Domain;
using FluentValidation;
using Infrastructure.Security;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using Persistence;



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers(opt =>
{
    var policy = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
    opt.Filters.Add(new AuthorizeFilter(policy));
});
builder.Services.AddDbContext<AppDbContext>(opt =>
{       
    {
        opt.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
    }
});
builder.Services.AddCors();
builder.Services.AddMediatR(x => {
    x.RegisterServicesFromAssemblyContaining<GetActivityList.Handler>();
    x.AddOpenBehavior(typeof(ValidationBehavior<,>));
});

builder.Services.AddScoped<IUserAccessor, UserAccessor>();
builder.Services.AddAutoMapper(typeof(MappingProfiles).Assembly);
builder.Services.AddValidatorsFromAssemblyContaining<CreateActivityValidator>();
builder.Services.AddTransient<ExceptionMiddleware>();
builder.Services.AddIdentityApiEndpoints<User>(opt =>
{
    opt.User.RequireUniqueEmail = true;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("IsActivityHost", policy =>
    {
        policy.Requirements.Add(new IsHostRequirement());
    });
});
builder.Services.AddTransient<IAuthorizationHandler, IsHostRequirementHandler>();


// დავაკომენტარე OpenAPI-ს კონფიგურაცია რადგან არ დაგვჭირდება ამ პროექტში
//// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline. პაიპლაინი ეს არის middleware-ების ჯაჭვი რომელიც გადის თითოეული HTTP მოთხოვნას და პასუხს შორის 
// ესეც დავაკომენტარე OpenAPI-ს კონფიგურაცია რადგან არ დაგვჭირდება ამ პროექტში 
//if (app.Environment.IsDevelopment())
//{
//    app.MapOpenApi();
//}

//app.UseHttpsRedirection(); // ეს ლაინი დავაკომენტარე რადგან არ გვინდა რომ ავტომატურად გადაგვამისამართოს HTTPS-ზე რადგდან უბრალოდ https ზე ჩავრთავთ

//app.UseAuthorization(); // ეს ლაინი დავაკომენტარე რადგან არ გვინდა ავტორიზაცია ამ ეტაპზე,მომავალში შეიძლება დაგვჭირდეს

// Order of what we add after app is important! in Middleware pipeline
app.UseMiddleware<ExceptionMiddleware>(); // has to be at the top to catch exceptions from other middlewares
app.UseCors(x => x
    .AllowAnyHeader()
    .AllowAnyMethod()
    .AllowCredentials()
    .WithOrigins("http://localhost:3000", "https://localhost:3000")); // ეს ლაინი გვაძლევს საშუალებას რომ React აპლიკაციამ შეძლოს მოთხოვნების გაგზავნა ამ API-ზე

app.UseAuthentication(); // this goes first
app.UseAuthorization(); // this goes second


app.MapControllers(); // ეს მაპავს კონტროლერებს რომ შეძლონ მოთხოვნების მიღება AddControllers 
app.MapGroup("api").MapIdentityApi<User>(); // api/login, this maps identity endpoints
using var scope = app.Services.CreateScope(); 
var services = scope.ServiceProvider;
try
{
    var context = services.GetRequiredService<AppDbContext>();
    var userManager = services.GetRequiredService<UserManager<User>>();
    await context.Database.MigrateAsync(); // this creates database for use,isntead of using dotnet update database
    await DbInitializer.SeedData(context, userManager);
}
catch (Exception ex)
{
    var logger = services.GetRequiredService<ILogger<Program>>();
	logger.LogError(ex, "Error occurred during migration.S");
}

app.Run();
