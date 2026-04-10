using System;
using System.Collections.Generic;
//using System.Diagnostics;
//using System.Runtime.InteropServices.Marshalling;
//using System.Xml.Linq;
public abstract class Product
    {
    protected int id;
    protected string name;
    protected double price;
    protected int stock_quantity;
    public Product(int i,string n,double p,int sq) { 
        id=i; 
        name=n; 
        price=p; 
        stock_quantity=sq;
    }
    public abstract void showDetail();
    //{
    //    Console.WriteLine("Details of product {0} are",name);
    //    Console.WriteLine($"id :{id}");
    //    Console.WriteLine($"name :{name}");
    //    Console.WriteLine($"price :{price}");
    //    Console.WriteLine($"stock_quantity :{stock_quantity}");
    //}
    public abstract void Discount();
    
    }
 public class Electronics:Product
{
    private int warranty;
    private string brand;
    public Electronics(int i,string n,double p,int sq,int warranty,string brand) : base(i, n, p, sq)
    {
        this.warranty = warranty;
        this.brand = brand;

    }
    public override void showDetail()
    {
        Console.WriteLine("Details of product {0} are", name);
        Console.WriteLine($"id :{id}");
        Console.WriteLine($"name :{name}");
        Console.WriteLine($"price :{price}");
        Console.WriteLine($"stock_quantity :{stock_quantity}");
        Console.WriteLine($"warranty :{warranty}");
        Console.WriteLine($"brand :{brand}");
    }
    public override void Discount()
    {
        // 20% disc on electronics
        double discount_price = price * 20 / 100;
        Console.WriteLine("Discount price of {0} is {1}", name, discount_price);
        price -= discount_price;
        Console.WriteLine("New price of {0} is {1}", name, price);
    }

}
public class Clothing : Product
{
    private int size;
    private string fabric_type;
    public Clothing(int i, string n, double p, int sq, int size, string fabric_type) : base(i, n, p, sq)
    {
        this.size = size;
        this.fabric_type = fabric_type;

    }
    public override void showDetail()
    {
        Console.WriteLine("Details of product {0} are", name);
        Console.WriteLine($"id :{id}");
        Console.WriteLine($"name :{name}");
        Console.WriteLine($"price :{price}");
        Console.WriteLine($"stock_quantity :{stock_quantity}");
        Console.WriteLine($"size :{size}");
        Console.WriteLine($"fabric_type :{fabric_type}");
    }
    public override void Discount()
    {
        // 40% disc on clothing
        double discount_price = price * 40 / 100;
        Console.WriteLine("Discount price of {0} is {1}", name, discount_price);
        price -= discount_price;
        Console.WriteLine("New price of {0} is {1}", name, price);
    }
}
public class Grocery : Product
{
    private string exp_date;
    private string store_condition;
    public Grocery(int i, string n, double p, int sq, string exp_date, string store_condition) : base(i, n, p, sq)
    {
        this.exp_date = exp_date;
        this.store_condition = store_condition;

    }
    public override void showDetail()
    {
        Console.WriteLine("Details of product {0} are", name);
        Console.WriteLine($"id :{id}");
        Console.WriteLine($"name :{name}");
        Console.WriteLine($"price :{price}");
        Console.WriteLine($"stock_quantity :{stock_quantity}");
        Console.WriteLine($"expiry date :{exp_date}");
        Console.WriteLine($"storage condition :{store_condition}");
    }
    public override void Discount()
    {
        // 35% disc on grocery
        double discount_price = price * 35 / 100;
        Console.WriteLine("Discount price of {0} is {1}", name, discount_price);
        price -= discount_price;
        Console.WriteLine("New price of {0} is {1}", name, price);
    }
}