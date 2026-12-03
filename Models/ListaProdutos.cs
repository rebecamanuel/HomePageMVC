using projetoNovo.Models;

namespace projetoNovo.Models
{
    public class ListaProdutos
    {
        public static List<Produto> ObterProdutos()
        {
            List<Produto> produtos = new List<Produto>
            {
                new Produto("Computador", 1, 750),
                new Produto("Rato", 2, 15),
                new Produto("Teclado", 3, 30),
            };

            return produtos;
        }
    }
}