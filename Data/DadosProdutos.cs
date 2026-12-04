using projetoNovo.Models;

namespace projetoNovo.Data;

public static class DadosProdutos
{
    public static List<Produto> Produtos { get; } = ListaProdutos.ObterProdutos();
    private static int _proximoId = CalcularProximoIdInicial();

    private static int CalcularProximoIdInicial()
    {
        int maiorId = 0;

        foreach (var produto in Produtos)
        {
            if (produto.Id > maiorId)
            {
                maiorId = produto.Id;
            }
        }

        return maiorId + 1;
    }

    public static int GerarProximoId(int idSugerido = 0)
    {
        if (idSugerido > 0)
        {
            bool jaExiste = false;

            foreach (var produto in Produtos)
            {
                if (produto.Id == idSugerido)
                {
                    jaExiste = true;
                    break;
                }
            }

            if (!jaExiste)
            {
                if (idSugerido >= _proximoId)
                {
                    _proximoId = idSugerido + 1;
                }

                return idSugerido;
            }
        }

        int idAtual = _proximoId;
        _proximoId = _proximoId + 1;
        return idAtual;
    }
}