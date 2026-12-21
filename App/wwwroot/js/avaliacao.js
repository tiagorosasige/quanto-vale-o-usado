// Só o que o HTML e o CSS não fazem: tocar no desenho, pedir a conta ao servidor e imprimir.
(function () {
    var form = document.querySelector('.avaliacao');
    if (!form) return;

    var pedido = 0;

    function escrever(id, texto) {
        var linha = document.getElementById(id);
        linha.hidden = !texto;
        linha.querySelector('dd').textContent = texto || '';
    }

    function total(texto) {
        form.querySelectorAll('[data-total]').forEach(function (el) { el.textContent = texto; });
    }

    async function calcular() {
        var este = ++pedido;
        var dados = new URLSearchParams({ aparelho: form.aparelho.value });

        form.querySelectorAll('input[name="defeitos"]').forEach(function (caixa) {
            form.querySelector('[data-defeito="' + caixa.value + '"]').setAttribute('aria-pressed', caixa.checked);
            if (caixa.checked) dados.append('defeitos', caixa.value);
        });

        try {
            var resposta = await fetch('/conta?' + dados);
            if (!resposta.ok) throw new Error(resposta.status);
            var conta = await resposta.json();
            if (este !== pedido) return; // já houve outro toque

            document.getElementById('partida').textContent = conta.partida;
            Object.keys(conta.descontos).forEach(function (id) {
                form.querySelector('[data-desconto="' + id + '"]').textContent = conta.descontos[id];
            });
            escrever('linha-limite', conta.limite);
            escrever('linha-arredondamento', conta.arredondamento);
            total(conta.total);
        } catch (erro) {
            // Melhor não mostrar valor nenhum do que mostrar o antigo
            if (este === pedido) total('sem conexão');
        }
    }

    function tocar(e) {
        var parte = e.target.closest('[data-defeito]');
        if (!parte) return;
        e.preventDefault();
        document.getElementById('d-' + parte.dataset.defeito).click();
    }

    // Cliente: busca no cadastro enquanto digita e só aceita um da lista
    var cliente = document.getElementById('cliente');
    var clienteId = document.getElementById('cliente-id');
    var lista = document.getElementById('clientes');
    var espera;

    function conferirCliente() {
        var opcao = Array.from(lista.options).find(function (o) { return o.value === cliente.value; });
        clienteId.value = opcao ? opcao.dataset.id : '';
        cliente.setCustomValidity(opcao ? '' : 'Escolha o cliente da lista.');
        return opcao;
    }

    cliente.addEventListener('input', function () {
        if (conferirCliente()) return;
        clearTimeout(espera);
        espera = setTimeout(async function () {
            var trecho = cliente.value;
            var resposta = await fetch('/clientes?' + new URLSearchParams({ q: trecho }));
            if (!resposta.ok || trecho !== cliente.value) return;
            lista.replaceChildren.apply(lista, (await resposta.json()).map(function (c) {
                var opcao = new Option('', c.nome);
                opcao.dataset.id = c.id;
                return opcao;
            }));
            conferirCliente();
        }, 250);
    });

    form.addEventListener('click', tocar);
    form.addEventListener('keydown', function (e) {
        if (e.key === 'Enter' || e.key === ' ') tocar(e);
    });
    form.addEventListener('change', function (e) {
        if (e.target.name === 'aparelho' || e.target.name === 'defeitos') calcular();
    });
    document.getElementById('imprimir').addEventListener('click', function () { window.print(); });
    window.addEventListener('pageshow', calcular);
})();
