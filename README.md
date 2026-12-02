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

## Vendas parceladas e recebimentos

O módulo **Vendas** registra a operação e movimenta o estoque. O módulo **Recebimentos**, disponível no menu principal, acompanha as parcelas e os pagamentos, com formulário próprio seguindo o padrão dos demais módulos.

### Registrar uma venda parcelada

1. Em **Vendas → Nova venda**, informe o cliente, o produto, a quantidade e o valor.
2. Em **Condições de recebimento**, defina a quantidade de parcelas (1 a 120), o primeiro vencimento e o intervalo em dias (por exemplo, 15 ou 30).
3. Confira a prévia e registre a venda. Cada parcela é gerada automaticamente, com número, valor e vencimento. Nenhum pagamento é presumido.

Use uma parcela para um recebimento único. Os intervalos são em dias corridos: 30 dias não significa sempre o mesmo dia do mês. O primeiro vencimento não pode ser anterior à venda. Os centavos restantes são distribuídos nas primeiras parcelas, mantendo a soma exata e cada parcela com pelo menos R$ 0,01. Não há juros automáticos.

Por exemplo: uma venda de R$ 100,00 em três parcelas com intervalo de 15 dias gera R$ 33,34, R$ 33,33 e R$ 33,33; os vencimentos são o primeiro vencimento escolhido, mais 15 dias e mais 30 dias.

### Registrar pagamentos

1. Acesse **Recebimentos** e filtre as parcelas em aberto, vencidas, recebidas ou todas. Os valores do resumo consideram todas as parcelas da venda selecionada, independentemente do filtro de situação.
2. Abra **Receber** ou **Detalhes** na parcela desejada.
3. Informe o valor parcial ou total, a data e a forma de pagamento (Pix, dinheiro, débito ou crédito).
4. Confirme e consulte o histórico. Os saldos da parcela e da venda são atualizados juntos.

O pagamento deve ser positivo, ter até duas casas decimais, não ultrapassar o saldo da parcela e ter data entre a venda e hoje. É possível antecipar parcelas. A situação **Vencida** identifica parcelas em aberto cujo vencimento passou; uma parcela já quitada permanece **Recebida**. O recebimento não movimenta o estoque.

Os detalhes da venda mantêm um resumo e um link para o módulo de recebimentos. Enquanto não houver pagamentos, editar a venda substitui o plano de parcelas; excluir a venda remove as parcelas e devolve o estoque. Vendas com pagamentos não podem ser editadas ou excluídas. A versão da venda impede conflitos entre edição, exclusão e pagamentos simultâneos.

### Atualizar o banco

Pare o aplicativo e execute na pasta do projeto:

```powershell
dotnet tool restore
dotnet restore
dotnet ef database update -- --environment Development
```

A migration `AdicionarParcelamento` cria a tabela `Parcelas` e os campos do plano na venda. Para cada venda antiga, cria uma parcela única, com o total original e vencimento na data da venda, e vincula os pagamentos existentes a ela, preservando valores e histórico. Vendas antigas sem pagamentos podem ser editadas para definir um novo plano. Vendas já pagas continuam quitadas.

O dump SQL original continua sendo a base inicial: após importá-lo, aplique todas as migrations pendentes. O arquivo `.env` configura a conexão local e é ignorado pelo Git.

### Validação

As verificações de regras financeiras e vencimentos não dependem de banco:

```powershell
dotnet run --project tests/Recebimentos.Checks/Recebimentos.Checks.csproj
```

Para testar também as migrations com vendas e pagamentos antigos, a gravação das parcelas, edição, pagamentos concorrentes, exclusão e rollback no MySQL:

```powershell
dotnet run --project tests/Recebimentos.Checks/Recebimentos.Checks.csproj -- .env
```

O teste de integração cria um banco aleatório `madamechic_checks_<id>` e o remove ao terminar. A conexão precisa ter permissão para criar e excluir esse banco de testes. O banco configurado no `.env` não é alterado.

Este módulo controla contas a receber e pagamentos registrados; não processa transações bancárias, estornos, renegociação de parcelas já pagas ou cobranças automáticas.
