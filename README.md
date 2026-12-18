<div align="center">

# 📚 BibliotecaApi

**API REST em ASP.NET Core para cadastro de autores e livros, com Entity Framework Core e SQL Server.**

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![.NET 8](https://img.shields.io/badge/.NET%208-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-85EA2D?style=for-the-badge&logo=swagger&logoColor=black)
![Status](https://img.shields.io/badge/status-em%20desenvolvimento-7c3aed?style=for-the-badge)

</div>

---

## 📑 Sumário

- [Sobre](#-sobre)
- [Tecnologias](#-tecnologias)
- [Estrutura do projeto](#-estrutura-do-projeto)
- [Como rodar](#-como-rodar)
- [Endpoints](#-endpoints)
- [Próximos passos](#-próximos-passos)
- [Autor](#-autor)

## 📌 Sobre

Projeto de estudo de uma Web API em camadas, com CRUD completo de autores e o relacionamento autor → livros. Todas as respostas seguem o mesmo envelope (`ResponseModel<T>`):

```json
{
  "dados": { },
  "mensagem": "Texto de retorno",
  "status": true
}
```

## 🧰 Tecnologias

- **C# / .NET 8** com **ASP.NET Core Web API**
- **Entity Framework Core 8** (migrations)
- **SQL Server** (SQL Express por padrão)
- **Swagger / Swashbuckle** para documentação dos endpoints

## 📁 Estrutura do projeto

A solução é dividida em projetos por responsabilidade:

```text
BibliotecaApi/
├── API/          # Controllers, Program.cs e configurações
├── Data/         # AppDbContext e migrations do EF Core
├── Dto/          # Objetos de entrada (criação e edição)
├── Models/       # Entidades (Autor, Livro) e ResponseModel
├── Services/     # Regras de negócio (interface + implementação)
└── Solution1.sln
```

## 🚀 Como rodar

**Pré-requisitos:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) e SQL Server (ou SQL Express).

1. Clone o repositório:

   ```bash
   git clone https://github.com/eolkazin/BibliotecaApi.git
   cd BibliotecaApi
   ```

2. Ajuste a connection string em `API/appsettings.json`, se precisar:

   ```json
   "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=DBAPIteste;Trusted_Connection=True;TrustServerCertificate=True"
   ```

3. Crie o banco aplicando as migrations:

   ```bash
   dotnet ef database update --project Data --startup-project API
   ```

4. Rode a API:

   ```bash
   dotnet run --project API
   ```

5. Abra o Swagger no endereço mostrado no terminal, em `/swagger`.

## 🔌 Endpoints

Base: `/api/Autor`

| Método | Rota | Descrição |
| --- | --- | --- |
| `GET` | `/ListarAutores` | Lista todos os autores |
| `GET` | `/ObterAutorPorId/{idAutor}` | Busca um autor pelo id |
| `GET` | `/BuscarAutorPorIdLivro/{idLivro}` | Busca o autor de um livro |
| `POST` | `/CriarAutor` | Cadastra um autor |
| `PUT` | `/EditarAutor` | Edita um autor |
| `DELETE` | `/ExcluirAutor/{idAutor}` | Exclui um autor |

Exemplo de corpo para `POST /CriarAutor`:

```json
{
  "nome": "Machado",
  "sobrenome": "de Assis"
}
```

Para `PUT /EditarAutor`, envie também o `id`.

## 🧭 Próximos passos

- [ ] CRUD de livros
- [ ] Validações nos DTOs
- [ ] Testes automatizados

## 👤 Autor

Feito por **Lucas Guerra** ([@eolkazin](https://github.com/eolkazin)).
