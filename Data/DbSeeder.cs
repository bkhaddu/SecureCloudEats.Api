using SecureCloudEats.Api.Models;

namespace SecureCloudEats.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, IConfiguration configuration)
    {
        if (!context.Users.Any(x => x.Role == "Admin"))
        {
            var bootstrapAdminPassword = configuration["BootstrapAdmin:Password"];

            if (string.IsNullOrWhiteSpace(bootstrapAdminPassword))
            {
                throw new InvalidOperationException(
                    "Missing BootstrapAdmin:Password. Set it in secrets/env for first admin creation."
                );
            }

            var admin = new AppUser
            {
                FullName = "System Admin",
                Email = "admin@securecloudeats.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(bootstrapAdminPassword),
                Role = "Admin",
                IsActive = true
            };

            context.Users.Add(admin);
        }

        if (!context.Restaurants.Any())
        {
            context.Restaurants.AddRange(CreateDemoRestaurants());
        }

        await context.SaveChangesAsync();
    }

    private static List<Restaurant> CreateDemoRestaurants()
    {
        var restaurantNames = new[]
        {
            "Biryani Blues", "Haldiram's", "Wow! Momo", "Keventers", "Barbeque Nation",
            "Subway", "Pizza Hut", "Domino's Pizza", "KFC", "McDonald's",
            "Burger King", "Faasos", "Behrouz Biryani", "Oven Story Pizza", "The Belgian Waffle Co.",
            "Momo King", "Chai Point", "Sagar Ratna", "Bikanervala", "Nirula's",
            "Pind Balluchi", "Mainland China", "China Garden", "Bikkgane Biryani", "Gopal's 56",
            "Rolls King", "Amritsari Express", "Dosa Plaza", "Biryani By Kilo", "FreshMenu",
            "The Good Bowl", "Taco Bell", "Nando's", "Costa Coffee", "Cafe Coffee Day",
            "Starbucks", "Punjab Grill", "Moti Mahal Delux", "Kake Da Hotel", "Sandoz",
            "Khan Chacha", "Karim's", "Rajinder Da Dhaba", "Peshawri", "Mamagoto",
            "Bercos", "Giani's", "Baskin Robbins", "Natural Ice Cream", "Social"
        };

        var localities = new[]
        {
            "Connaught Place", "Karol Bagh", "Saket", "Dwarka", "Rohini",
            "Vasant Kunj", "Noida Sector 18", "Gurgaon CyberHub", "Pitampura", "Lajpat Nagar"
        };

        const string city = "New Delhi";
        const decimal baseLat = 28.6139m;
        const decimal baseLng = 77.2090m;

        var menuTemplates = new (string Name, string Category, decimal Price, string ImageUrl)[]
        {
            ("Paneer Butter Masala", "Main Course", 289, "https://images.unsplash.com/photo-1631452180519-c014fe946bc7"),
            ("Veg Biryani", "Biryani", 249, "https://images.unsplash.com/photo-1563379091339-03246963d96c"),
            ("Masala Dosa", "South Indian", 179, "https://images.unsplash.com/photo-1668236543090-82eba5ee5976"),
            ("Chole Bhature", "North Indian", 199, "https://images.unsplash.com/photo-1626132647523-66f5bf380027"),
            ("Hakka Noodles", "Chinese", 219, "https://images.unsplash.com/photo-1612929633738-8fe44f7ec841"),
            ("Margherita Pizza", "Pizza", 299, "https://images.unsplash.com/photo-1601924582970-9238bcb495d9"),
            ("Aloo Tikki Burger", "Burgers", 169, "https://images.unsplash.com/photo-1550547660-d9450f859349"),
            ("Tandoori Momos", "Snacks", 189, "https://images.unsplash.com/photo-1626776876729-bab4369a5a5d"),
            ("Cold Coffee", "Beverages", 149, "https://images.unsplash.com/photo-1461023058943-07fcbe16d735"),
            ("Gulab Jamun", "Desserts", 129, "https://images.unsplash.com/photo-1601050690597-df0568f70950")
        };

        var restaurants = new List<Restaurant>();

        for (var i = 1; i <= 50; i++)
        {
            var locality = localities[(i - 1) % localities.Length];
            var latOffset = ((i - 1) % 10) * 0.008m;
            var lngOffset = ((i - 1) / 10) * 0.01m;

            var restaurant = new Restaurant
            {
                Name = restaurantNames[i - 1],
                Address = $"{locality}, {city}",
                Latitude = baseLat + latOffset,
                Longitude = baseLng + lngOffset,
                IsActive = true
            };

            foreach (var menu in menuTemplates)
            {
                restaurant.FoodItems.Add(new FoodItem
                {
                    Name = menu.Name,
                    Category = menu.Category,
                    Price = menu.Price + (i % 3) * 10,
                    ImageUrl = $"{menu.ImageUrl}?auto=format&fit=crop&w=900&q=80",
                    IsAvailable = true
                });
            }

            restaurants.Add(restaurant);
        }

        return restaurants;
    }
}
