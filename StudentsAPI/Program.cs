using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// 1. CONFIGURE CORS (Allows your HTML file to talk to the API)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// 2. CONFIGURE SQL DATABASE CONNECTION
string connectionString = "Server=localhost\\SQLEXPRESS;Database=NET;Trusted_Connection=True;TrustServerCertificate=True;";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

var app = builder.Build();

// 3. ACTIVATE CORS
app.UseCors("AllowAll");

// ==========================================
// CRUD OPERATIONS
// ==========================================

// CREATE: Student
app.MapPost("/Students", async (AppDbContext db, Student student) => {
    db.Students.Add(student);
    await db.SaveChangesAsync();
    return Results.Ok("Student added successfully!");
});

// CREATE: Mark
app.MapPost("/marks", async (AppDbContext db, Mark mark) => {
    db.Marks.Add(mark);
    await db.SaveChangesAsync();
    return Results.Ok("Mark added successfully!");
});

// READ: Get all Students
app.MapGet("/Students", async (AppDbContext db) => {
    var students = await db.Students
        .Include(s => s.Marks) 
        .ToListAsync();
    return Results.Ok(students);
});

// UPDATE: Modify a student
app.MapPut("/Students/{id}", async (AppDbContext db, int id, Student updatedStudent) => {
    var student = await db.Students.FindAsync(id);
    if (student == null) return Results.NotFound("Student not found.");

    student.Name = updatedStudent.Name;
    student.Class = updatedStudent.Class; 
    
    await db.SaveChangesAsync();
    return Results.Ok("Student updated!");
});
app.MapPut("/marks/{id}", async (AppDbContext db, int id, Mark updatedMark) => {
    var mark = await db.Marks.FindAsync(id);
    if (mark == null) return Results.NotFound("Mark not found.");

    mark.Subject = updatedMark.Subject;
    mark.Score = updatedMark.Score;
    
    await db.SaveChangesAsync();
    return Results.Ok("Mark updated!");
});
// DELETE: Remove a student
app.MapDelete("/Students/{id}", async (AppDbContext db, int id) => {
    var student = await db.Students.FindAsync(id);
    if (student == null) return Results.NotFound("Student not found.");

    db.Students.Remove(student);
    await db.SaveChangesAsync();
    return Results.Ok("Student deleted!");
});

app.Run();

// ==========================================
// C# MODELS & DATABASE CONTEXT
// ==========================================

class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
    public DbSet<Student> Students { get; set; }
    public DbSet<Mark> Marks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder) {
        modelBuilder.Entity<Student>().HasKey(s => s.Indexnumber);
        modelBuilder.Entity<Mark>().HasOne<Student>().WithMany(s => s.Marks).HasForeignKey(m => m.IndexNumber);
    }
}

class Student {
    public int Indexnumber { get; set; } 
    public string Name { get; set; } = string.Empty;
    public string Class { get; set; } = string.Empty; 
    
    public List<Mark> Marks { get; set; } = new(); 
}

class Mark {
    public int Id { get; set; }
    public int IndexNumber { get; set; }
    public string Subject { get; set; } = string.Empty;
    public int Score { get; set; }
}