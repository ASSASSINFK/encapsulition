using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System;

class Bengal : Kaplan
{
    public Bengal (string ad, int yas, string tur, string cins) : base(ad, yas, tur, cins)
    {
        Console.WriteLine("Bengal constructeri calıştı");
    }
}
class Kaplan: Hayvan
{
    public string cins;
    public Kaplan(string ad, int yas, string tur, string cins) : base(ad, yas, tur)
    {
        this.cins = cins;
        Console.WriteLine("Kaplan constructeri calıştı");
    }

}
class Hayvan {
    public string ad;
    public int  yas;
    public string tur;

    public Hayvan(string ad ,int yas,string tur)
    {
       this.ad = ad;
        this.yas = yas;
        this.tur = tur;

        Console.WriteLine("Hayvan constructeri calıştı");
    }

}

class Program
{
    static void Main(string[] args)
    {
        Bengal bengal = new Bengal("Aslan",5,"Kedi","Bengal");
        bengal.ad = "Hayvan";


    }
}

