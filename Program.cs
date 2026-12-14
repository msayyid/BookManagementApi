using Microsoft.EntityFrameworkCore;
using BookManagementApi.Data;
using BookManagementApi.Services;


// handling circular references
// i could not remember the syntax myslef, 
// i looked at the previous code
using System.Text.Json.Serialization;
var builder = WebApplication.CreateBuilder(args);

// basically we need to register dbcontext with DI
// and tell EF to use sqlite
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")
    );
}); // in here i looked as well


// register BookService with DI container,
// allowing it to be injected into controllers
// scoped means one instance per HTTP request when needed
builder.Services.AddScoped<BookService>();


// enable controllers
// builder.Services.AddControllers(); 

// handling circular references
builder.Services.AddControllers().AddJsonOptions(options =>
{
    // prevents JSON serialization errors caused by circular references
    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    // replaces the circular references with null
    // i couldn't remember myself(((
});


// register AuthorService with DI
builder.Services.AddScoped<AuthorService>();


// register SupplierService with DI container
builder.Services.AddScoped<SupplierService>();

var app = builder.Build();

// enabling mapping controllers
app.MapControllers();

app.MapGet("/", () => "Hello World!");

app.Run();

// my actions from creating the new project
// install the packages
// 1.
// dotnet add package Microsoft.EntityFrameworkCore.Sqlite --version "10.*"

// dotnet add package Microsoft.EntityFrameworkCore.Design --version "10.*"
// packages installed

// 2. 
// models dir created
// Books entity created

// 3.
// data dir created
// appdbcontext created and set up
// dbset<> set up as well


// 4. appsettings.json
// this one i looked at the code, because i simply have not memorized the syntax yet


// 5. register appdbcontext in program through DI
// registered

// 6. create the migration