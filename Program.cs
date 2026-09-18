List<int> sayilar = new List<int> { 1, 3, 4, 5, 6, 7, 8, 9 };

List<int> ciftSayilar = sayilar.Where(n => n % 2 == 0).ToList();

foreach(int n in ciftSayilar)
{
    Console.WriteLine(n);
}

List<int> yirmidenBuyuk = sayilar.Where(n => n > 20).ToList();

foreach(int n in yirmidenBuyuk)
{
    Console.WriteLine(n);
}
