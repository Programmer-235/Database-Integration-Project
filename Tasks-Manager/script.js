const API_URL = 'http://localhost:5000/api/tarefas';
const inputTarefa = document.getElementById('nova-tarefa');
const listaTarefas = document.getElementById('lista-tarefas');

// Busca as tarefas salvas no MongoDB ao abrir a página
document.addEventListener('DOMContentLoaded', carregarTarefas);

async function carregarTarefas() {
    listaTarefas.innerHTML = '';
    const resposta = await fetch(API_URL);
    const tarefas = await resposta.json();

    tarefas.forEach(tarefa => renderizarTarefa(tarefa));
}

function renderizarTarefa(tarefa) {
    const li = document.createElement('li');
    if (tarefa.concluida) {
        li.classList.add('concluida');
    }

    const span = document.createElement('span');
    span.textContent = tarefa.titulo;
    span.onclick = async function () {
        await fetch(`${API_URL}/${tarefa.id}`, { method: 'PUT' });
        li.classList.toggle('concluida');
    };

    const btnRemover = document.createElement('button');
    btnRemover.textContent = 'X';
    btnRemover.className = 'remover';
    btnRemover.onclick = async function () {
        await fetch(`${API_URL}/${tarefa.id}`, { method: 'DELETE' });
        li.remove();
    };

    li.appendChild(span);
    li.appendChild(btnRemover);
    listaTarefas.appendChild(li);
}

async function adicionarTarefa() {
    const texto = inputTarefa.value.trim();
    if (texto === '') return;

    const resposta = await fetch(API_URL, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ titulo: texto })
    });

    if (resposta.ok) {
        const novaTarefa = await resposta.json();
        renderizarTarefa(novaTarefa);
        inputTarefa.value = '';
    }
}