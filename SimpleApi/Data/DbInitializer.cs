using SimpleApi.Models;

namespace SimpleApi.Data
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Users.Any()) return;

            var users = new List<User>
            {
                new User { Name = "Alice", Email = "alice@mail.com" },
                new User { Name = "Bob", Email = "bob@mail.com" },
                new User { Name = "Charlie", Email = "charlie@mail.com" }
            };

            context.Users.AddRange(users);
            context.SaveChanges();
        }
    }
}
