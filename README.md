# Madame Chic

Sistema de gestão de uma loja de roupas. O módulo de Produtos registra nome, preço e quantidade em estoque. A tela inicial mostra o total de produtos cadastrados.

## Executar no Visual Studio

1. Inicie o MySQL Server 8.0 e abra `MadameChic-Blazor.slnx` no Visual Studio com o SDK .NET 10 instalado.
2. Copie `.env.example` para `.env` no terminal do projeto. Edite a conexão no `.env` com suas credenciais do MySQL. O Git ignora esse arquivo. Em `appsettings.json` ficam os valores padrão da conexão com o banco `madamechic`.

   ```powershell
   Copy-Item .env.example .env
   ```

3. No terminal do projeto, restaure a ferramenta do EF Core e aplique as migrations ao banco. Use uma conta do MySQL com permissão para criar o banco e as tabelas. Para começar a partir do dump, siga as instruções de importação abaixo.

   ```powershell
   dotnet tool restore
   dotnet ef database update -- --environment Development
   ```

4. Execute o projeto e abra **Produtos** no menu. Use **Novo produto** para cadastrar os dados de exemplo durante a apresentação. Em **Detalhes**, você pode consultar, editar ou confirmar a exclusão de um registro.

## Importar o dump do MySQL

O arquivo [`database/madamechic.sql`](database/madamechic.sql) contém a estrutura atual do banco e o registro da migration `CriarProdutos`. A tabela `Produtos` está vazia.

Crie um schema vazio chamado `madamechic` no MySQL. No Workbench, selecione esse schema como padrão, abra o arquivo SQL e execute o script. Se o cliente `mysql` estiver no `PATH`, também é possível importar pelo terminal na raiz do projeto.

```powershell
mysql --host=127.0.0.1 --port=3306 --user=root --password --database=madamechic --execute="source database/madamechic.sql"
```

Mantenha a tabela `__EFMigrationsHistory`. O EF Core consulta esse histórico para identificar as migrations já aplicadas. Depois da importação, use `dotnet ef database update` quando houver novas migrations no projeto.

## Código do módulo de Produtos

- `Produto.cs` define os campos e as regras de validação. O `LojaDbContext` mapeia os produtos para a tabela criada pela migration.
- `ProdutoFormulario.razor` reutiliza o `EditForm` no cadastro e na edição. A página passa o produto por `[Parameter]` e recebe o envio válido por `EventCallback<Produto>`.
- `CabecalhoPagina.razor` recebe os links de ação por `ChildContent`. `Aviso.razor` recebe a mensagem pelo mesmo mecanismo. As páginas fazem as consultas e alterações usando `IDbContextFactory<LojaDbContext>`.

## Código dos módulos de Clientes e Vendas

- `Cliente.cs` guarda o nome, o e-mail e o telefone. O e-mail e o telefone são opcionais, mas precisam ter um formato válido. `ClienteFormulario.razor` é usado no cadastro e na edição de clientes.
- `Venda.cs` guarda a data, a quantidade e o valor unitário. Os campos `ClienteId` e `ProdutoId` ligam cada venda a um cliente e a um produto. No `LojaDbContext`, um cliente tem várias vendas e um produto tem várias vendas. Clientes e produtos que já têm vendas não podem ser excluídos.
- `VendaFormulario.razor` é usado no cadastro e na edição. A página passa a venda e as listas de clientes e produtos por `[Parameter]`. O formulário avisa a página pelo `EventCallback<Venda>` quando o envio é válido. Ao escolher o produto, o valor unitário recebe o preço dele.
- Ao registrar uma venda, a quantidade sai do estoque. Ao editar ou excluir, a quantidade anterior volta para o estoque. A venda e o estoque são gravados no mesmo `SaveChanges`. A listagem e os detalhes mostram o nome do cliente e do produto, e não só o Id.
