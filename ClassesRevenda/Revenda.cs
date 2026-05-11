// Alunos: Matheus Marques Stefani | Alan de Oliveira Medeiros
namespace ClassesRevenda;

public class Revenda
{
    public string NomeFantasia { get; set; }
    public string Cnpj { get; set; }
    public string Telefone { get; set; }
    public string Cidade { get; set; }
    public string Estado { get; set; }

    private List<Veiculo> _veiculos;

    public IReadOnlyList<Veiculo> Veiculos => _veiculos;

    public Revenda(string nomeFantasia = "", string cnpj = "", string telefone = "", string cidade = "", string estado = "")
    {
        NomeFantasia = nomeFantasia;
        Cnpj = cnpj;
        Telefone = telefone;
        Cidade = cidade;
        Estado = estado;
        _veiculos = new List<Veiculo>();
    }

    public void AdicionarVeiculo(Veiculo veiculo)
    {
        _veiculos.Add(veiculo);
    }

    public override string ToString()
    {
        return $"{NomeFantasia} | CNPJ: {Cnpj} | {Cidade}/{Estado} | Tel: {Telefone}";
    }
}
