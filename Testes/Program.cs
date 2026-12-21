// Testes da conta, sem banco de dados e sem pacote de testes.
// Rodar: dotnet run --project Testes
using App.Models;

var falhas = 0;

Conferir("Aparelho sem defeito", 2100m, new string[0],
    total: 2100m, limite: 0m, arredondamento: 0m);

// 30% + 10% = 40%
Conferir("Dois defeitos", 2100m, new[] { "tela", "bateria" },
    total: 1260m, limite: 0m, arredondamento: 0m);

// As seis partes somam 81%; o desconto para em 80% e devolve 1%
Conferir("Limite de 80%", 2100m, new[] { "tela", "tampa", "camera", "botoes", "conector", "bateria" },
    total: 420m, limite: 21m, arredondamento: 0m);

// 900 - 6% = 846, que desce para 840
Conferir("Arredondamento de 10 em 10", 900m, new[] { "botoes" },
    total: 840m, limite: 0m, arredondamento: 6m);

Console.WriteLine(falhas == 0 ? "Todos os testes passaram." : $"{falhas} teste(s) falharam.");
return falhas == 0 ? 0 : 1;

void Conferir(string nome, decimal valorBase, string[] defeitos, decimal total, decimal limite, decimal arredondamento)
{
    var conta = Conta.Calcular(new Aparelho("teste", "Aparelho de teste", valorBase), Defeito.Marcados(defeitos));
    var esperada = new Conta(valorBase, limite, arredondamento, total);

    if (conta == esperada)
    {
        Console.WriteLine($"ok     {nome}");
        return;
    }

    falhas++;
    Console.WriteLine($"FALHOU {nome}: esperado {esperada}, veio {conta}");
}
