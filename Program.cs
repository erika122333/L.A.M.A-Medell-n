using FirebaseAdmin;
using Google.Apis.Auth.OAuth2;
using LAMA_API.Middleware;
using LAMA_API.Services;
using LAMA_API.Service;

var builder = WebApplication.CreateBuilder(args);

// 🔹 CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.SetIsOriginAllowed(_ => true)
        .AllowAnyHeader()
        .AllowAnyMethod()
        .AllowCredentials();
    });
});

// 🔹 Controladores + Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔹 FirestoreService + HttpContextAccessor + MagicLinkService + OrganizationService
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<FirestoreService>(provider =>
{
    var httpContextAccessor = provider.GetRequiredService<IHttpContextAccessor>();
    return new FirestoreService(httpContextAccessor);
});
builder.Services.AddScoped<MagicLinkService>();
builder.Services.AddScoped<OrganizationService>();

// 🔹 Firebase credentials
var serviceAccountPath = Environment.GetEnvironmentVariable("GOOGLE_APPLICATION_CREDENTIALS")
                            ?? "/etc/secrets/firebase-key.json";

if (File.Exists(serviceAccountPath))
{
    if (FirebaseApp.DefaultInstance == null)
    {
        FirebaseApp.Create(new AppOptions
        {
            Credential = GoogleCredential.FromFile(serviceAccountPath)
        });
    }
    Console.WriteLine("✅ Firebase Admin SDK initialized successfully");
}
else
{
    Console.WriteLine("⚠️ Firebase credentials not found. Authentication features will not work.");
    Console.WriteLine($"   Looking for: {serviceAccountPath}");
    Console.WriteLine("   Set GOOGLE_APPLICATION_CREDENTIALS environment variable or add firebase-key.json");
}

var app = builder.Build();

// 🔹 Swagger (solo desarrollo)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// 🔹 Middlewares
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("AllowReactApp");
app.UseFirebaseAuth();
app.MapControllers();

// 🔹 Ruta privada de prueba
app.MapGet("/api/private/test", (HttpContext context) =>
{
    var uid = context.Items["UserId"]?.ToString();
    return uid is null ? Results.Unauthorized() : Results.Ok($"Usuario autenticado: {uid}");
});

// 🔹 Configure to listen on localhost (backend)
app.Urls.Add("http://localhost:8080");

app.Run();
