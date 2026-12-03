namespace AgenciaViagens.Models;

public class Passageiro
{
    public string Nome { get; private set; }
    public string CPF { get; private set; }

    public Passageiro(string nome, string cpf)
    {
        Nome = nome;
        CPF = cpf;
    }
}
