namespace AgenciaViagens.Models;

public class Reserva
{
    public PacoteViagens Pacote { get; private set; }

    private readonly List<Passageiro> passageiros = new();

    public IReadOnlyList<Passageiro> Passageiros => passageiros.AsReadOnly();

    public decimal ValorTotal { get; private set; }

    public decimal ValorPago { get; private set; }

    public bool Confirmada { get; private set; }

    public Reserva(PacoteViagens pacote, List<Passageiro> passageiros)
    {
        if (pacote == null)
        {
            Console.WriteLine("Erro: a reserva precisa de um pacote.");
            Pacote = null!;
            return;
        }

        if (passageiros == null || passageiros.Count == 0)
        {
            Console.WriteLine("Erro: a reserva precisa de pelo menos um passageiro.");

            Pacote = pacote;
            return;
        }

        Pacote = pacote;
        this.passageiros.AddRange(passageiros);

        ValorTotal = pacote.CalcularValor();
    }

    public void Confirmar(decimal valorPago)
    {
        if (valorPago < 0)
        {
            Console.WriteLine("Erro: valor pago não pode ser negativo.");
            return;
        }

        ValorPago = valorPago;
        Confirmada = true;

        Console.WriteLine("Reserva confirmada com sucesso!");
    }
}
