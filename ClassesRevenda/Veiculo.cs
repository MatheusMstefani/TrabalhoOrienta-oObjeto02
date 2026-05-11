// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public abstract class Veiculo
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Ano { get; set; }
    public string Cor { get; set; }
    public decimal Preco { get; set; }
    public string Placa { get; set; }

    // construtor com parâmetros opcionais
    public Veiculo(string marca = "", string modelo = "", int ano = 0, string cor = "", decimal preco = 0, string placa = "")
    {
        Marca = marca;
        Modelo = modelo;
        Ano = ano;
        Cor = cor;
        Preco = preco;
        Placa = placa;
    }

    public abstract List<(string campo, string valor)> RetornarDados();

    public override string ToString()
    {
        return $"{Marca} {Modelo} ({Ano}) - Placa: {Placa}";
    }
}
