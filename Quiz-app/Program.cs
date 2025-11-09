using Microsoft.AspNetCore.DataProtection;
using Microsoft.EntityFrameworkCore;
using Quiz_app.Data;
using Quiz_app.Models.Entities;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseSqlServer(connectionString));
var app = builder.Build();

using var scope = app.Services.CreateScope();
var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

if (!dbContext.Questions.Any())
{
    var question1Answer = Guid.NewGuid();
    var question2Answer = Guid.NewGuid();
    var question1 = new Question()
    {
        Text = "What is the full form of RAM",
        Options = new List<Option>
        {
            new()
            {
                Id=question1Answer,
                Text="Random Access Memory"
            },
             new()
            {
                Id=Guid.NewGuid(),
                Text="Random Axe Memory"
            },
              new()
            {
                Id=Guid.NewGuid(),
                Text="Read Access Memory"
            },
               new()
            {
                Id=Guid.NewGuid(),
                Text="Random Access Memory"
            }
        },
        CorrectOption = question1Answer,
    };
    var question2 = new Question()
    {
        Text = "Which comapany has created .NET",
        Options = new List<Option>
        {
            new()
            {
                Id=Guid.NewGuid(),
                Text="Google"
            },
             new()
            {
                Id=Guid.NewGuid(),
                Text="Facebook"
            },
              new()
            {
                Id=question2Answer,
                Text="Microsoft"
            },
               new()
            {
                Id=Guid.NewGuid(),
                Text="Oracle"
            }
        },
        CorrectOption = question2Answer,
    };


    dbContext.Questions.AddRange([question1, question2]);
    dbContext.SaveChanges();
}


// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Quiz}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
