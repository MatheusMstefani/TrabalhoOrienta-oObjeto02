// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public abstract class DePassageiros : Veiculo
{
    public int NumeroPassageiros { get; set; }

    public DePassageiros(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", int numeroPassageiros = 0)
        : base(marca, modelo, ano, cor, preco, placa)
    {
        NumeroPassageiros = numeroPassageiros;
    }
}
