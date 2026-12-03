using AgenciaViagens.Interfaces;
namespace AgenciaViagens.Models;
public abstract class PacoteViagens
{
    public string Destino { get; private set; }
    public DateTime DataSaida { get; private set; }
    public decimal ValorBase { get; private set; }
    public bool Cancelado { get; protected set; }

    protected PacoteViagens(
        string destino,
        DateTime dataSaida,
        decimal valorBase)
    {
        Destino = destino;
        DataSaida = dataSaida;
        ValorBase = valorBase;
    }

    public abstract decimal CalcularValor();
}

public class Aereo : PacoteViagens, ICancela
{
    private decimal TaxaEmbarque { get; set; }

    public Aereo(string destino, DateTime dataSaida, decimal valorBase, decimal taxaEmbarque) : base(destino, dataSaida, valorBase)
    {
        TaxaEmbarque = taxaEmbarque;
    }

    public override decimal CalcularValor()
    {
        return ValorBase + TaxaEmbarque;
    }

    public decimal Cancelar()
    {
        if (Cancelado)
        {
            Console.WriteLine("Pacote aéreo já foi cancelado.");
            return 0;
        }

        Cancelado = true;
        return CalcularValor();
    }
}

public class Rodoviario : PacoteViagens, ICancela
{
    public Rodoviario(string destino, DateTime dataSaida, decimal valorBase) : base(destino, dataSaida, valorBase)
    {
        
    }

    public override decimal CalcularValor()
    {
        return ValorBase;
    }

    public virtual decimal Cancelar()
    {
        if (Cancelado)
        {
            Console.WriteLine("Pacote rodoviário já foi cancelado.");
            return 0;
        }

        Cancelado = true;
        return CalcularValor();
    }
}

public class RodoviarioPromocional : Rodoviario
{
    public RodoviarioPromocional(string destino, DateTime dataSaida, decimal valorBase) : base(destino, dataSaida, valorBase)
    {
        
    }

    public override decimal Cancelar()
    {
        Console.WriteLine("Pacotes rodoviários promocionais não aceitam cancelamento.");

        return 0;
    }
}

public class Cruzeiro : PacoteViagens, ICancela
{
    private int QuantidadeNoites { get; set; }
    private decimal ValorPorNoite { get; set; }

    public Cruzeiro(string destino, DateTime dataSaida, decimal valorBase, int quantidadeNoites, decimal valorPorNoite) : base(destino, dataSaida, valorBase)
    {
        QuantidadeNoites = quantidadeNoites;
        ValorPorNoite = valorPorNoite;
    }

    public override decimal CalcularValor()
    {
        return ValorBase + (QuantidadeNoites * ValorPorNoite);
    }

    public decimal Cancelar()
    {
        if (Cancelado)
        {
            Console.WriteLine("Cruzeiro já foi cancelado.");
            return 0;
        }

        Cancelado = true;
        return CalcularValor();
    }
}
