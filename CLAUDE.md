# Quanto vale o usado

App simples para loja de celular, sobre o modelo de telas do Venda ERP (ASP.NET Core MVC, .NET 8, pasta `App`).
Uma tela só, que avalia o celular usado do cliente na troca: a pessoa toca no defeito no desenho do aparelho e o valor cai na hora.

## Tecnologia

- Tela em Razor, com HTML, CSS e SVG puros.
- O mínimo de JavaScript.
- Nada de Angular, de outro framework ou de biblioteca nova.
- Não instalar pacotes nem baixar programas.

## O que não mexer

- Trabalhar só dentro desta pasta (`quanto-vale-o-usado`).
- Não alterar a pasta `App/VendaERP.Core` (inclui `Security/`) nem o arquivo `App/GlobalData.cs`.
- Não alterar as linhas de `DBSettings`, `ConexoesPorLicenca`, `DBAccess` e `LicencaMiddleware` em `App/Program.cs`.
- Não abrir nenhum `appsettings.json`, nem o `appsettings.Local.json`.

## Como trabalhar

- O app já roda com `dotnet watch` na porta 5210. Não iniciar outro.
- Não abrir navegador: a página já fica aberta ao lado, na prévia do VS Code.
- Mudar arquivos pela edição normal, sem script no terminal.

## Modo de exemplo

- Com `DADOS_DE_EXEMPLO=1`, em desenvolvimento, os dados ficam só na memória.
- Só nesse modo, a página também precisa abrir e salvar dentro da prévia do VS Code, que não manda cookie.
- Fora desse modo, nenhuma proteção que depende de cookie (como a antifalsificação) deve ser afrouxada.
