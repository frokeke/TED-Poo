# T.E.D. Programação Orientada a Objetos

### Cenário escolhido: A - Agência de Viagens _Rota Livre_
### Aluno: Lukas Borges

## Descrição do Cenário

````
"Somos uma agência pequena e queremos um sistema para organizar nossas vendas.

Vendemos pacotes de viagem de vários tipos: aéreos, rodoviários e, em breve, cruzeiros. Todo pacote tem destino, data de saída e um valor base. Mas aqui ninguém compra 'um pacote' sem saber de que tipo ele é: o cliente sempre escolhe um aéreo, um rodoviário ou outro tipo específico.

O preço final muda conforme o tipo. No aéreo somamos a taxa de embarque; no rodoviário cobramos só o valor base; no cruzeiro o valor depende de quantas noites o passageiro fica a bordo. Quando entrar um tipo novo de pacote, não queremos mexer no resto do sistema.

Uma reserva nunca pode existir sem o pacote escolhido e sem pelo menos um passageiro. Depois de confirmada, ninguém de fora deveria conseguir alterar o valor pago nem o CPF de um passageiro. Já tivemos problema com isso no sistema antigo.

Também vendemos seguro-viagem, que não tem nada a ver com pacote. Mas tanto alguns pacotes quanto o seguro podem ser cancelados com reembolso, e queremos tratar todos os 'canceláveis' do mesmo jeito, sem um código diferente para cada um. O pacote rodoviário promocional, por exemplo, não aceita cancelamento.

Nossos guias turísticos acompanham vários pacotes ao longo do ano. Se um pacote deixar de ser vendido, o guia continua trabalhando com a gente. Já os passageiros de uma reserva só fazem sentido dentro daquela reserva."

````

## Objetivo do Cenário(ou, o que o cliente quer ver funcionando)

````
Pelo menos dois tipos de pacote, cada um calculando o preço final do seu jeito.
Reservas sendo criadas com pacote e passageiros, mostrando o valor total.
Um seguro-viagem sendo vendido.
Uma lista com pacotes e seguros sendo cancelada de uma vez, mostrando o reembolso de quem aceita cancelamento.
Um guia associado a mais de um pacote.
Uma tentativa de fazer algo que as regras proíbem (por exemplo, reserva sem passageiro ou valor negativo) sendo barrada pelo próprio sistema.
`````

# Decisões tomadas e justificativas

### Quanto ao uso de interface

Escolhi utilizar uma interface para garantir que as regras de negócio fossem aplicadas corretamente, visto que no cenário escolhido ua das regras era que pedidos podem ser cancelados, porém, nem todos. E, ao meu ver, uma interface era a melhor maneira de lidar com isto.

### Quanto à separação em diferentes arquivos (e namespaces)

Esta escolha foi, principalmente em função de leitura, pois percebi que, caso inserisse tudo em apenas um arquivo Program haveria muito trabalho para ler e compreender o código. Por conta disso, decidi separar os arquivos em duas pastas, uma para Models(onde há classes e modelos para entidades) e Interfaces(onde há uma interface)

### Quanto a utilização de classes abstratas

Classes abstratas(como PacoteViagens) foram utilizadas visando dinamicidade para a criação de outras classes semelhantes, como por exemplo todos os diferentes tipos de pacotes de viagem que tinham apenas pequenas alterações de um para outro.