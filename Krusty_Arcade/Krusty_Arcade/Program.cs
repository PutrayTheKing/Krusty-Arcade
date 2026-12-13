using Krusty_Arcade.Models.Sudoku;
using Krusty_Arcade.Models.Sudoku;
using Krusty_Arcade.Models.Solitaire;
using Krusty_Arcade.Models.Tictactoe;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<LlmPlayer>();
builder.Services.AddHttpClient<SudokuAI>();
builder.Services.AddHttpClient<SudokuAI>();
builder.Services.AddHttpClient<Krusty_Arcade.Models.Solitaire.SoliAI>();
builder.Services.AddSession();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
