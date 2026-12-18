# RangoJá

API de pedidos e delivery regional, desenvolvida como projeto acadêmico da disciplina de Padrões de Projeto (55PPR), do curso de Engenharia de Software da UDESC — CEAVI.

O objetivo é aplicar os 11 padrões GoF estudados na disciplina a problemas reais de domínio, de forma incremental. A primeira entrega (E1) contempla Singleton, Factory Method e Abstract Factory.

## Autor

**Marcos Felipe Batista Muniz** — estudante de Engenharia de Software e profissional de desenvolvimento de software e automação industrial, com aproximadamente nove anos de experiência em Indústria 4.0. Atuo com sistemas industriais, integrações, C#/.NET, Angular, Java, Python e bancos de dados relacionais.

[LinkedIn — Marcos Felipe Batista Muniz](https://www.linkedin.com/in/marcosfelipemuniz/)

## Funcionalidades

O escopo previsto para a E1 inclui:

- Cadastro de restaurantes e itens de cardápio, incluindo categoria, preço e tempo de preparo (RF01).
- Criação de pedidos e cálculo do subtotal (RF02).
- Configurações globais e geração de identificadores únicos de pedidos (RF03).
- Criação de pedidos por aplicativo, balcão ou telefone, com regras específicas por canal (RF04).
- Pagamento simulado com provedores distintos, análise antifraude e comprovantes compatíveis (RF05).

A infraestrutura da API, o Swagger e a persistência de demonstração `HealthTest` já foram executados e validados. A modelagem inicial de 38 tabelas está definida; sua implementação estrutural e os dados iniciais estão em desenvolvimento. Os requisitos de negócio e os padrões da E1 ainda não estão concluídos.

As entregas seguintes ampliarão o sistema com personalização de lanches, extras, estoque, checkout, rastreamento, fretes, descontos, notificações, relatórios e operações de carrinho.

## Tecnologias e decisões arquiteturais

| Componente | Decisão |
|---|---|
| Plataforma | .NET 11 / C# 15 |
| API | ASP.NET Core Web API com controllers |
| ORM | Entity Framework Core; Dapper opcional para consultas específicas |
| Banco | SQLite relacional em memória, nomeado e compartilhado |
| Persistência | Repositories, Fluent API e migrations do EF Core |
| Dados iniciais | Seeds executados automaticamente na inicialização |
| Injeção de dependências | Container nativo do .NET, com composition root em `RangoJa.App` |
| Demonstração | Swagger UI |

A escolha de .NET e da API foi realizada considerando a autorização do professor para adaptar a tecnologia e a experiência do autor. O foco permanece nos padrões de projeto, implementados explicitamente no domínio e na aplicação, e não em substituí-los por recursos do framework.

O SQLite permanece em memória enquanto a aplicação estiver ativa. Uma conexão de manutenção preserva o banco e cada requisição utiliza seu próprio `DbContext` scoped. Ao reiniciar a aplicação, os dados são recriados pelas migrations e seeds, facilitando a demonstração sem instalar um servidor de banco de dados.

O modelo de negócio utiliza nomes técnicos em inglês, identificadores `long` próprios em todas as tabelas, auditoria em UTC, exclusão lógica como padrão e valores monetários `decimal` no domínio. A exclusão física deverá ser explícita e respeitar a integridade referencial. As entidades não dependem do EF Core.

O uso de interfaces de repositories mantém a aplicação independente dos detalhes da persistência. As configurações globais e a sequência de pedidos serão tratadas por Singletons clássicos, distintos do ciclo de vida singleton do container de DI.

## Organização da solução

| Projeto | Responsabilidade |
|---|---|
| `RangoJa.App` | Inicialização, configuração e composição de dependências |
| `RangoJa.API` | Controllers e exposição HTTP |
| `RangoJa.Core` | Interfaces de persistência, serviços e casos de uso |
| `RangoJa.Domain` | Entidades, enums, abstrações e regras de domínio |
| `RangoJa.Contracts` | DTOs, requests e responses |
| `RangoJa.Infrastructure` | EF Core, SQLite, repositories, migrations, seeds e integrações |
| `RangoJa.UnitTests` / `RangoJa.IntegrationTests` | Projetos reservados; testes automatizados fora do escopo atual |

## Como compilar e executar

### Pré-requisitos

- SDK do .NET 11 instalado (`dotnet --list-sdks` para conferir).
- Visual Studio 2026 com suporte ao SDK e workload **ASP.NET e desenvolvimento Web**, ou Visual Studio Code com extensão C# / C# Dev Kit compatível.
- Git, caso deseje clonar o repositório.

Não é necessário instalar SQLite separadamente, configurar servidor de banco de dados ou executar `Update-Database`. Os pacotes NuGet são restaurados na compilação e o banco é inicializado pela aplicação.

### Visual Studio

1. Abra a solução `RangoJa.slnx` localizada em `src/backend` (ou localize-a nessa pasta caso tenha sido movida).
2. No Solution Explorer, clique com o botão direito em `RangoJa.App` e selecione **Set as Startup Project**.
3. Restaure os pacotes NuGet, se necessário, e compile a solução com `Ctrl + Shift + B`.
4. Selecione o perfil HTTP da aplicação e pressione `F5` (depuração) ou `Ctrl + F5` (sem depuração).
5. Abra `http://localhost:5000/swagger`, ou utilize o endereço informado no console.

### Visual Studio Code

Abra a pasta raiz do repositório no VS Code e utilize o terminal integrado (PowerShell, por exemplo):

```powershell
dotnet --list-sdks
dotnet restore ./src/backend/RangoJa.App/RangoJa.App.csproj
dotnet build ./src/backend/RangoJa.App/RangoJa.App.csproj
dotnet run --project ./src/backend/RangoJa.App/RangoJa.App.csproj --urls http://localhost:5000
```

Para compilar todos os projetos da solução, utilize `dotnet build` indicando o caminho real do arquivo `.slnx`. Os caminhos acima consideram a organização atual em `src/backend/RangoJa.App`.

Abra o Swagger no navegador: <http://localhost:5000/swagger>. Se a porta estiver ocupada ou o perfil utilizar outra URL, consulte a mensagem `Now listening on` no terminal. Para encerrar, pressione `Ctrl + C`.

### Verificação rápida

| Método | Endpoint | Finalidade |
|---|---|---|
| GET | `/api/health` | Verificar disponibilidade da API |
| GET | `/api/health/database` | Consultar registros de demonstração |
| POST | `/api/health/database` | Inserir mensagem através das camadas |

Exemplo de payload para o POST:

```json
{"mensagem":"teste de persistência"}
```

O serviço transforma a mensagem em maiúsculas e o banco gera o identificador. Uma nova consulta deve recuperar o registro. Após reiniciar a API, somente os dados iniciais devem permanecer.

## Modelagem do banco de dados

### Croqui inicial — em português

Esboço da concepção inicial, anterior à consolidação dos campos e relacionamentos.

![Croqui inicial do banco de dados](images/croqui-inicial.png)

### Modelo relacional consolidado — em inglês

Modelo planejado com 38 tabelas de negócio, além da tabela provisória `HealthTest` e das tabelas internas do EF Core. O estoque é compartilhado por restaurante, as receitas padrão são representadas por associações entre itens e as personalizações compradas são preservadas separadamente. O desenho representa o planejamento e deverá ser confrontado com as migrations efetivamente geradas.

[Ampliar o diagrama relacional (SVG)](images/modelo-relacional.svg)

![Modelo relacional consolidado](images/modelo-relacional.svg)

[Dicionário de dados e ordem de dependências](docs/modelo-dados.md).

## Documentação do projeto

- [Padrões de projeto — E1](docs/padroes.md): propostas de implementação, participantes, diagramas e alternativas descartadas.
- [Progresso e riscos](docs/progresso.md): acompanhamento incremental; será atualizado para o checkpoint da E3 (`v3.0-rc`).
- `IMPLEMENTATION_REPORT.md`: relatório da infraestrutura delegada ao Codex, previsto para ser gerado após a conclusão dessa atividade.


## Declaração de uso de inteligência artificial

Utilizei ferramentas de inteligência artificial (ChatGPT e Codex) como apoio ao desenvolvimento, à discussão de alternativas, à revisão da arquitetura, à documentação e à automação de código estrutural repetitivo, incluindo entidades, mapeamentos, contratos, repositories, migrations e dados iniciais.

As decisões de negócio, a definição da arquitetura e a aprovação das soluções adotadas são de minha responsabilidade. As sugestões das ferramentas foram avaliadas e aceitas ou rejeitadas por mim. A implementação e a compreensão dos padrões GoF são de minha responsabilidade; o trabalho delegado nesta etapa não inclui sua implementação. O código gerado será revisado e validado antes de integrar a entrega acadêmica.

## Banco de dados, persistência e inicialização automática

### SQLite In-Memory

A aplicação utiliza o **SQLite In-Memory** como banco de dados relacional, tendo o **Entity Framework Core** como principal mecanismo de persistência e o Dapper como ferramenta complementar para eventuais consultas específicas.

A escolha do SQLite em memória foi motivada pelo caráter acadêmico do projeto e pela necessidade de facilitar sua execução e avaliação, eliminando a necessidade de instalar, configurar ou manter um servidor de banco de dados externo.

A cada inicialização da aplicação, toda a estrutura do banco de dados é criada automaticamente em memória através das migrations do Entity Framework Core, incluindo:

- Tabelas;
- Relacionamentos;
- Índices;
- Chaves primárias;
- Chaves estrangeiras;
- Restrições de integridade.

Ao encerrar a aplicação, todos os dados armazenados em memória são descartados. Na próxima execução, o banco será reconstruído e disponibilizado novamente em seu estado inicial.

### Possibilidade de migração para um banco de dados persistente

Apesar da utilização do SQLite em memória, a arquitetura foi projetada para reduzir o acoplamento entre as regras de negócio e o mecanismo de persistência.

A utilização do Repository Pattern, do Entity Framework Core e do princípio da inversão de dependências (DIP) facilita uma futura migração para outros bancos de dados, como:

- SQLite em arquivo;
- SQL Server;
- PostgreSQL;
- MySQL;
- Oracle.

Essa mudança ficará concentrada principalmente na camada `RangoJa.Infrastructure`, envolvendo a substituição do provider do Entity Framework, a configuração da connection string e eventuais adaptações nos mapeamentos, migrations e scripts SQL, de acordo com as particularidades do banco escolhido.

Dessa forma, as entidades do domínio e as regras de negócio poderão ser preservadas, minimizando o impacto de uma mudança na tecnologia de persistência.

### Gerenciamento do ciclo de vida do banco de dados

Para garantir que o banco SQLite permaneça disponível durante toda a execução da aplicação, foi adotada uma estratégia que combina diferentes ciclos de vida do container de injeção de dependências do .NET.

| Componente | Ciclo de vida | Responsabilidade |
|---|---|---|
| `SqliteDatabase` | Singleton | Manter uma conexão permanente com o SQLite em memória. |
| `RangoJaDbContext` | Scoped | Disponibilizar uma instância independente do contexto de persistência por requisição. |
| Repositories | Scoped | Executar operações de persistência utilizando o contexto associado à requisição. |
| `DatabaseInitializer` | Scoped | Executar as migrations e os seeds durante a inicialização. |

A classe `SqliteDatabase` é registrada com ciclo de vida **Singleton** no container de injeção de dependências.

Sua responsabilidade é manter uma conexão aberta durante toda a vida útil da aplicação, garantindo que o banco SQLite em memória não seja destruído quando as conexões utilizadas pelas requisições forem encerradas.

Por outro lado, o `RangoJaDbContext` utiliza o ciclo de vida **Scoped**, uma vez que o contexto do Entity Framework não é thread-safe e não deve ser compartilhado entre requisições concorrentes.

Dessa forma:

- Existe uma única instância de `SqliteDatabase` por container de dependências.
- Uma conexão permanece aberta durante toda a execução da aplicação.
- Cada requisição HTTP possui seu próprio escopo de dependências.
- Cada escopo possui sua própria instância do `DbContext`.
- Os repositories de uma mesma requisição compartilham o contexto daquele escopo.
- Todas as requisições acessam o mesmo banco de dados em memória.
- Ao finalizar a aplicação, as conexões são encerradas e o banco é descartado.

```mermaid
flowchart TD
    APP["RangoJá API"]
    DB[("SQLite In-Memory")]
    SINGLETON["SqliteDatabase - Singleton"]

    APP --> SINGLETON
    SINGLETON -->|Conexão permanente| DB

    APP --> R1["Requisição HTTP 1"]
    APP --> R2["Requisição HTTP 2"]
    APP --> R3["Requisição HTTP 3"]

    R1 --> C1["DbContext - Scope 1"]
    R2 --> C2["DbContext - Scope 2"]
    R3 --> C3["DbContext - Scope 3"]

    C1 --> DB
    C2 --> DB
    C3 --> DB
```

> **Observação:** o gerenciamento do ciclo de vida Singleton através do container de injeção de dependências é uma decisão de infraestrutura e não substitui as implementações clássicas do padrão Singleton GoF exigidas pela disciplina. Os Singletons responsáveis pelas configurações globais da plataforma e pela geração de identificadores únicos dos pedidos serão implementados explicitamente no código.

### População inicial do banco de dados (Seeds)

Com o objetivo de facilitar a avaliação acadêmica, a demonstração das funcionalidades e os testes manuais da aplicação, foi adotado um mecanismo de população automática do banco de dados, conhecido como **Database Seeding**.

Após a execução das migrations, a aplicação executa os scripts de população inicial, disponibilizando um conjunto de dados previamente cadastrados, sem que seja necessário realizar manualmente todos os cadastros a cada execução.

A população inicial foi planejada para contemplar:

- Configurações globais da plataforma;
- Usuários de demonstração;
- Roles e permissões;
- Configurações de usuários;
- Países, estados e cidades;
- Endereços e telefones;
- Restaurantes fictícios;
- Proprietários e funcionários;
- Categorias;
- Cardápios e produtos;
- Ingredientes e receitas;
- Estoques compartilhados entre cardápios;
- Canais de venda;
- Status de pedidos;
- Tarifas de frete;
- Provedores de pagamento fictícios;
- Cupons de desconto.

Os scripts são organizados em ordem de execução, respeitando as dependências entre as tabelas e garantindo a integridade referencial dos dados inseridos.

Esses scripts são incorporados ao assembly da camada de infraestrutura como **Embedded Resources**, eliminando a necessidade de distribuir arquivos SQL separadamente durante a execução da aplicação.

A existência desses registros iniciais não elimina a necessidade de disponibilizar operações de cadastro, consulta, alteração e exclusão (CRUD) nas funcionalidades em que essas operações sejam aplicáveis.

Os dados iniciais possuem finalidade exclusivamente acadêmica e demonstrativa, não representando informações reais de clientes, restaurantes ou instituições financeiras.

### Fluxo de inicialização da aplicação

```mermaid
flowchart TD
    A["Inicialização da aplicação"] --> B["Carregamento das configurações"]
    B --> C["Registro das dependências"]
    C --> D["Abertura da conexão permanente SQLite"]
    D --> E["Criação do banco em memória"]
    E --> F["Execução das migrations"]
    F --> G["Criação das tabelas e relacionamentos"]
    G --> H["Execução dos seeds"]
    H --> I["Banco de dados inicializado"]
    I --> J["Inicialização do servidor HTTP"]
    J --> K["API e Swagger disponíveis"]
```

A API somente será disponibilizada após a conclusão bem-sucedida da inicialização do banco de dados, garantindo que todas as estruturas e os dados iniciais estejam disponíveis antes do recebimento das primeiras requisições.

### Benefícios da abordagem adotada

- Facilidade de instalação e execução;
- Ausência de dependências externas de banco de dados;
- Ambiente de demonstração reproduzível;
- Reconstrução automática do banco a cada execução;
- Disponibilidade imediata de dados para testes;
- Integridade referencial através de um banco relacional;
- Isolamento dos contextos de persistência entre requisições;
- Separação entre domínio e infraestrutura;
- Facilidade de manutenção e evolução;
- Possibilidade de migração futura para um banco de dados persistente.

Essa abordagem permite que o avaliador concentre sua atenção nas funcionalidades do sistema e, principalmente, nas implementações dos padrões de projeto exigidos pela disciplina, sem a necessidade de realizar configurações adicionais de infraestrutura.

### SQL Explorer via Swagger

Exclusivamente para fins acadêmicos e para facilitar os testes e a avaliação do professor, a aplicação disponibiliza um SQL Explorer integrado ao Swagger.

Essa funcionalidade permite consultar diretamente o banco SQLite em memória, sem a necessidade de instalar ferramentas externas de gerenciamento de banco de dados.

#### Endpoints disponíveis

| Método | Endpoint | Finalidade |
|---|---|---|
| GET | `/api/database/tables` | Listar todas as tabelas existentes. |
| GET | `/api/database/schema/{tableName}` | Consultar a estrutura de uma tabela. |
| POST | `/api/database/query` | Executar consultas SQL. |

#### Como utilizar

1. Execute a aplicação e acesse o Swagger.
2. Localize a seção `DatabaseExplorer`.
3. Selecione o endpoint `POST /api/database/query`.
4. Clique em **Try it out**.
5. Informe a consulta SQL no corpo da requisição, conforme o exemplo abaixo.
6. Clique em **Execute** e visualize os resultados retornados em formato JSON.

```json
{
  "sql": "SELECT * FROM Restaurants"
}
```

São permitidas consultas com `SELECT`, `JOIN`, `WHERE`, `GROUP BY`, `ORDER BY` e funções de agregação.

O resultado apresenta os registros encontrados, os nomes das colunas, a quantidade de registros retornados e o tempo de execução da consulta.

> **Atenção:** este recurso destina-se exclusivamente ao ambiente local de desenvolvimento (`Development`), utilizando dados fictícios para fins acadêmicos. Comandos de alteração do banco são bloqueados pelo mecanismo de consulta, que não constitui um sandbox SQL completo. Por questões de segurança, essa funcionalidade não deve ser disponibilizada em ambientes de produção.

## Frontend Angular

A interface está em `src/frontend`. Inicie a API na porta 5000 e, em outro terminal:

```powershell
cd src/frontend
npm ci
npm start
```

Abra [http://localhost:4200](http://localhost:4200). O proxy encaminha `/api` para `http://localhost:5000`.

As instruções completas, incluindo configuração local de JWT, estão no [README do frontend](src/frontend/README.md). Consulte o [relatório da implementação](FRONTEND_IMPLEMENTATION.md) para as telas, validações e dependências dos endpoints ainda não implementados. Enquanto `/api/users/me` retornar 501, os menus por perfil permanecerão indisponíveis.
