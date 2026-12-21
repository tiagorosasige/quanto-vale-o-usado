# Pedidos feitos ao Claude

Cada pedido digitado no VS Code para criar este projeto, na ordem, com a data e a hora do envio e o texto inteiro.

## Pedido 1, 19/12/2026 às 18:40:54

Leia a pasta quanto-vale-o-usado. Ela tem o modelo de telas do Venda ERP. Vamos fazer um app bem simples para loja de celular: uma tela só, que avalia o celular usado do cliente na troca. A pessoa toca no defeito no desenho do aparelho, e o valor cai na hora. Me explique em poucas linhas como você faria. Ainda não programe.

## Pedido 2, 19/12/2026 às 18:42:17

Crie um CLAUDE.md com as regras. A tela é Razor, com HTML, CSS e SVG puros, e o mínimo de JavaScript. Nada de Angular, de outro framework ou de biblioteca nova. Trabalhe só nesta pasta. Não altere a pasta VendaERP.Core, nem as linhas DBSettings e DBAccess do Program.cs. Não abra o appsettings.json. O app já roda com dotnet watch na porta 5210, então não inicie outro. Não abra navegador, a página já fica aberta aqui ao lado. Mude os arquivos pela edição normal, sem script no terminal. Não instale pacotes nem baixe programas. Com DADOS_DE_EXEMPLO=1, em desenvolvimento, os dados ficam só na memória. Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.

## Pedido 3, 19/12/2026 às 18:43:01

Agora a página. Deixe só uma, abrindo direto no início, com o título Quanto Vale o Usado. Troque a barra cinza do modelo por um topo próprio, com o valor da avaliação bem grande, e tire os exemplos do menu. O HTML fica na View, e o CSS em um arquivo próprio.

## Pedido 4, 19/12/2026 às 18:46:09

Desenhe a tela. À esquerda, um celular grande em SVG, de frente e de costas, com partes que dá para tocar: tela, vidro traseiro, câmera, botões, conector e bateria. Parte com defeito fica vermelha e com um risco de trinca. À direita, o modelo, o valor de partida e a lista dos descontos, como em uma conta de padaria, com o total embaixo. Cores: fundo branco, grafite, e azul-petróleo só no valor final. Sem degradê. Use a fonte Inter, que já está em App/wwwroot/fontes. Crie quatro modelos de exemplo.

## Pedido 5, 19/12/2026 às 18:48:10

Agora a conta, no servidor, em C#. Cada modelo tem um valor de partida, e cada defeito tira uma porcentagem: tela 30, vidro traseiro 12, câmera 15, botões 6, conector 8, bateria 10. A soma não passa de 80%. Arredonde para baixo, de 10 em 10 reais. Tocar de novo na parte tira o defeito. Embaixo, dois botões: Guardar avaliação, com o nome do cliente, e Imprimir, que sai em uma folha só com o desenho e a assinatura.

## Pedido 6, 19/12/2026 às 18:50:28

Grave no banco do ERP, em uma coleção própria, usando o DBAccess. Guarde a avaliação com data, cliente, modelo, defeitos e valor. O cliente vem do cadastro do ERP, só para leitura. Os modelos e o valor de partida ficam na coleção própria, e dá para incluir um modelo novo na tela. Mostre as cinco últimas avaliações embaixo. Clique repetido em Guardar conta uma vez só. Use o horário de Brasília.

## Pedido 7, 19/12/2026 às 18:53:13

Por último, crie um projeto Testes, pequeno e sem banco de dados: aparelho sem defeito, dois defeitos, limite de 80% e arredondamento de 10 em 10. A referência ao MongoDB.Bson tem que seguir a configuração do build, Debug ou Release. Compile tudo e me diga o resultado.
