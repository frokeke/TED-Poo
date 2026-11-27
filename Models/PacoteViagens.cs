namespace AgenciaViagens.Models;

public abstract class PacoteViagens
{
    public string Destino;
    public string DataSaida;
    public abstract float ValorBase;
    public bool Cancelado;
    private virtual calcularValor(float ValorBase, float Aditivo)
    {
        float ValorTotal = ValorBase;
    }
}

public class Aereo : PacoteViagens
{
    private float AditivoAereo{get; set;} // Taxa de Embarque
    override calcularValor(float ValorBase, float AditivoAereo)
    {
        float ValorTotal = ValorBase + AditivoAereo;
    }
}

public class Rodoviario : PacoteViagens
{
    override calcularValor(float ValorBase)
    {
        float ValorTotal = ValorBase;
    }
}

public class Cruzeiro : PacoteViagens
{
    private float ValorBase{get; set;} // Taxa per Noite
    override calcularValor(float ValorBase, float AditivoCruzeiro)
    {
        float ValorTotal = ValorBase + AditivoAereo;
    }
}