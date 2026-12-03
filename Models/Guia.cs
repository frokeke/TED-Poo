namespace AgenciaViagens.Models;

public class Guia
{
    public string Nome { get; private set; }

    private readonly List<PacoteViagens> pacotes = new();

    public IReadOnlyList<PacoteViagens> Pacotes => pacotes.AsReadOnly();

    public Guia(string nome)
    {
        Nome = nome;
    }

    public void AssociarPacote(PacoteViagens pacote)
    {
        if (pacote == null)
        {
            Console.WriteLine("Não é possível associar um pacote nulo.");
            return;
        }

        pacotes.Add(pacote);
    }
}
