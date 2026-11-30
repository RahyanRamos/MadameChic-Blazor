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
