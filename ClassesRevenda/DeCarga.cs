// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public abstract class DeCarga : Veiculo
{
    public double CapacidadeCargaKg { get; set; }

    public DeCarga(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "", double capacidadeCargaKg = 0)
        : base(marca, modelo, ano, cor, preco, placa)
    {
        CapacidadeCargaKg = capacidadeCargaKg;
    }
}
