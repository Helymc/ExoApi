# ExoApi – API de gerenciamento de projetos

API REST em **ASP.NET Core (.NET 8)** com **Entity Framework Core + SQL Server**, autenticação **JWT** e documentação **Swagger**.

## Arquitetura em camadas

```
ExoApi/
├── Controllers/    -> Endpoints HTTP (ProjetosController, LoginController)
├── Domains/        -> Entidades (Projeto, Usuario)
├── Contexts/       -> ExoContext (Entity Framework / SQL Server)
├── Interfaces/     -> Contratos dos repositórios
├── Repositories/   -> Acesso a dados (CRUD)
├── ViewModels/     -> Modelos de entrada/saída (LoginViewModel, ErroResponse)
├── Middlewares/    -> ErroMiddleware (tratamento global de exceções)
└── Program.cs      -> Configuração (DI, JWT, Swagger, CORS)
db.sql              -> Script do banco ExoApi
```

## Como executar

1. Execute o `db.sql` no SSMS / Azure Data Studio (cria o banco `ExoApi`, tabelas e dados de teste).
2. Ajuste a connection string em `ExoApi/appsettings.json` para a sua instância do SQL Server
   (ex.: `Server=localhost\\SQLEXPRESS` ou `Server=localhost`).
3. Abra `ExoApi.sln` no Visual Studio e rode (F5), ou no terminal: `dotnet run --project ExoApi`.
4. Acesse o Swagger em `https://localhost:7008/swagger`.

## Endpoints

| Método | Rota                 | Acesso                       | Sucesso | Erros            |
|--------|----------------------|------------------------------|---------|------------------|
| POST   | /api/Login           | Público                      | 200     | 400, 401         |
| GET    | /api/Projetos        | Público                      | 200     | –                |
| GET    | /api/Projetos/{id}   | Público                      | 200     | 400, 404         |
| POST   | /api/Projetos        | Autenticado                  | 201     | 400, 401         |
| PUT    | /api/Projetos/{id}   | Autenticado                  | 200     | 400, 401, 404    |
| DELETE | /api/Projetos/{id}   | Somente **Administrador**    | 204     | 400, 401, 403, 404 |

Erros inesperados são capturados pelo `ErroMiddleware` e retornam JSON padronizado (500, 503 se o banco estiver indisponível, 409 em falha de gravação).

## Usuários de teste

| E-mail             | Senha    | Tipo          | Pode excluir? |
|--------------------|----------|---------------|---------------|
| admin@exoapi.com   | admin123 | Administrador | Sim           |
| comum@exoapi.com   | comum123 | Comum         | Não (403)     |

## Testando autenticação no Swagger / Insomnia

1. `POST /api/Login` com `{ "email": "admin@exoapi.com", "senha": "admin123" }`.
2. Copie o `token` retornado.
3. No Swagger clique em **Authorize** e cole o token (no Insomnia/Postman: Auth → Bearer Token).
4. Agora as rotas POST, PUT e DELETE ficam liberadas conforme o tipo de usuário.

Exemplo de corpo para POST/PUT:

```json
{
  "titulo": "App de Estoque",
  "descricao": "Controle de estoque da loja",
  "status": "Em andamento",
  "dataInicio": "2026-12-01",
  "tecnologias": "C#, React"
}
```
