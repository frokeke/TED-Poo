using AgenciaViagens.Interfaces;
namespace AgenciaViagens.Models;

public class SeguroViagem : ICancela
{
    public decimal Valor { get; private set; }

    private bool Cancelado;

    public SeguroViagem(decimal valor)
    {
        Valor = valor;
    }

    public decimal Cancelar()
    {
        if (Cancelado)
        {
            Console.WriteLine("Seguro já foi cancelado.");
            return 0;
        }

        Cancelado = true;
        return Valor;
    }
}
