/*
Cenário A · Agência de Viagens Rota Livre
"Somos uma agência pequena e queremos um sistema para organizar nossas vendas.

Vendemos pacotes de viagem de vários tipos: aéreos, rodoviários e, em breve, cruzeiros. Todo pacote tem destino, data de saída e um valor base. Mas aqui ninguém compra 'um pacote' sem saber de que tipo ele é: o cliente sempre escolhe um aéreo, um rodoviário ou outro tipo específico.

O preço final muda conforme o tipo. No aéreo somamos a taxa de embarque; no rodoviário cobramos só o valor base; no cruzeiro o valor depende de quantas noites o passageiro fica a bordo. Quando entrar um tipo novo de pacote, não queremos mexer no resto do sistema.

Uma reserva nunca pode existir sem o pacote escolhido e sem pelo menos um passageiro. Depois de confirmada, ninguém de fora deveria conseguir alterar o valor pago nem o CPF de um passageiro. Já tivemos problema com isso no sistema antigo.

Também vendemos seguro-viagem, que não tem nada a ver com pacote. Mas tanto alguns pacotes quanto o seguro podem ser cancelados com reembolso, e queremos tratar todos os 'canceláveis' do mesmo jeito, sem um código diferente para cada um. O pacote rodoviário promocional, por exemplo, não aceita cancelamento.

Nossos guias turísticos acompanham vários pacotes ao longo do ano. Se um pacote deixar de ser vendido, o guia continua trabalhando com a gente. Já os passageiros de uma reserva só fazem sentido dentro daquela reserva."

O que o cliente quer ver funcionando

Pelo menos dois tipos de pacote, cada um calculando o preço final do seu jeito.
Reservas sendo criadas com pacote e passageiros, mostrando o valor total.
Um seguro-viagem sendo vendido.
Uma lista com pacotes e seguros sendo cancelada de uma vez, mostrando o reembolso de quem aceita cancelamento.
Um guia associado a mais de um pacote.
Uma tentativa de fazer algo que as regras proíbem (por exemplo, reserva sem passageiro ou valor negativo) sendo barrada pelo próprio sistema.
*/

using System;
using System.Collections.Generic;
using AgenciaViagens.Models;
using AgenciaViagens.Interfaces;

public class Program
{
    public static void Main()
    {

        var pacoteAereo = new Aereo("Teresina", new DateTime(2027, 1, 15), 2000m, 250m);

        var pacoteRodoviario = new Rodoviario("Curitiba", new DateTime(2027, 2, 10), 800m);

        var pacotePromocional = new RodoviarioPromocional("Carapicuiba", new DateTime(2027, 3, 5), 500m);

        var pacoteCruzeiro = new Cruzeiro("Tipora", new DateTime(2027, 4, 10), 1000m, 5, 200m);

        var passageiros = new List<Passageiro>
        {
            new Passageiro("Ryan", "12345678900"),
            new Passageiro("Leticia", "98765432100")
        };


        var reserva = new Reserva(pacoteAereo, passageiros);

        Console.WriteLine("\n----- RESERVA -----");

        Console.WriteLine($"Destino: {reserva.Pacote.Destino}");
        Console.WriteLine($"Passageiros: {reserva.Passageiros.Count}");
        Console.WriteLine($"Valor total: R$ {reserva.ValorTotal:F2}");

        reserva.Confirmar(2250m);

        Console.WriteLine($"Valor pago: R$ {reserva.ValorPago:F2}");
        Console.WriteLine($"Confirmada: {reserva.Confirmada}");

        var seguro = new SeguroViagem(150m);

        Console.WriteLine("\n----- SEGURO-VIAGEM -----");
        Console.WriteLine($"Valor: R$ {seguro.Valor:F2}");

        var guia = new Guia("Lukas");

        guia.AssociarPacote(pacoteAereo);
        guia.AssociarPacote(pacoteRodoviario);
        guia.AssociarPacote(pacoteCruzeiro);

        Console.WriteLine("\n----- GUIA TURÍSTICO -----");

        Console.WriteLine($"Nome: {guia.Nome}");
        Console.WriteLine($"Pacotes associados: {guia.Pacotes.Count}");

        Console.WriteLine("\n----- PREÇOS DOS PACOTES -----");

        Console.WriteLine($"Aéreo: R$ {pacoteAereo.CalcularValor():F2}");

        Console.WriteLine($"Rodoviário: R$ {pacoteRodoviario.CalcularValor():F2}");

        Console.WriteLine($"Cruzeiro: R$ {pacoteCruzeiro.CalcularValor():F2}");

        List<ICancela> cancelaveis = new()
        {
            pacoteAereo,
            pacoteRodoviario,
            pacoteCruzeiro,
            seguro
        };

        Console.WriteLine("\n----- CANCELAMENTOS -----");

        foreach (ICancela item in cancelaveis)
        {
            decimal reembolso = item.Cancelar();

            Console.WriteLine($"Reembolso: R$ {reembolso:F2}");
        }

        Console.WriteLine("\n----- PACOTE PROMOCIONAL -----");

        decimal reembolsoPromocional = pacotePromocional.Cancelar();

        Console.WriteLine($"Reembolso: R$ {reembolsoPromocional:F2}");

        Console.WriteLine("\n----- TESTE DE VALIDAÇÃO -----");

        var reservaInvalida = new Reserva(pacoteRodoviario, new List<Passageiro>());

        Console.WriteLine("\n----- TESTE DE VALOR INVALIDO -----");

        var pacoteInvalido = new Rodoviario("Porto Velho", DateTime.Now, -100m);

        Console.WriteLine($"Valor do pacote inválido: R$ {pacoteInvalido.CalcularValor():F2}");
    }
}
