namespace AgenciaViagens.Models;

public class Reserva
{
    public PacoteViagem Pacote{get;}
    private List<Passageiro> passageiros = new();
    public float ValorTotal{get;}
    public bool Cancelado;
    public Reserva(var PacoteViagem, var Passageiro)
    {
        
    }
}