PRICE<object>[] items = new PRICE<object>[8];

for (int i = 0; i < 8; i++)
{
    Console.Write("Введите идентификатор товара: ");
    object id = int.Parse(Console.ReadLine());
    Console.Write("Введите название магазина: ");
    string shop = Console.ReadLine();
    Console.Write("Введите стоимость в рублях: ");
    double price = double.Parse(Console.ReadLine());

    items[i] = new PRICE<object>(id, shop, price);
}

Array.Sort(items);

Console.Write("Введите название магазина для поиска: ");
string searchShop = Console.ReadLine();

bool found = false;
for (int i = 0; i < items.Length; i++)
{
    if (items[i].Shop == searchShop)
    {
        Console.WriteLine(items[i]);
        found = true;
    }
}

if (!found)
{
    Console.WriteLine("Такого магазина нет.");
}

PRICE<object> cloned = (PRICE<object>)items[0].Clone();
Console.WriteLine("Клон: " + cloned);

IComparer<PRICE<object>> comparer = new PriceCompareById();
Array.Sort(items, comparer);
foreach (var item in items)
{
    Console.WriteLine(item);
}

class PRICE<T> : ICloneable, IComparable
{
    public T Id { get; }
    public string Shop { get; set; }
    public double Price { get; set; }

    public PRICE(T id, string shop, double price)
    {
        Id = id;
        Shop = shop;
        Price = price;
    }

    public object Clone()
    {
        return new PRICE<T>(Id, Shop, Price);
    }

    public int CompareTo(object obj)
    {
        if (obj is PRICE<T> other)
            return Shop.CompareTo(other.Shop);
        else throw new ArgumentException("Некорректное значение");
    }

    public override string ToString()
    {
        return "ID:" + Id + ", Магазин:" + Shop + ", Цена:" + Price + "F2 руб.";
    }
}

class PriceCompareById : IComparer<PRICE<object>>
{
    public int Compare(PRICE<object> x, PRICE<object> y)
    {
        if (x is null || y is null)
            throw new ArgumentException("Некорректные значения");
        return x.Id.ToString().CompareTo(y.Id.ToString());
    }
}
