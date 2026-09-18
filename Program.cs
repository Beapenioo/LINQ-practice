List<int> sayilar = new List<int> { 1, 3, 4, 5, 6, 7, 8, 9 };

List<int> ciftSayilar = sayilar.Where(n => n % 2 == 0).ToList();

foreach (int n in ciftSayilar)
{
    Console.WriteLine(n);
}

List<int> yirmidenBuyuk = sayilar.Where(n => n > 20).ToList();

foreach (int n in yirmidenBuyuk)
{
    Console.WriteLine(n);
}

List<int> kup = sayilar.Select(n => n * n * n).ToList();

foreach (int n in kup)
{
    Console.WriteLine(n);
}

List<int> ciftSayilarinKaresi = sayilar.Where(n => n % 2 == 0).Select(n => n * n).ToList();

foreach (int n in ciftSayilarinKaresi)
{
    Console.WriteLine(n);
}

List<int> tersSirali = sayilar.OrderByDescending(n => n).ToList();

foreach (int n in tersSirali)
{
    Console.WriteLine(n);
}

bool boolOndanBuyuk = sayilar.Any(n => n > 10);
Console.WriteLine(boolOndanBuyuk);

int toplam = sayilar.Sum();
Console.WriteLine(toplam);

int enBuyuk = sayilar.Max();
Console.WriteLine(enBuyuk);

int ilkYuzdenBuyuk = sayilar.FirstOrDefault(n => n > 100);
Console.WriteLine(ilkYuzdenBuyuk);

