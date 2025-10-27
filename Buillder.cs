using System;
class Pizza
{
    public string Dough { get; set; }
    public string Sauce { get; set; }
    public string Topping { get; set; }

    public override string ToString() => $"Pizza: {Dough}, {Sauce}, {Topping}";
}


class PizzaBuilder
{
    private readonly Pizza _p = new Pizza();

    public PizzaBuilder SetDough(string d) { _p.Dough = d; return this; }
    public PizzaBuilder SetSauce(string s) { _p.Sauce = s; return this; }
    public PizzaBuilder SetTopping(string t) { _p.Topping = t; return this; }

    public Pizza Build() => _p;             
}


//void BuilderDemo()
//{
//    var pizza = new PizzaBuilder()
//        .SetDough("thin")
//        .SetSauce("tomato")
//        .SetTopping("cheese")
//        .Build();

//    Console.WriteLine(pizza);
//}
