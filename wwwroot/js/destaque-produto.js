async function carregarProdutoAleatorio() {
    const nomeElemento = document.getElementById("destaque-nome");
    const precoElemento = document.getElementById("destaque-preco");

    
    for (let tentativa = 0; tentativa < 5; tentativa++) {
        const idAleatorio = Math.floor(Math.random() * 20) + 1;
        const resposta = await fetch(`/api/produtos/${idAleatorio}`);

        if (resposta.ok) {
            const produto = await resposta.json();
            nomeElemento.textContent = produto.nome;
            precoElemento.textContent = `Preço: ${produto.preco} € (ID: ${produto.id})`;
            return;
        }
    }

    nomeElemento.textContent = "Não foi possível carregar um produto em destaque.";
    precoElemento.textContent = "";
}

const botao = document.getElementById("btn-novo-destaque");
botao.addEventListener("click", carregarProdutoAleatorio);


carregarProdutoAleatorio();