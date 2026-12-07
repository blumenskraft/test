using System;
using static System.Console;
using System.Globalization;
class CookieDemo
{
    static void Main()
    {
        // Write your code here
        Write("Enter a name: ");
        string name = ReadLine();
        OrderList order = new OrderList();
        while (name != "done")
        {
            Write("Enter cookie type: ");
            string type = ReadLine();
            Write("Enter how many dozens: ");
            int dozens = Convert.ToInt32(ReadLine());
            Write("Is this a special order? (yes/no): ");
            string specialOrder = ReadLine();
            
            if (specialOrder == "yes")
            {
                SpecialCookieOrder specialCookieOrder = new SpecialCookieOrder();
                specialCookieOrder.Name = name;
                specialCookieOrder.CookieType = type;
                Write("Why is this a special order? ");
                string specialReason = ReadLine();
                specialCookieOrder.SpecialDescription = specialReason;
                specialCookieOrder.Dozens = dozens;
                order.AddOrder(specialCookieOrder);
            }
            if (specialOrder == "no")
            {
                CookieOrder cookieOrder = new CookieOrder();
                cookieOrder.Name = name;
                cookieOrder.CookieType = type;
                cookieOrder.Dozens = dozens;
                order.AddOrder(cookieOrder);
            }
            Write("\nEnter a name: ");
            name = ReadLine();
        }
        WriteLine("\nOrders listed:");
        order.PrintOrder();
    }
}
public class CookieOrder
{
    protected int dozens;
    public int orderNum;
    private string name;
    public string cookieType;
    public const int lowPrice = 13;
    public const int highPrice = 15;
    public const int cutOff = 2;
    public int OrderNum
    {
        get
        {
            return orderNum;
        }
        set
        {
            orderNum = value;
        }
    }
    public string Name
    {
        get
        {
            return name;
        }
        set
        {
            name = value;
        }
    }
    public string CookieType
    {
        get
        {
            return cookieType;
        }
        set
        {
            cookieType = value;
        }
    }
    public virtual int Dozens
    {
        get
        {
            return dozens;
        }
        set
        {
            dozens = value;
            if (dozens <= cutOff)
            {
                TotalPrice = dozens * highPrice;
            }
            else
            {
                TotalPrice = dozens * highPrice + (dozens - cutOff) * lowPrice;
            }

        }

    }
    public double TotalPrice { get; set; }
}
public class SpecialCookieOrder : CookieOrder
{
    public CookieOrder cookieOrder;
    private const int PRICE_CUTOFF = 40;
    private const int LOW_SPECIAL = 8;
    private const int HIGH_SPECIAL = 10;
    public string specialDescription;
    public string SpecialDescription
    {
        get
        {
            return specialDescription;
        } 
        set
        {
             specialDescription = value;
        }
    }
    public virtual int Dozens
    {
        set
        {
            dozens = value;
            if (dozens <= cutOff)
            {
                TotalPrice = dozens * highPrice;
            }
            else
            {
                TotalPrice = dozens * highPrice + (dozens - cutOff) * lowPrice;
            }
            if (TotalPrice < PRICE_CUTOFF)
            {
                TotalPrice += HIGH_SPECIAL;
            }
            else
            {
                TotalPrice += LOW_SPECIAL;
            }
        }
    }
}
public class OrderList
{
    public List<CookieOrder> CookieOrders { get; set; } = new List<CookieOrder>();

    public void AddOrder(CookieOrder cookieOrder)
    {

        CookieOrders.Add(cookieOrder);

    }
    public void PrintOrder()
    {
        int count = 100;
        foreach (var cookieOrder in CookieOrders)
        {
            count++;
            cookieOrder.OrderNum = count;
            WriteLine($"Order #{cookieOrder.OrderNum}\t{cookieOrder.Name}");
            if (cookieOrder is SpecialCookieOrder specialCookieOrder)
            {
                WriteLine($"\ttype: {specialCookieOrder.SpecialDescription} {cookieOrder.CookieType}");
            }
            else
            {
                WriteLine($"\ttype: {cookieOrder.CookieType}");
            }
            WriteLine($"\t{cookieOrder.Dozens} dozen(s) --- {cookieOrder.TotalPrice.ToString("C", new CultureInfo("en-US"))}");
        }
    }

}
