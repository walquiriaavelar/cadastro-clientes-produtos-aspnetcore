# Cadastro de Clientes e Produtos — ASP.NET Core MVC

## Descrição

Este projeto é uma aplicação ASP.NET Core MVC para cadastro de clientes e produtos.

Este projeto foi desenvolvido como estudo prático de ASP.NET Core MVC, aplicando organização em camadas, ViewModels, Services, Repositories, Entity Framework Core e relacionamento entre entidades.

A implementação realizada adiciona o cadastro completo de produtos, permitindo vincular cada produto a um cliente previamente cadastrado.

---

## Funcionalidades implementadas

Foram implementadas as seguintes funcionalidades para Produtos:

- Listagem de produtos.
- Cadastro de produto.
- Edição de produto.
- Visualização de detalhes do produto.
- Exclusão de produto.
- Inclusão do menu **Produtos** na navegação principal.
- Seleção do cliente no cadastro e edição do produto.
- Exibição do nome do cliente na listagem de produtos.
- Exibição dos campos **Cliente**, **Nome**, **Valor** e **Disponível**.
- Relacionamento entre Produto e Cliente por meio do campo `IdClient`.

---

## Estrutura implementada

A implementação seguiu o padrão já existente no projeto para o cadastro de Clientes.

Foram criados ou ajustados os seguintes arquivos e camadas:

### Controllers

Arquivo criado:

```text
Controllers/ProductsController.cs
```

Controller responsável pelas actions de Produto:

```text
Index
Create
Edit
Details
Delete
```

Também foi adicionada a rotina para carregar os clientes disponíveis no cadastro e edição de produtos, permitindo selecionar o cliente através de um combo.

---

### ViewModels

Arquivo criado:

```text
ViewModels/ProductViewModel.cs
```

ViewModel criada para representar os dados exibidos e manipulados nas telas de Produto.

Campos principais:

```text
Id
IdClient
ClientName
Name
Value
Active
```

O campo `IdClient` é usado para armazenar o vínculo com o cliente selecionado.

O campo `ClientName` é usado para exibir o nome do cliente na listagem, nos detalhes e na exclusão do produto.

---

### Interfaces

Arquivo criado:

```text
Interfaces/IProductViewModelService.cs
```

Interface criada para padronizar as operações do serviço de Produto.

Métodos disponíveis:

```text
Get
GetAll
Insert
Update
Delete
```

---

### Services

Arquivo criado:

```text
Services/ProductViewModelService.cs
```

Serviço criado para intermediar a comunicação entre Controller, ViewModel, Repositório e AutoMapper.

Este serviço também busca o nome do cliente relacionado ao produto para exibição na listagem e nas telas de detalhes/exclusão.

---

### Views

Foram criadas as views MVC para Produtos:

```text
Views/Products/Index.cshtml
Views/Products/Create.cshtml
Views/Products/Edit.cshtml
Views/Products/Details.cshtml
Views/Products/Delete.cshtml
```

As telas de cadastro e edição possuem um campo de seleção de Cliente, permitindo vincular o produto ao cliente responsável.

---

### AutoMapper

Foi atualizado o arquivo:

```text
Infrastructure/Web/AutoMapping.cs
```

Foram adicionados os mapeamentos entre entidade e ViewModel:

```csharp
CreateMap<Product, ProductViewModel>();
CreateMap<ProductViewModel, Product>();
```

---

### Injeção de dependência

Foi atualizado o arquivo:

```text
Infrastructure/ExtensionMethods/CommonInjectDependence.cs
```

Foi adicionada a injeção do serviço de Produto:

```csharp
services.AddTransient<Interfaces.IProductViewModelService, Services.ProductViewModelService>();
```

O repositório de Produto já estava configurado no projeto:

```csharp
services.AddTransient<Domain.Interfaces.IProductRepository, Data.Repositories.ProductRepository>();
```

---

## Ajuste no relacionamento de Produto

O projeto original já possuía a entidade `Product`, porém ela estava relacionada com `Category`.

O relacionamento de Produto foi ajustado para Cliente, permitindo representar o vínculo entre clientes e produtos cadastrados.

A entidade Produto passou a utilizar:

```csharp
public int IdClient { get; set; }
public virtual Client Client { get; set; }
```

O mapeamento também foi ajustado no arquivo:

```text
Infrastructure/Data/EntityConfig/ProductMap.cs
```

Relacionamento configurado:

```csharp
builder.HasOne(m => m.Client)
    .WithMany()
    .HasForeignKey(m => m.IdClient);
```

---

## Banco de dados e persistência

O projeto original está configurado para utilizar armazenamento em memória através do Entity Framework Core.

A configuração está no arquivo:

```text
Program.cs
```

Trecho da configuração:

```csharp
builder.Services.AddDbContext<RegisterContext>(options =>
    options.UseInMemoryDatabase("Register"));
```

Isso significa que a aplicação utiliza um banco temporário em memória chamado `Register`.

---

## Observação importante sobre armazenamento em memória

Como o projeto utiliza `UseInMemoryDatabase`, os dados cadastrados ficam disponíveis apenas durante a execução da aplicação.

Isso significa que:

- Os dados são armazenados temporariamente em memória.
- Os dados aparecem normalmente nas telas durante o uso da aplicação.
- Ao parar e iniciar novamente a aplicação, os dados podem ser perdidos.
- Não há dependência de MySQL, SQL Server ou outro banco externo para executar o projeto.
- A configuração foi mantida para preservar a simplicidade do projeto e facilitar sua execução local, sem necessidade de configurar um banco externo.

Essa decisão evita alterações estruturais desnecessárias e mantém o comportamento original do projeto.

---

## Como executar o projeto

### Pré-requisitos

- Visual Studio 2022.
- .NET 6 SDK instalado.
- Navegador web.

### Passos para execução

1. Abrir a solução no Visual Studio:

```text
CadastroN1.sln
```

2. Restaurar os pacotes NuGet, se necessário.

3. Compilar a solução:

```text
Ctrl + Shift + B
```

4. Executar com IIS Express.

5. Acessar as telas pelo menu principal:

```text
Clientes
Produtos
```

---

## Fluxo de teste realizado

### Cadastro de Cliente

Foi acessada a tela:

```text
/Clients
```

Foi cadastrado um cliente de exemplo:

```text
Nome: Afonso
Sobrenome: Teste
Email: afonso@teste.com
Ativo: Sim
```

---

### Cadastro de Produto

Foi acessada a tela:

```text
/Products/Create
```

Foram cadastrados produtos vinculados ao cliente Afonso:

```text
Cliente: Afonso
Produto: Chocolate
Valor: 100,00
Disponível: Sim
```

```text
Cliente: Afonso
Produto: Banana
Valor: 95,00
Disponível: Sim
```

---

### Resultado esperado na listagem

Na tela de Produtos, os registros são exibidos com as seguintes informações:

```text
Cliente | Nome      | Valor  | Disponível
Afonso  | Chocolate | 100,00 | Marcado
Afonso  | Banana    | 95,00  | Marcado
```

Também são disponibilizadas as ações:

```text
Edit | Details | Delete
```

---

## Arquitetura mantida

A implementação respeitou a arquitetura existente do projeto, utilizando as camadas:

```text
Controllers
Domain
Infrastructure
Interfaces
Services
ViewModels
Views
```

O cadastro de Produtos foi criado seguindo o mesmo padrão utilizado no cadastro de Clientes.

---

## Tecnologias utilizadas

- ASP.NET Core MVC.
- .NET 6.
- Entity Framework Core.
- Entity Framework Core InMemory.
- AutoMapper.
- Bootstrap.
- C#.
- Razor Views.

---

## Observações finais

O cadastro de Produtos foi implementado com fluxo completo de listagem, criação, edição, detalhes e exclusão.

A aplicação permite selecionar o Cliente no momento do cadastro e edição do Produto, mantendo o vínculo entre as entidades.

Este projeto demonstra o uso de ASP.NET Core MVC com ViewModels, Services, Repositories, AutoMapper e Entity Framework Core InMemory.

A aplicação compila com sucesso e permite executar o fluxo completo de cadastro, edição, detalhes, exclusão e listagem de produtos.
