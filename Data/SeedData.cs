namespace BlazingPizza.Data;

public static class SeedData
{
    public static void Initialize(PizzaStoreContext db)
    {
        if (db.Specials.Any()) return; // don’t reseed

        var specials = new PizzaSpecial[]
        {
            new PizzaSpecial { Name = "Basic Cheese Pizza", Description = "Cheesy & delicious", BasePrice = 9.99m, ImageUrl = "img/pizzas/cheese.jpg" },
            new PizzaSpecial { Name = "Baconatorizor", Description = "Every kind of bacon!", BasePrice = 11.99m, ImageUrl = "img/pizzas/bacon.jpg" },
            new PizzaSpecial { Name = "Classic Pepperoni", Description = "Blazing hot classic", BasePrice = 10.50m, ImageUrl = "img/pizzas/pepperoni.jpg" },
            new PizzaSpecial { Name = "Buffalo Chicken", Description = "Spicy chicken + bleu cheese", BasePrice = 12.75m, ImageUrl = "img/pizzas/meaty.jpg" },
            new PizzaSpecial { Name = "Mushroom Lovers", Description = "Loaded with mushrooms", BasePrice = 11.00m, ImageUrl = "img/pizzas/mushroom.jpg" },
            new PizzaSpecial { Name = "Veggie Delight", Description = "Like salad, but pizza", BasePrice = 11.50m, ImageUrl = "img/pizzas/salad.jpg" },
            new PizzaSpecial { Name = "Margherita", Description = "Tomato & basil classic", BasePrice = 9.99m, ImageUrl = "img/pizzas/margherita.jpg" }
        };

        db.Specials.AddRange(specials);
        db.SaveChanges();
    }
}
