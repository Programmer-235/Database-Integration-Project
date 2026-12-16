const apiUrl = 'http://localhost:5000/api';

// Carregar produtos ao abrir a página
document.addEventListener('DOMContentLoaded', carregarProdutos);

async function carregarProdutos() {
    try {
        const response = await fetch(`${apiUrl}/produtos`);
        const produtos = await response.json();
        
        const tbody = document.querySelector('#tabelaProdutos tbody');
        tbody.innerHTML = '';

        produtos.forEach(produto => {
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td><small>${produto.id}</small></td>
                <td>${produto.nome}</td>
                <td>R$ ${produto.preco.toFixed(2)}</td>
                <td>${produto.quantidadeAtual}</td>
                <td>
                    <button class="btn-comprar" onclick="realizarPedido('${produto.id}', ${produto.preco})">
                        Vender 1x
                    </button>
                </td>
            `;
            tbody.appendChild(tr);
        });
    } catch (error) {
        console.error("Erro ao carregar produtos:", error);
    }
}

// Cadastrar novo produto
document.getElementById('formProduto').addEventListener('submit', async (e) => {
    e.preventDefault();
    
    const novoProduto = {
        nome: document.getElementById('nomeProduto').value,
        preco: parseFloat(document.getElementById('precoProduto').value),
        quantidadeAtual: parseInt(document.getElementById('qtdProduto').value)
    };

    await fetch(`${apiUrl}/produtos`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(novoProduto)
    });

    document.getElementById('formProduto').reset();
    carregarProdutos(); // Atualiza a tabela
});

// Realizar um pedido (Baixa no estoque)
async function realizarPedido(produtoId, precoUnitario) {
    const pedido = {
        itensComprados: [
            {
                produtoId: produtoId,
                quantidadeComprada: 1, // Fixado em 1 para este exemplo
                precoUnitario: precoUnitario
            }
        ]
    };

    const response = await fetch(`${apiUrl}/pedidos`, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(pedido)
    });

    if (response.ok) {
        alert('Venda realizada com sucesso!');
        carregarProdutos(); // Atualiza o estoque na tela
    } else {
        const msg = await response.text();
        alert('Erro: ' + msg);
    }
}