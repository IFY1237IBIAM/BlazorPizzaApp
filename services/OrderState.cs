public void RemoveConfiguredPizza(Pizza pizza)
{
    Order.Pizzas.Remove(pizza);
}
public void ResetOrder()
{
    Order = new Order();
}
