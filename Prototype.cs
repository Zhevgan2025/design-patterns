using System;

class Adidas
{
    public string model { get; set; }
    public double size { get; set; }
    public string color { get; set; }
    public double price { get; set; }

    public Adidas(string model, double size, string color, double price)
    {
        this.model = model;
        this.size = size;
        this.color = color;
        this.price = price;
    }

    public Adidas Clone()
    {
        return (Adidas)this.MemberwiseClone();
    }

}



