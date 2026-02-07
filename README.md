# Sistema de Gestao de Alunos (BD em Memoria)

Sistema desenvolvido em **ASP.NET Core MVC** com **Entity Framework Core InMemory** para gestao de alunos.

## 🚀 Tecnologias Utilizadas

- ASP.NET Core 10.0
- Entity Framework Core 10.0
- Entity Framework Core InMemory
- Bootstrap 5
- Bootstrap Icons
- jQuery

## 📋 Funcionalidades

- ✅ Criar novos alunos
- ✅ Listar todos os alunos
- ✅ Visualizar detalhes de um aluno
- ✅ Editar informacoes de alunos
- ✅ Eliminar alunos
- ✅ Validacao de dados (nome, email, idade)
- ✅ Interface responsiva com Bootstrap 5
- ✅ Icones Bootstrap Icons em toda a aplicacao

## 🔧 Instalacao e Execucao

### Pre-requisitos

- .NET SDK 10.0 ou superior
- Visual Studio 2022 ou Visual Studio Code

### Passos para executar

1. **Clone o repositorio**
   ```bash
   git clone <url-do-repositorio>
   ```

2. **Navegue ate a pasta do projeto**
   ```bash
   cd GestaoAlunosBDMemoria
   ```

3. **Restaure os pacotes NuGet**
   ```bash
   dotnet restore
   ```

4. **Execute o projeto**
   ```bash
   dotnet run
   ```

5. **Aceda a aplicacao**
   - Abra o navegador em: `https://localhost:5001` ou `http://localhost:5000`
   - Aceda diretamente a lista de alunos em: `https://localhost:5001/Alunos`

### Executar no Visual Studio

1. Abra o ficheiro `GestaoAlunosBDMemoria.csproj`
2. Pressione `F5` ou clique em "Start"
3. O navegador abrira automaticamente

## 📁 Estrutura do Projeto

```
GestaoAlunosBDMemoria/
│
├── Controllers/
│   ├── AlunosController.cs    # Controller CRUD de alunos
│   └── HomeController.cs      # Controller da pagina inicial
│
├── Data/
│   └── AlunoDbContext.cs      # Contexto do Entity Framework
│
├── Models/
│   ├── Aluno.cs              # Modelo de dados do aluno
│   └── ErrorViewModel.cs     # Modelo para pagina de erro
│
├── Views/
│   ├── Alunos/
│   │   ├── Index.cshtml      # Lista de alunos
│   │   ├── Create.cshtml     # Formulario de criacao
│   │   ├── Edit.cshtml       # Formulario de edicao
│   │   ├── Details.cshtml    # Detalhes do aluno
│   │   └── Delete.cshtml     # Confirmacao de eliminacao
│   │
│   ├── Home/
│   │   ├── Index.cshtml      # Pagina inicial
│   │   └── Privacy.cshtml    # Pagina de privacidade
│   │
│   ├── Shared/
│   │   ├── _Layout.cshtml           # Layout principal
│   │   ├── _ValidationScriptsPartial.cshtml
│   │   └── Error.cshtml             # Pagina de erro
│   │
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
│
├── wwwroot/
│   ├── css/
│   │   └── site.css          # Estilos personalizados
│   └── js/
│       └── site.js           # Scripts personalizados
│
├── Program.cs                # Configuracao da aplicacao
├── appsettings.json          # Configuracoes
└── GestaoAlunosBDMemoria.csproj  # Ficheiro do projeto
```

## 💾 Base de Dados

O projeto utiliza **Entity Framework Core InMemory**, o que significa que:

- ✅ Nao e necessario configurar SQL Server ou outro SGBD
- ✅ Os dados sao armazenados em memoria durante a execucao
- ✅ Os dados sao perdidos quando a aplicacao e encerrada
- ✅ Ideal para desenvolvimento, testes e prototipos

## 🎨 Interface

A interface utiliza:
- **Bootstrap 5** para design responsivo
- **Bootstrap Icons** para icones em toda a aplicacao
- Layout moderno com cards, tabelas estilizadas e botoes com icones
- Cores tematicas por operacao (verde para criar, amarelo para editar, vermelho para eliminar, azul para detalhes)
- Validacao de formularios com feedback visual

## 📝 Validacoes

O modelo de Aluno possui as seguintes validacoes:

- **Nome Completo**: Obrigatorio
- **Email**: Obrigatorio, entre 5 e 100 caracteres
- **Idade**: Entre 15 e 100 anos

## 🔄 Migracao para Base de Dados Persistente

Para migrar para SQL Server, MySQL ou outro SGBD:

1. Instale o pacote NuGet apropriado:
   ```bash
   # Para SQL Server
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer

   # Para MySQL
   dotnet add package Pomelo.EntityFrameworkCore.MySql
   ```

2. Altere o `Program.cs`:
   ```csharp
   // Substituir UseInMemoryDatabase por:
   builder.Services.AddDbContext<AlunoDbContext>(options =>
       options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
   ```

3. Adicione a connection string no `appsettings.json`

4. Execute as migrations:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

## 📚 Referencias

- [ASP.NET Core Documentation](https://docs.microsoft.com/aspnet/core/)
- [Entity Framework Core Documentation](https://docs.microsoft.com/ef/core/)
- [Bootstrap Documentation](https://getbootstrap.com/)
- [Bootstrap Icons](https://icons.getbootstrap.com/)

## 👨‍💻 Autor

Desenvolvido como exercicio educacional de ASP.NET Core MVC com Entity Framework InMemory.

## 📄 Licenca

Este projeto e livre para uso educacional.
