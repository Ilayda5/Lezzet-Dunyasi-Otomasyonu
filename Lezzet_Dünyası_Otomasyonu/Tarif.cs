using System.Collections.Generic;
using System.Drawing;

public class Tarif
{
    public string Ad { get; set; }
    public string Kategori { get; set; }
    public string Sure { get; set; }
    public string Kisi { get; set; }
    public string Kalori { get; set; }
    public string Hazirlanis { get; set; }
    public List<string> Malzemeler { get; set; } = new List<string>();

    public Image Asama1 { get; set; }
    public Image Asama2 { get; set; }
    public Image Asama3 { get; set; }

    public override string ToString() { return Ad; }
}

public static class Veri
{
    public static List<Tarif> Tarifler = new List<Tarif>();
}