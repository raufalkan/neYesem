using Microsoft.EntityFrameworkCore;
using Nefsem.API.Models;

namespace Nefsem.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Food> Foods => Set<Food>();
    public DbSet<MealLog> MealLogs => Set<MealLog>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<WeeklyPlan> WeeklyPlans => Set<WeeklyPlan>();
    public DbSet<Favorite> Favorites => Set<Favorite>();
    public DbSet<WaterLog> WaterLogs => Set<WaterLog>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserProfile>()
            .HasOne(p => p.User)
            .WithOne(u => u.Profile)
            .HasForeignKey<UserProfile>(p => p.UserId);

        modelBuilder.Entity<Food>().HasData(

            new Food { Id = 1,  Name = "Menemen",           Emoji = "🍳", Calories = 240, Protein = 12, Carbs = 8,  Fat = 18, MealType = "breakfast", Category = "savory",  DietType = "normal",     ImageColor = "#FFF0E8" },
            new Food { Id = 2,  Name = "Sucuklu yumurta",   Emoji = "🍳", Calories = 340, Protein = 20, Carbs = 4,  Fat = 28, MealType = "breakfast", Category = "savory",  DietType = "normal",     ImageColor = "#FFE8E0" },
            new Food { Id = 3,  Name = "Omlet",             Emoji = "🥚", Calories = 220, Protein = 14, Carbs = 2,  Fat = 18, MealType = "breakfast", Category = "savory",  DietType = "vegetarian", ImageColor = "#FFFDE8" },
            new Food { Id = 4,  Name = "Peynirli tost",     Emoji = "🥪", Calories = 320, Protein = 14, Carbs = 38, Fat = 12, MealType = "breakfast", Category = "savory",  DietType = "vegetarian", ImageColor = "#FFFBF0" },
            new Food { Id = 5,  Name = "Avokadolu tost",    Emoji = "🥑", Calories = 280, Protein = 8,  Carbs = 24, Fat = 18, MealType = "breakfast", Category = "light",   DietType = "vegan",      ImageColor = "#F0F8E8" },
            new Food { Id = 6,  Name = "Pancake",           Emoji = "🥞", Calories = 350, Protein = 8,  Carbs = 48, Fat = 14, MealType = "breakfast", Category = "sweet",   DietType = "vegetarian", ImageColor = "#FFF5E0" },
            new Food { Id = 7,  Name = "Krep",              Emoji = "🫓", Calories = 280, Protein = 7,  Carbs = 36, Fat = 12, MealType = "breakfast", Category = "sweet",   DietType = "vegetarian", ImageColor = "#FFF8F0" },
            new Food { Id = 8,  Name = "Granola & yoğurt",  Emoji = "🥣", Calories = 300, Protein = 10, Carbs = 42, Fat = 10, MealType = "breakfast", Category = "light",   DietType = "vegetarian", ImageColor = "#FFF8E8" },
            new Food { Id = 9,  Name = "Yulaf ezmesi",      Emoji = "🥣", Calories = 180, Protein = 6,  Carbs = 32, Fat = 4,  MealType = "breakfast", Category = "light",   DietType = "vegan",      ImageColor = "#FFF8E8" },
            new Food { Id = 10, Name = "Yulaf lapası",      Emoji = "🥛", Calories = 200, Protein = 7,  Carbs = 34, Fat = 5,  MealType = "breakfast", Category = "light",   DietType = "vegan",      ImageColor = "#F8F4E8" },
            new Food { Id = 11, Name = "Yoğurt & meyve",    Emoji = "🍓", Calories = 150, Protein = 8,  Carbs = 22, Fat = 3,  MealType = "breakfast", Category = "light",   DietType = "vegetarian", ImageColor = "#FFF0F4" },
            new Food { Id = 12, Name = "Sütlaç",            Emoji = "🍮", Calories = 280, Protein = 6,  Carbs = 48, Fat = 7,  MealType = "breakfast", Category = "sweet",   DietType = "vegetarian", ImageColor = "#FFF8F0" },
            new Food { Id = 13, Name = "Sigara böreği",     Emoji = "🥟", Calories = 260, Protein = 10, Carbs = 28, Fat = 12, MealType = "breakfast", Category = "savory",  DietType = "vegetarian", ImageColor = "#FFF4E0" },
            new Food { Id = 14, Name = "Poğaça",            Emoji = "🥐", Calories = 290, Protein = 8,  Carbs = 34, Fat = 14, MealType = "breakfast", Category = "savory",  DietType = "vegetarian", ImageColor = "#FFF6E8" },
            new Food { Id = 15, Name = "Simit & peynir",    Emoji = "🥯", Calories = 310, Protein = 12, Carbs = 42, Fat = 10, MealType = "breakfast", Category = "savory",  DietType = "vegetarian", ImageColor = "#F8F0E0" },
            new Food { Id = 16, Name = "Çılbır",            Emoji = "🍳", Calories = 250, Protein = 12, Carbs = 8,  Fat = 20, MealType = "breakfast", Category = "savory",  DietType = "vegetarian", ImageColor = "#FFF0E0" },
            new Food { Id = 17, Name = "Kaymak & bal",      Emoji = "🍯", Calories = 380, Protein = 4,  Carbs = 32, Fat = 26, MealType = "breakfast", Category = "sweet",   DietType = "vegetarian", ImageColor = "#FFFBE8" },
            new Food { Id = 18, Name = "Beyran çorbası",    Emoji = "🍲", Calories = 320, Protein = 28, Carbs = 12, Fat = 18, MealType = "breakfast", Category = "heavy",   DietType = "normal",     ImageColor = "#F8E8E0" },
            new Food { Id = 19, Name = "Pişi",              Emoji = "🫓", Calories = 300, Protein = 6,  Carbs = 40, Fat = 14, MealType = "breakfast", Category = "savory",  DietType = "vegan",      ImageColor = "#FFF4E8" },
            new Food { Id = 20, Name = "Açma & peynir",     Emoji = "🥐", Calories = 270, Protein = 10, Carbs = 32, Fat = 12, MealType = "breakfast", Category = "savory",  DietType = "vegetarian", ImageColor = "#FFF6F0" },

            new Food { Id = 21, Name = "Mercimek çorbası",    Emoji = "🍲", Calories = 180, Protein = 10, Carbs = 28, Fat = 4,  MealType = "lunch", Category = "light",  DietType = "vegan",      ImageColor = "#FFF8E8" },
            new Food { Id = 22, Name = "Tavuk şiş",           Emoji = "🍢", Calories = 340, Protein = 38, Carbs = 4,  Fat = 18, MealType = "lunch", Category = "savory", DietType = "normal",     ImageColor = "#FFF0E8" },
            new Food { Id = 23, Name = "Köfte & pilav",        Emoji = "🍖", Calories = 520, Protein = 32, Carbs = 48, Fat = 22, MealType = "lunch", Category = "heavy",  DietType = "normal",     ImageColor = "#F8F0E8" },
            new Food { Id = 24, Name = "Salata",              Emoji = "🥗", Calories = 150, Protein = 4,  Carbs = 14, Fat = 8,  MealType = "lunch", Category = "light",  DietType = "vegan",      ImageColor = "#F0F8F0" },
            new Food { Id = 25, Name = "Gözleme",             Emoji = "🫓", Calories = 350, Protein = 12, Carbs = 44, Fat = 14, MealType = "lunch", Category = "savory", DietType = "vegetarian", ImageColor = "#F8F8F0" },
            new Food { Id = 26, Name = "Ton balıklı salata",  Emoji = "🥗", Calories = 280, Protein = 28, Carbs = 12, Fat = 14, MealType = "lunch", Category = "light",  DietType = "normal",     ImageColor = "#F0F8F4" },
            new Food { Id = 27, Name = "Tavuklu makarna",     Emoji = "🍝", Calories = 450, Protein = 30, Carbs = 52, Fat = 12, MealType = "lunch", Category = "heavy",  DietType = "normal",     ImageColor = "#FFF8E0" },
            new Food { Id = 28, Name = "Sandviç",             Emoji = "🥪", Calories = 380, Protein = 18, Carbs = 40, Fat = 16, MealType = "lunch", Category = "savory", DietType = "normal",     ImageColor = "#FFF4E0" },
            new Food { Id = 29, Name = "Tavuklu wrap",        Emoji = "🌯", Calories = 360, Protein = 26, Carbs = 34, Fat = 14, MealType = "lunch", Category = "savory", DietType = "normal",     ImageColor = "#F8F8E8" },
            new Food { Id = 30, Name = "Bulgur pilavı",       Emoji = "🍚", Calories = 220, Protein = 8,  Carbs = 40, Fat = 4,  MealType = "lunch", Category = "light",  DietType = "vegan",      ImageColor = "#FFF8E0" },
            new Food { Id = 31, Name = "Hamburger",           Emoji = "🍔", Calories = 550, Protein = 28, Carbs = 42, Fat = 30, MealType = "lunch", Category = "heavy",  DietType = "normal",     ImageColor = "#F8F0E0" },
            new Food { Id = 32, Name = "Pizza",               Emoji = "🍕", Calories = 450, Protein = 18, Carbs = 52, Fat = 20, MealType = "lunch", Category = "heavy",  DietType = "vegetarian", ImageColor = "#FFF0E0" },
            new Food { Id = 33, Name = "Şnitzel",             Emoji = "🍗", Calories = 420, Protein = 28, Carbs = 30, Fat = 22, MealType = "lunch", Category = "savory", DietType = "normal",     ImageColor = "#FFF4E8" },
            new Food { Id = 34, Name = "Kısır",               Emoji = "🥗", Calories = 200, Protein = 6,  Carbs = 32, Fat = 6,  MealType = "lunch", Category = "light",  DietType = "vegan",      ImageColor = "#F0F8E8" },
            new Food { Id = 35, Name = "Tavuk döner",         Emoji = "🌯", Calories = 400, Protein = 32, Carbs = 28, Fat = 18, MealType = "lunch", Category = "savory", DietType = "normal",     ImageColor = "#FFF0E0" },
            new Food { Id = 36, Name = "Lahmacun",            Emoji = "🫓", Calories = 280, Protein = 14, Carbs = 36, Fat = 10, MealType = "lunch", Category = "savory", DietType = "normal",     ImageColor = "#FFE8D8" },
            new Food { Id = 37, Name = "Çiğ köfte",           Emoji = "🌿", Calories = 180, Protein = 6,  Carbs = 30, Fat = 4,  MealType = "lunch", Category = "light",  DietType = "vegan",      ImageColor = "#F4E8E0" },
            new Food { Id = 38, Name = "Pide",                Emoji = "🫓", Calories = 420, Protein = 20, Carbs = 48, Fat = 16, MealType = "lunch", Category = "heavy",  DietType = "normal",     ImageColor = "#FFF4E0" },
            new Food { Id = 39, Name = "Patates & köfte",     Emoji = "🍟", Calories = 520, Protein = 24, Carbs = 44, Fat = 28, MealType = "lunch", Category = "heavy",  DietType = "normal",     ImageColor = "#FFF0D8" },
            new Food { Id = 40, Name = "Beyti kebap",         Emoji = "🥩", Calories = 480, Protein = 38, Carbs = 22, Fat = 26, MealType = "lunch", Category = "heavy",  DietType = "normal",     ImageColor = "#F8E0D8" },


            new Food { Id = 41, Name = "Tavuk sote",            Emoji = "🍲", Calories = 350, Protein = 32, Carbs = 18, Fat = 16, MealType = "dinner", Category = "savory", DietType = "normal",     ImageColor = "#FFF4E8" },
            new Food { Id = 42, Name = "Et sote",               Emoji = "🥩", Calories = 420, Protein = 36, Carbs = 14, Fat = 24, MealType = "dinner", Category = "heavy",  DietType = "normal",     ImageColor = "#F8E8E0" },
            new Food { Id = 43, Name = "Tavuklu pilav",         Emoji = "🍚", Calories = 450, Protein = 30, Carbs = 52, Fat = 14, MealType = "dinner", Category = "heavy",  DietType = "normal",     ImageColor = "#FFF8E0" },
            new Food { Id = 44, Name = "Fırında köfte & patates", Emoji = "🥘", Calories = 480, Protein = 28, Carbs = 38, Fat = 24, MealType = "dinner", Category = "heavy",  DietType = "normal",     ImageColor = "#FFF0E0" },
            new Food { Id = 45, Name = "Kıymalı makarna",      Emoji = "🍝", Calories = 470, Protein = 26, Carbs = 54, Fat = 18, MealType = "dinner", Category = "heavy",  DietType = "normal",     ImageColor = "#FFF4E0" },
            new Food { Id = 47, Name = "Dolma",                Emoji = "🫒", Calories = 300, Protein = 10, Carbs = 38, Fat = 12, MealType = "dinner", Category = "savory", DietType = "vegetarian", ImageColor = "#E8F8E8" },
            new Food { Id = 48, Name = "Sarma",                Emoji = "🥬", Calories = 280, Protein = 8,  Carbs = 36, Fat = 12, MealType = "dinner", Category = "savory", DietType = "vegetarian", ImageColor = "#E8F4E0" },
            new Food { Id = 49, Name = "Izgara somon",         Emoji = "🐟", Calories = 380, Protein = 42, Carbs = 0,  Fat = 22, MealType = "dinner", Category = "savory", DietType = "normal",     ImageColor = "#FFF0F0" },
            new Food { Id = 50, Name = "Izgara tavuk",         Emoji = "🍗", Calories = 300, Protein = 36, Carbs = 2,  Fat = 14, MealType = "dinner", Category = "savory", DietType = "normal",     ImageColor = "#FFF4E8" },
            new Food { Id = 51, Name = "Sebze güveç",          Emoji = "🥘", Calories = 220, Protein = 8,  Carbs = 32, Fat = 6,  MealType = "dinner", Category = "light",  DietType = "vegan",      ImageColor = "#F0F8E8" },
            new Food { Id = 52, Name = "Ezogelin çorbası",     Emoji = "🍲", Calories = 160, Protein = 8,  Carbs = 26, Fat = 3,  MealType = "dinner", Category = "light",  DietType = "vegan",      ImageColor = "#FFE8D0" },
            new Food { Id = 53, Name = "Tarhana çorbası",      Emoji = "🍲", Calories = 150, Protein = 6,  Carbs = 24, Fat = 4,  MealType = "dinner", Category = "light",  DietType = "vegetarian", ImageColor = "#FFF0D8" },
            new Food { Id = 54, Name = "Tavuk suyu çorbası",   Emoji = "🍲", Calories = 120, Protein = 8,  Carbs = 14, Fat = 4,  MealType = "dinner", Category = "light",  DietType = "normal",     ImageColor = "#FFF8E0" },
            new Food { Id = 55, Name = "Adana kebap",          Emoji = "🥩", Calories = 450, Protein = 36, Carbs = 4,  Fat = 32, MealType = "dinner", Category = "heavy",  DietType = "normal",     ImageColor = "#F8E0D0" },
            new Food { Id = 56, Name = "Urfa kebap",           Emoji = "🥩", Calories = 420, Protein = 34, Carbs = 4,  Fat = 30, MealType = "dinner", Category = "heavy",  DietType = "normal",     ImageColor = "#F8E4D4" },
            new Food { Id = 57, Name = "Ali nazik",            Emoji = "🍖", Calories = 400, Protein = 30, Carbs = 16, Fat = 24, MealType = "dinner", Category = "savory", DietType = "normal",     ImageColor = "#F0E8E0" },
            new Food { Id = 58, Name = "Beyti sarma",          Emoji = "🌯", Calories = 480, Protein = 34, Carbs = 26, Fat = 28, MealType = "dinner", Category = "heavy",  DietType = "normal",     ImageColor = "#F8E0D8" },
            new Food { Id = 59, Name = "Ciğer kebabı",         Emoji = "🫓", Calories = 360, Protein = 32, Carbs = 12, Fat = 22, MealType = "dinner", Category = "savory", DietType = "normal",     ImageColor = "#F4E0D0" },
            new Food { Id = 60, Name = "Makarna",              Emoji = "🍝", Calories = 440, Protein = 14, Carbs = 68, Fat = 12, MealType = "dinner", Category = "heavy",  DietType = "vegetarian", ImageColor = "#FFF8E8" },


            new Food { Id = 61, Name = "Dondurma",           Emoji = "🍦", Calories = 260, Protein = 4,  Carbs = 38, Fat = 10, MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#F0F4FF" },
            new Food { Id = 62, Name = "Meyve tabağı",       Emoji = "🍇", Calories = 120, Protein = 2,  Carbs = 28, Fat = 0,  MealType = "snack", Category = "light", DietType = "vegan",      ImageColor = "#FFF0F4" },
            new Food { Id = 63, Name = "Çikolatalı kek",     Emoji = "🎂", Calories = 410, Protein = 6,  Carbs = 54, Fat = 18, MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#F4F0FF" },
            new Food { Id = 64, Name = "Kazandibi",          Emoji = "🍮", Calories = 320, Protein = 8,  Carbs = 44, Fat = 12, MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#FFF3E8" },
            new Food { Id = 65, Name = "Cevizli baklava",    Emoji = "🍯", Calories = 480, Protein = 6,  Carbs = 52, Fat = 28, MealType = "snack", Category = "sweet", DietType = "normal",     ImageColor = "#FFFBE8" },
            new Food { Id = 66, Name = "Ayran",              Emoji = "🥛", Calories = 60,  Protein = 4,  Carbs = 6,  Fat = 2,  MealType = "snack", Category = "light", DietType = "vegetarian", ImageColor = "#F0F8FF" },
            new Food { Id = 67, Name = "Mini sandviç",       Emoji = "🥪", Calories = 220, Protein = 10, Carbs = 24, Fat = 10, MealType = "snack", Category = "savory", DietType = "normal",    ImageColor = "#FFF4E0" },
            new Food { Id = 68, Name = "Kuruyemiş tabağı",   Emoji = "🥜", Calories = 350, Protein = 12, Carbs = 16, Fat = 28, MealType = "snack", Category = "light", DietType = "vegan",      ImageColor = "#F8F0E0" },
            new Food { Id = 69, Name = "Fıstıklı baklava",   Emoji = "🟢", Calories = 500, Protein = 8,  Carbs = 54, Fat = 30, MealType = "snack", Category = "sweet", DietType = "normal",     ImageColor = "#F0F8E0" },
            new Food { Id = 70, Name = "Künefe",             Emoji = "🧀", Calories = 420, Protein = 10, Carbs = 48, Fat = 22, MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#FFE8D0" },
            new Food { Id = 71, Name = "Katmer",             Emoji = "🫓", Calories = 450, Protein = 8,  Carbs = 42, Fat = 28, MealType = "snack", Category = "sweet", DietType = "normal",     ImageColor = "#FFF0D8" },
            new Food { Id = 72, Name = "Sütlü nuriye",       Emoji = "🍮", Calories = 340, Protein = 6,  Carbs = 46, Fat = 14, MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#FFF8F0" },
            new Food { Id = 73, Name = "Smoothie",           Emoji = "🥤", Calories = 180, Protein = 4,  Carbs = 36, Fat = 3,  MealType = "snack", Category = "light", DietType = "vegan",      ImageColor = "#F0F0FF" },
            new Food { Id = 74, Name = "Protein bar",        Emoji = "💪", Calories = 200, Protein = 20, Carbs = 22, Fat = 6,  MealType = "snack", Category = "light", DietType = "vegetarian", ImageColor = "#F4F0E8" },
            new Food { Id = 75, Name = "Brownie",            Emoji = "🍫", Calories = 380, Protein = 5,  Carbs = 44, Fat = 22, MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#E8E0F0" },
            new Food { Id = 76, Name = "Waffle",             Emoji = "🧇", Calories = 320, Protein = 6,  Carbs = 42, Fat = 14, MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#FFF6E0" },
            new Food { Id = 77, Name = "Lokum",              Emoji = "🟥", Calories = 150, Protein = 1,  Carbs = 36, Fat = 2,  MealType = "snack", Category = "sweet", DietType = "vegan",      ImageColor = "#FFE8F0" },
            new Food { Id = 78, Name = "Açma",               Emoji = "🥐", Calories = 240, Protein = 6,  Carbs = 30, Fat = 12, MealType = "snack", Category = "savory", DietType = "vegetarian", ImageColor = "#FFF6E8" },
            new Food { Id = 79, Name = "Muhallebi",          Emoji = "🍮", Calories = 220, Protein = 6,  Carbs = 34, Fat = 8,  MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#FFF8F4" },
            new Food { Id = 80, Name = "Sütlü çikolata",     Emoji = "🍫", Calories = 280, Protein = 4,  Carbs = 32, Fat = 16, MealType = "snack", Category = "sweet", DietType = "vegetarian", ImageColor = "#F0E8F4" }
        );
    }
}
