using System;
using System.Linq;
using System.Collections.Generic;

var jogadores = new List<Jogador>
{
    new Jogador { Nome = "Link", Pontuacao = 1500, Ativo = true },
    new Jogador { Nome = "Mario", Pontuacao = 900, Ativo = false },
    new Jogador { Nome = "Kratos", Pontuacao = 2500, Ativo = true },
    new Jogador { Nome = "Zelda", Pontuacao = 1800, Ativo = true }
};

// DESAFIO LINQ: Filtrar jogadores ativos com mais de 1000 pontos
var topJogadores = jogadores
    .Where(j => j.Ativo && j.Pontuacao > 1000)
    .OrderByDescending(j => j.Pontuacao)
    .ToList();

Console.WriteLine("Top Jogadores Ativos:");
topJogadores.ForEach(j => Console.WriteLine($"{j.Nome} - {j.Pontuacao} pts"));

var somaTotal = jogadores.Sum(j => j.Pontuacao);
Console.WriteLine($"Soma Total das Pontuações: {somaTotal} pts");

public class Jogador
{
    public string Nome { get; set; }
    public int Pontuacao { get; set; }
    public bool Ativo { get; set; }
}