//while döngüsü ile faktöriyel hesabı yapın.Faktöriyel 1'den sayıyı kadar olan sayıların çarpımıdır.
//4! 4+3+2+1 işleminin sonucudur.

// Kullanıcıdan sayı alma
Console.Write("Faktöriyeli hesaplanacak sayıyı girin: ");
int sayi = Convert.ToInt32(Console.ReadLine());

// Negatif sayı kontrolü
if (sayi < 0)
{
    Console.WriteLine("Negatif sayıların faktöriyeli hesaplanamaz.");
}
else
{
    int geciciSayi = sayi;
    long faktoriyel = 1;
    // Sonuç büyük çıkabileceği için 'long' kullandık

    // while döngüsü ile geriye doğru çarpma işlemi
    while (geciciSayi > 1)
    {
        faktoriyel *= geciciSayi; // faktoriyel = faktoriyel * geciciSayi;
        geciciSayi--;            // Sayıyı 1 azaltır
    }

    // Sonucu ekrana yazdırma
    Console.WriteLine($"{sayi}! = {faktoriyel}");
}