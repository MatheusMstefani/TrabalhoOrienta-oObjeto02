// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public abstract class DeMisto : Veiculo
{
    public int NumeroPassageiros { get; set; }
    public double CapacidadeCargaKg { get; set; }

    public DeMisto(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", int numeroPassageiros = 0, double capacidadeCargaKg = 0)
        : base(marca, modelo, ano, cor, preco, placa)
    {
        NumeroPassageiros = numeroPassageiros;
        CapacidadeCargaKg = capacidadeCargaKg;
    }
}
