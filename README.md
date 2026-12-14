# Descrição do Projeto

## Visão Geral do Projeto
Este é um projeto de API de Lista de Tarefas, onde os usuários podem gerenciar suas tarefas de forma eficaz.

## Tecnologias
- .NET 10
- ASP.NET Core Web API
- Swagger/Swashbuckle
- EF Core 10 (PostgreSQL via Npgsql)
- FluentValidation
- Cronos (jobs agendados em background)
- Health checks
- Testes com xUnit, Moq e EF Core InMemory
- Arquitetura em camadas (Domain/Application/Infrastructure)

## Tarefa
- Criar uma API RESTful para gerenciamento de tarefas.
- Implementar CRUD: Criar, Ler, Atualizar e Deletar tarefas.
- Implementar documentação utilizando Swagger.

## Observação sobre o Banco de Dados
O projeto utiliza PostgreSQL. A connection string `ListaDeTarefaConnection` é configurada em `appsettings.json`, com base no modelo `appsettings.Example.json` (use User Secrets para senhas).

## Configuração de E-mail
A seção `Email` define `Ativo`, `Host`, `Porta`, `Usuario`, `Senha` e `Remetente`. O envio SMTP usa sempre SSL/TLS. Quando uma tarefa é atribuída a uma pessoa, ela é notificada por e-mail.

## Jobs em Background
A seção `Jobs` define o fuso horário (`FusoHorario`, padrão `America/Sao_Paulo`). Os jobs são agendados por expressões cron, incluindo a geração do relatório semanal. Eventos de domínio são processados em background por uma fila.

## Endpoints Básicos
As rotas seguem o padrão `api/[controller]/[action]`; consulte o Swagger para os caminhos exatos.

### Tarefa (`api/Tarefa`)
- **POST**: Criar uma nova tarefa
- **GET**: Listar todas as tarefas
- **GET** /{id}: Recuperar uma tarefa específica
- **GET** /{descricao}: Buscar tarefa por descrição
- **PUT** `/tarefas/{id}`: Atualizar a descrição (`{"descricao":"Nova descrição"}`), sem alterar o status. A rota anterior `/api/Tarefa/Atualizar/{id}` também está disponível.
- **PATCH** `/tarefas/{id}/concluir`: Concluir uma tarefa.
- **PUT** `/tarefas/{id}/pessoa/{pessoaId}`: Atribuir uma pessoa e disparar a notificação. As respostas de tarefa incluem `pessoaId` (nulo quando não atribuída).
- **DELETE** /{id}: Deletar uma tarefa

Exceções de domínio retornam `ProblemDetails`: 400 para argumentos inválidos, 404 para recursos inexistentes e 409 para conflitos, como descrição duplicada ou tarefa já concluída. O campo `status` não é aceito na atualização, inclusive na rota anterior; use a rota de conclusão.

**GET** `/health`: verificar a saúde da aplicação e do banco de dados.

### Pessoa (`api/Pessoa`)
- **POST**: Criar uma pessoa
- **GET** /{id}: Recuperar uma pessoa

### Relatório Semanal (`api/RelatorioSemanal`)
- **POST**: Gerar relatório semanal
- **GET**: Obter o último relatório

### Estatística de Tarefa (`api/EstatisticaTarefa`)
- **GET** /{tarefaId}: Obter estatística de uma tarefa

### Valores de Status
- P: Pendente
- C: Concluída

## Arquitetura do projeto
- **Domain:** Contém as entidades, eventos e regras de negócio.
- **Application:** Contém a lógica de aplicação, DTOs, validações e os serviços.
- **Infrastructure:** Contém a base de dados, repositórios, jobs, eventos e notificações.
- **API (ListaDeTarefa):** Controllers, Swagger e configuração.
- **Test:** Testes unitários e de integração.

## Como Executar a API
  - .NET 10 SDK instalado
  - PostgreSQL configurado
  - `appsettings.json` criado a partir de `appsettings.Example.json`

Para rodar a API, execute os seguintes comandos:
1. `dotnet restore`
2. `dotnet build`
3. `dotnet run --project ListaDeTarefa`

Para rodar os testes: `dotnet test`

## Comandos do EF Core
- `dotnet ef migrations add AdicionaClasseTarefa --startup-project ../ListaDeTarefa`
- `dotnet ef database update --startup-project ../ListaDeTarefa`

### URL do Swagger
Após executar a API, você pode acessar a documentação do Swagger em: `http://localhost:<porta>/swagger`
