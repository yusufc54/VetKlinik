namespace VetKlinik.Models;

public class Pet
{
    public int Id { get; set; }
    public string Ad { get; set; } = string.Empty;
    public string Tur { get; set; } = string.Empty;
    public string Irk { get; set; } = string.Empty;
    public double Kilo { get; set; }
}