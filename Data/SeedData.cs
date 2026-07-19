using Microsoft.AspNetCore.Identity;
using ShawnBookshop.Models;

namespace ShawnBookshop.Data
{
    public static class SeedData
    {
        public static async Task InitializeAsync(IServiceProvider services)
        {
            var context = services.GetRequiredService<AppDbContext>();
            await context.Database.EnsureCreatedAsync();

            // Roles & Admin user
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            string[] roles = { "Admin", "Cashier" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            if (await userManager.FindByEmailAsync("admin@shawnbookshop.co.ke") is null)
            {
                var admin = new ApplicationUser
                {
                    UserName = "admin@shawnbookshop.co.ke",
                    Email = "admin@shawnbookshop.co.ke",
                    FullName = "Shop Administrator",
                    EmailConfirmed = true
                };
                var result = await userManager.CreateAsync(admin, "Admin@123");
                if (result.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
            }

            if (context.Categories.Any()) return; // already seeded

            var fiction = new Category { Name = "Fiction", Description = "Novels and imaginative literature" };
            var nonFiction = new Category { Name = "Non-Fiction", Description = "Biographies, history and facts" };
            var academic = new Category { Name = "Academic", Description = "Textbooks and study guides" };
            var children = new Category { Name = "Children", Description = "Books for young readers" };
            context.Categories.AddRange(fiction, nonFiction, academic, children);

            var ngugi = new Author { FullName = "Ngũgĩ wa Thiong'o", Nationality = "Kenyan" };
            var achebe = new Author { FullName = "Chinua Achebe", Nationality = "Nigerian" };
            var rowling = new Author { FullName = "J.K. Rowling", Nationality = "British" };
            var newton = new Author { FullName = "Isaac Newton", Nationality = "British" };
            context.Authors.AddRange(ngugi, achebe, rowling, newton);

            context.SaveChanges();

            context.Books.AddRange(
                new Book { Title = "Weep Not, Child", AuthorId = ngugi.Id, CategoryId = fiction.Id, Price = 850, StockQuantity = 30, Isbn = "9780435905131" },
                new Book { Title = "Things Fall Apart", AuthorId = achebe.Id, CategoryId = fiction.Id, Price = 900, StockQuantity = 25, Isbn = "9780385474542" },
                new Book { Title = "Harry Potter and the Philosopher's Stone", AuthorId = rowling.Id, CategoryId = children.Id, Price = 1500, StockQuantity = 40, Isbn = "9780747532699" },
                new Book { Title = "Principles of Mathematics", AuthorId = newton.Id, CategoryId = academic.Id, Price = 2200, StockQuantity = 15, Isbn = "9780000000015" },
                new Book { Title = "A Grain of Wheat", AuthorId = ngugi.Id, CategoryId = fiction.Id, Price = 950, StockQuantity = 3, ReorderLevel = 5, Isbn = "9780435905148" }
            );

            var customer = new Customer { FullName = "Walk-in Customer", Phone = "0700000000" };
            context.Customers.Add(customer);

            context.SaveChanges();
        }
    }
}
