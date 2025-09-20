namespace BlazingPizza.Data;

public class PizzaService
{
    public Task<Pizza[]> GetPizzasAsync()
    {
        // Normally you'd fetch data from a database here.
        // For now, imagine this comes from a data source.
        return Task.FromResult(new Pizza[]
        {
            new Pizza { PizzaId = 1, Name = "Margherita", Description = "Classic tomatoes and basil", Price = 9.99M, Vegetarian = true, Vegan = false },
            new Pizza { PizzaId = 2, Name = "Pepperoni", Description = "Lots of pepperoni and cheese", Price = 10.99M, Vegetarian = false, Vegan = false },
            new Pizza { PizzaId = 3, Name = "Veggie Delight", Description = "A pizza full of veggies", Price = 11.50M, Vegetarian = true, Vegan = true }
        });
    }
}
