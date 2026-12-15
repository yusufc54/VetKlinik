using VetKlinik.Models;

namespace VetKlinik.Services;

public interface VeterinerServisiArayuz
{
    List<Veteriner> TumunuGetir();
    Veteriner? IdIleGetir(int id);
}