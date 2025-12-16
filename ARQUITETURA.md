# Documentação Arquitetural - PublicSurvey

## 1. Visão Geral da Arquitetura

O PublicSurvey utiliza uma **Arquitetura em Camadas (Layered Architecture)**, também conhecida como **Arquitetura N-Tier**. Esta arquitetura separa a aplicação em camadas lógicas, cada uma com responsabilidades específicas.

## 2. Diagrama de Camadas

```
┌─────────────────────────────────────────────────────────┐
│                  Camada de Apresentação                 │
│  ┌──────────────────┐      ┌──────────────────┐        │
│  │  PublicSurvey.Web│      │  PublicSurvey.Api│        │
│  │  (ASP.NET MVC)   │      │  (Web API REST)  │        │
│  └────────┬─────────┘      └────────┬─────────┘        │
└───────────┼──────────────────────────┼──────────────────┘
            │                          │
┌───────────┼──────────────────────────┼──────────────────┐
│           │   Camada de Aplicação    │                  │
│           │  ┌──────────────────┐   │                  │
│           └──▶ PublicSurvey.     │◀──┘                  │
│              │ Application        │                      │
│              │ (Serviços, DTOs)   │                      │
│              └─────────┬──────────┘                      │
└────────────────────────┼────────────────────────────────┘
                         │
┌────────────────────────┼────────────────────────────────┐
│           Camada de Acesso a Dados                      │
│              ┌──────────────────┐                       │
│              │ PublicSurvey.Data │                       │
│              │ (Entity Framework)│                      │
│              └─────────┬──────────┘                      │
└────────────────────────┼────────────────────────────────┘
                         │
┌────────────────────────┼────────────────────────────────┐
│              Camada de Domínio                           │
│              ┌──────────────────┐                       │
│              │PublicSurvey.Domain│                      │
│              │   (Entidades)     │                      │
│              └───────────────────┘                      │
└─────────────────────────────────────────────────────────┘
```

## 3. Descrição das Camadas

### 3.1. Camada de Domínio (PublicSurvey.Domain)

**Responsabilidade**: Contém as entidades de negócio e regras de domínio.

**Componentes**:
- `Survey`: Representa uma pesquisa
- `Question`: Representa uma pergunta dentro de uma pesquisa
- `Option`: Representa uma opção de resposta para uma pergunta
- `Answer`: Representa uma resposta submetida por um usuário

**Justificativa**: 
- Separação clara das entidades de negócio
- Facilita reutilização em diferentes contextos
- Independente de frameworks externos

### 3.2. Camada de Acesso a Dados (PublicSurvey.Data)

**Responsabilidade**: Gerencia acesso e persistência de dados.

**Componentes**:
- `AppDbContext`: Contexto do Entity Framework Core
- `Migrations`: Versionamento do esquema do banco de dados

**Justificativa**:
- Centraliza toda lógica de acesso a dados
- Facilita mudança de provedor de banco de dados (SQLite → SQL Server)
- Entity Framework Core abstrai SQL e facilita desenvolvimento

**Como garante funcionamento**:
- Migrations garantem que o banco de dados está sempre atualizado
- DbContext gerencia conexões e transações
- Configuração de relacionamentos garante integridade referencial

### 3.3. Camada de Aplicação (PublicSurvey.Application)

**Responsabilidade**: Contém lógica de negócio e orquestração de operações.

**Componentes**:
- `ISurveyService` / `SurveyService`: Serviço para criação de pesquisas
- `DTOs`: Objetos de transferência de dados (CreateSurveyRequest, SurveyResponse, etc.)

**Justificativa**:
- Separa lógica de negócio da apresentação
- Facilita testes unitários
- DTOs evitam expor entidades de domínio diretamente

**Como garante funcionamento**:
- Validações de negócio centralizadas
- Tratamento de erros consistente
- Logging para rastreabilidade

### 3.4. Camada de Apresentação - API (PublicSurvey.Api)

**Responsabilidade**: Expõe endpoints REST para consumo externo.

**Componentes**:
- `SurveysController`: Controlador REST com endpoints:
  - `POST /api/surveys` - Criar pesquisa
  - `GET /api/surveys/{id}` - Obter pesquisa
  - `POST /api/surveys/{id}/answers` - Submeter respostas
  - `GET /api/surveys/{id}/summary` - Obter resumo

**Justificativa**:
- Separação entre API e frontend permite múltiplos clientes
- Swagger fornece documentação automática
- Padrão REST facilita integração

**Como garante funcionamento**:
- Validação de ModelState
- Tratamento de exceções com códigos HTTP apropriados
- Logging de operações
- Swagger para documentação e testes

### 3.5. Camada de Apresentação - Web (PublicSurvey.Web)

**Responsabilidade**: Interface web para usuários finais.

**Componentes**:
- `HomeController`: Controlador MVC
- Views: Páginas Razor para renderização
- Serviços HTTP: Consumo da API REST

**Justificativa**:
- Server-side rendering para SEO
- Integração nativa com .NET
- Bootstrap para interface responsiva

**Como garante funcionamento**:
- HttpClient configurado para comunicação com API
- Tratamento de erros de rede
- Validação client-side e server-side

## 4. Fluxo de Dados

### 4.1. Criação de Pesquisa

```
Cliente (Browser)
    ↓ HTTP POST /api/surveys
SurveysController
    ↓ Validação ModelState
SurveyService.CreateSurveyAsync()
    ↓ Validação de Negócio
AppDbContext.Surveys.Add()
    ↓ SaveChangesAsync()
SQLite Database
```

### 4.2. Visualização de Pesquisa

```
Cliente (Browser)
    ↓ HTTP GET /api/surveys/{id}
SurveysController.GetSurvey()
    ↓
AppDbContext.Surveys
    ↓ Include() para carregar relacionamentos
SQLite Database
    ↓
SurveyResponse (DTO)
    ↓ JSON
Cliente (Browser)
```

## 5. Componentes do .NET Framework Utilizados e Justificativas

### 5.1. ASP.NET Core Web API

**Componente**: `Microsoft.AspNetCore.App` (ASP.NET Core)

**Uso na Solução**: 
- Framework para criação da API REST (PublicSurvey.Api)
- Expõe endpoints HTTP para consumo externo
- Gerencia requisições HTTP e respostas JSON

**Justificativa da Escolha**: 
- **Framework Oficial Microsoft**: Suportado oficialmente com atualizações regulares de segurança
- **Alta Performance**: Performance comparável a Node.js e Go, otimizado para .NET 8
- **Middleware Pipeline**: Permite adicionar funcionalidades (CORS, autenticação, logging) de forma modular
- **Dependency Injection Nativo**: Integrado ao framework, facilita gerenciamento de dependências
- **Swagger/OpenAPI**: Documentação automática da API sem código adicional
- **Multiplataforma**: Funciona em Windows, Linux e macOS

**Como Garante Funcionamento da Solução**:
- **Pipeline de Middleware**: Processa requisições HTTP em sequência (CORS → Routing → Controllers)
- **Model Binding**: Converte automaticamente JSON para objetos C# e valida dados
- **Dependency Injection**: Resolve automaticamente dependências (DbContext, Services) injetadas nos controllers
- **Tratamento de Exceções**: Middleware de exceções captura erros e retorna respostas HTTP apropriadas
- **Validação Automática**: `[ApiController]` valida ModelState automaticamente e retorna 400 Bad Request quando inválido

**Atende aos Requisitos**:
- ✅ Permite criação de serviços RESTful
- ✅ Suporta múltiplos clientes (web, mobile, desktop)
- ✅ Facilita integração com front-end através de HTTP/JSON

### 5.2. ASP.NET Core MVC

**Componente**: `Microsoft.AspNetCore.App` (ASP.NET Core MVC)

**Uso na Solução**: 
- Framework para criação do front-end web (PublicSurvey.Web)
- Renderização server-side de views Razor
- Controllers MVC para gerenciar requisições HTTP

**Justificativa da Escolha**: 
- **Integração Nativa**: Mesma stack tecnológica do backend, reduz complexidade
- **SEO-Friendly**: Server-side rendering facilita indexação por motores de busca
- **Segurança Built-in**: Proteções contra XSS, CSRF integradas ao framework
- **Rapidez de Desenvolvimento**: Menos configuração comparado a SPAs (React, Angular)
- **Razor Views**: Sintaxe intuitiva para templates HTML com C#
- **Bootstrap Integrado**: Suporte nativo a frameworks CSS modernos

**Como Garante Funcionamento da Solução**:
- **Routing**: Sistema de rotas mapeia URLs para controllers e actions
- **View Engine**: Razor renderiza views HTML dinamicamente com dados do servidor
- **HttpClient**: Configurado via Dependency Injection para comunicação com API REST
- **Model Binding**: Converte dados de formulários HTML para objetos C#
- **Validação Client-Side e Server-Side**: Validações JavaScript e C# garantem integridade dos dados

**Atende aos Requisitos**:
- ✅ Interface web para usuários finais
- ✅ Consumo da API REST através de HttpClient
- ✅ Renderização server-side para melhor performance inicial

### 5.3. Entity Framework Core

**Componente**: `Microsoft.EntityFrameworkCore` e `Microsoft.EntityFrameworkCore.Sqlite`

**Uso na Solução**: 
- ORM (Object-Relational Mapping) para acesso a dados
- Gerencia persistência de entidades (Survey, Question, Option, Answer)
- Executa migrations para versionamento do banco de dados

**Justificativa da Escolha**: 
- **Produtividade**: Reduz código SQL manual em ~70%, acelera desenvolvimento
- **Migrations**: Sistema robusto de versionamento do esquema do banco de dados
- **LINQ**: Consultas type-safe com IntelliSense, reduz erros em tempo de compilação
- **Code First**: Desenvolvimento orientado a código, não banco de dados
- **Multiplataforma**: Suporta SQLite, SQL Server, PostgreSQL, MySQL, etc.
- **Change Tracking**: Detecta alterações automaticamente, facilita operações CRUD

**Como Garante Funcionamento da Solução**:
- **DbContext**: Gerencia conexões com banco de dados e ciclo de vida das entidades
- **Change Tracking**: Detecta automaticamente alterações nas entidades e gera SQL apropriado
- **Relacionamentos**: Configuração de relacionamentos (1:N) garante integridade referencial
- **Cascade Delete**: Configurado para deletar Questions e Options quando Survey é deletado
- **Transações Implícitas**: `SaveChangesAsync()` executa em transação, garante atomicidade
- **Migrations**: Garante que banco de dados está sempre sincronizado com modelo de entidades
- **Proteção SQL Injection**: Usa parameterized queries automaticamente, previne SQL injection

**Relação com a Solução dos Requisitos**:
- ✅ Persiste dados de pesquisas, perguntas, opções e respostas
- ✅ Garante integridade referencial entre entidades relacionadas
- ✅ Facilita consultas complexas (ex: resumo estatístico) através de LINQ
- ✅ Permite evolução do esquema do banco sem perder dados (migrations)

**Como Pode Ser Testado** (Diagrama):
```
┌─────────────────────────────────────────────────────────┐
│              Testes de Entity Framework                 │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  1. Teste de Persistência                               │
│     ┌──────────────┐                                    │
│     │  Test Method │                                    │
│     └──────┬───────┘                                    │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ UseInMemoryDb    │ ◄─── Isola testes do banco real│
│     │ (EF Core)       │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ AppDbContext     │                                │
│     │ .Add()           │                                │
│     │ .SaveChanges()   │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Assert          │                                │
│     │ - Id > 0        │                                │
│     │ - Relacionamentos│                                │
│     └──────────────────┘                                │
│                                                         │
│  2. Teste de Relacionamentos                            │
│     ┌──────────────┐                                    │
│     │  Test Method │                                    │
│     └──────┬───────┘                                    │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Create Survey    │                                │
│     │ with Questions   │                                │
│     │ and Options      │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Include()        │ ◄─── Eager Loading            │
│     │ ThenInclude()    │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Assert          │                                │
│     │ - Survey.Questions│                                │
│     │ - Question.Options│                                │
│     └──────────────────┘                                │
│                                                         │
│  3. Teste de Cascade Delete                             │
│     ┌──────────────┐                                    │
│     │  Test Method │                                    │
│     └──────┬───────┘                                    │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Delete Survey    │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Assert          │                                │
│     │ - Questions = 0 │                                │
│     │ - Options = 0   │                                │
│     └──────────────────┘                                │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

### 5.4. Dependency Injection (Microsoft.Extensions.DependencyInjection)

**Componente**: `Microsoft.Extensions.DependencyInjection`

**Uso na Solução**: 
- Inversão de controle para gerenciar dependências entre componentes
- Registra serviços (DbContext, SurveyService, HttpClient) no container DI
- Injeta dependências automaticamente em controllers e serviços

**Justificativa da Escolha**: 
- **Facilita Testes**: Permite substituir dependências reais por mocks em testes
- **Reduz Acoplamento**: Componentes dependem de interfaces, não implementações concretas
- **Gerencia Ciclo de Vida**: Automaticamente gerencia criação e destruição de objetos
- **Padrão da Indústria**: Amplamente utilizado em aplicações .NET modernas
- **Integrado ao Framework**: Não requer bibliotecas externas

**Como Garante Funcionamento da Solução**:
- **Container DI**: Resolve automaticamente dependências ao criar controllers e serviços
- **Scoped Services**: Garante uma instância de DbContext por requisição HTTP
- **Singleton Services**: HttpClient é reutilizado entre requisições, melhora performance
- **Factory Pattern**: Permite criar instâncias sob demanda (ex: HttpClient com base URL configurável)

### 5.5. Logging (Microsoft.Extensions.Logging)

**Componente**: `Microsoft.Extensions.Logging`

**Uso na Solução**: 
- Registro de eventos, erros e informações de debug
- Implementado em controllers, serviços e middleware

**Justificativa da Escolha**: 
- **Rastreabilidade**: Permite rastrear operações e identificar problemas
- **Debugging Facilitado**: Logs ajudam a identificar bugs em desenvolvimento
- **Monitoramento**: Integração com sistemas de monitoramento (Application Insights, Serilog)
- **Estruturado**: Logs estruturados facilitam análise e busca

**Como Garante Funcionamento da Solução**:
- **ILogger<T>**: Interface genérica permite logging tipado por classe
- **Níveis de Log**: Debug, Information, Warning, Error permitem filtrar logs por importância
- **Logs Estruturados**: Parâmetros nomeados facilitam busca e análise
- **Integração com Middleware**: Logging automático de requisições HTTP

## 6. Decisões Arquiteturais e Justificativas Detalhadas

### 6.1. Por que Arquitetura em Camadas?

**Decisão**: Separar aplicação em camadas lógicas (Domain, Data, Application, Presentation)

**Alternativas consideradas**:
- **Arquitetura Monolítica simples**: Rejeitada - código misturado, difícil manutenção e testes
- **Microserviços**: Rejeitada - complexidade desnecessária para o escopo atual, overhead de comunicação
- **Arquitetura Hexagonal**: Considerada, mas camadas são mais simples e adequadas ao escopo

**Justificativa da Escolha**:
- **Balance entre Simplicidade e Organização**: Não é nem muito simples (monolítica) nem muito complexa (microserviços)
- **Facilita Testes**: Cada camada pode ser testada isoladamente com mocks
- **Padrão Amplamente Conhecido**: Desenvolvedores .NET conhecem este padrão, facilita onboarding
- **Separação de Responsabilidades**: Cada camada tem uma responsabilidade clara, facilita manutenção
- **Reutilização**: Componentes podem ser reutilizados (ex: Application pode ser usado por API e Web)
- **Evolução Independente**: Camadas podem evoluir independentemente sem afetar outras

**Como Atende aos Requisitos**:
- ✅ Componentes do .NET Framework são claramente identificados por camada
- ✅ Cada componente tem justificativa clara de uso
- ✅ Facilita demonstração de como componentes garantem funcionamento

### 6.2. Por que Separar API e Web?

**Decisão**: Dois projetos separados (PublicSurvey.Api e PublicSurvey.Web)

**Alternativas consideradas**:
- **Apenas MVC**: Rejeitada - limita consumo por outros clientes (mobile, desktop, integrações)
- **Apenas API com SPA**: Rejeitada - requer mais configuração (React/Angular), pior SEO, mais complexo
- **API e Web no mesmo projeto**: Considerada, mas separação permite deploy independente

**Justificativa da Escolha**:
- **API Permite Múltiplos Clientes**: Web, mobile apps, desktop apps, integrações com outros sistemas
- **Web MVC Oferece Melhor SEO**: Server-side rendering facilita indexação por motores de busca
- **Desenvolvimento Mais Rápido**: MVC é mais rápido de desenvolver que SPA para este escopo
- **Separação Permite Evolução Independente**: API pode evoluir sem afetar Web e vice-versa
- **Deploy Independente**: API e Web podem ser deployados em servidores diferentes se necessário
- **Testabilidade**: API pode ser testada independentemente do front-end

**Como Atende aos Requisitos**:
- ✅ Demonstra relação clara entre front-end e back-end
- ✅ Justifica escolha de cada componente (API REST e MVC)
- ✅ Demonstra protocolo de comunicação (HTTP/REST)

### 6.3. Por que Entity Framework Core?

**Decisão**: Usar Entity Framework Core como ORM para acesso a dados

**Alternativas consideradas**:
- **ADO.NET puro**: Rejeitada - muito código boilerplate, propenso a erros SQL, difícil manutenção
- **Dapper**: Rejeitada - menos recursos (sem migrations automáticas), mais código manual, menos type-safe
- **NHibernate**: Rejeitada - mais complexo, menos suporte da comunidade .NET Core

**Justificativa da Escolha**:
- **Migrations Facilitam Versionamento**: Sistema robusto de migrations garante que banco está sempre sincronizado
- **LINQ Oferece Consultas Type-Safe**: IntelliSense e verificação em tempo de compilação reduzem erros
- **Code First Permite Desenvolvimento Orientado a Código**: Modelo de entidades é a fonte da verdade, não SQL
- **Reduz Código SQL Manual**: ~70% menos código comparado a ADO.NET
- **Suporte a Múltiplos Provedores**: SQLite (dev), SQL Server (produção), PostgreSQL, MySQL, etc.
- **Change Tracking Automático**: Detecta alterações e gera SQL apropriado automaticamente
- **Proteção SQL Injection**: Usa parameterized queries automaticamente

**Como Atende aos Requisitos**:
- ✅ Demonstra escolha do componente de acesso a dados (Entity Framework Core)
- ✅ Justifica escolha com comparação de alternativas
- ✅ Demonstra como se relaciona com a solução (persistência, relacionamentos, migrations)
- ✅ Demonstra como pode ser testado (diagrama de testes na seção 5.3)

### 6.4. Por que SQLite?

**Decisão**: Usar SQLite como banco de dados inicial

**Alternativas consideradas**:
- **SQL Server**: Considerada para produção, mas SQLite é adequado para desenvolvimento e MVP
- **PostgreSQL**: Considerada, mas SQLite é mais simples para começar
- **In-Memory Database**: Considerada apenas para testes

**Justificativa da Escolha**:
- **Simplicidade**: Não requer instalação de servidor de banco de dados separado
- **Portabilidade**: Arquivo único facilita deploy, backup e versionamento
- **Adequado para MVP**: Perfeito para desenvolvimento e prototipagem
- **Fácil Migração**: Entity Framework permite migrar para SQL Server/PostgreSQL facilmente
- **Zero Configuração**: Funciona out-of-the-box, ideal para desenvolvimento

**Como Atende aos Requisitos**:
- ✅ Demonstra escolha adequada de tecnologia pensando em stakeholders (simplicidade para desenvolvedores)

## 7. Integração Front-End e Back-End

### 7.1. Relação entre Componentes Front-End e Back-End

```
┌─────────────────────────────────────────────────────────────┐
│                    Cliente (Browser)                        │
│  ┌──────────────────────────────────────────────────────┐  │
│  │  PublicSurvey.Web (ASP.NET Core MVC)                 │  │
│  │  ┌────────────────────────────────────────────────┐  │  │
│  │  │  Controllers (HomeController, SurveysController)│  │  │
│  │  │  Views (Razor)                                  │  │  │
│  │  └──────────────┬─────────────────────────────────┘  │  │
│  │                 │                                      │  │
│  │                 ▼                                      │  │
│  │  ┌────────────────────────────────────────────────┐  │  │
│  │  │  SurveyApiService (HttpClient)                │  │  │
│  │  │  - Serializa/Deserializa JSON                  │  │  │
│  │  │  - Tratamento de erros HTTP                    │  │  │
│  │  └──────────────┬─────────────────────────────────┘  │  │
│  └─────────────────┼──────────────────────────────────────┘  │
│                    │ HTTP/HTTPS (REST)                        │
│                    │ Protocolo: JSON over HTTP                │
│                    │                                          │
└────────────────────┼──────────────────────────────────────────┘
                     │
                     ▼
┌────────────────────┼──────────────────────────────────────────┐
│                    │  PublicSurvey.Api (ASP.NET Core Web API) │
│  ┌─────────────────┼──────────────────────────────────────┐  │
│  │                 │                                      │  │
│  │                 ▼                                      │  │
│  │  ┌────────────────────────────────────────────────┐  │  │
│  │  │  SurveysController                            │  │  │
│  │  │  - Validação ModelState                       │  │  │
│  │  │  - Tratamento de exceções                     │  │  │
│  │  └──────────────┬─────────────────────────────────┘  │  │
│  │                 │                                      │  │
│  │                 ▼                                      │  │
│  │  ┌────────────────────────────────────────────────┐  │  │
│  │  │  SurveyService (Application Layer)            │  │  │
│  │  │  - Lógica de negócio                          │  │  │
│  │  │  - Validações                                  │  │  │
│  │  └──────────────┬─────────────────────────────────┘  │  │
│  │                 │                                      │  │
│  │                 ▼                                      │  │
│  │  ┌────────────────────────────────────────────────┐  │  │
│  │  │  AppDbContext (Entity Framework)               │  │  │
│  │  │  - Persistência de dados                       │  │  │
│  │  └──────────────┬─────────────────────────────────┘  │  │
│  └─────────────────┼──────────────────────────────────────┘  │
│                    │                                          │
│                    ▼                                          │
│              SQLite Database                                  │
└───────────────────────────────────────────────────────────────┘
```

### 7.2. Protocolo de Comunicação

**Protocolo Utilizado**: **HTTP/HTTPS** seguindo padrão **REST (Representational State Transfer)**

**Justificativa da Escolha do Protocolo HTTP/REST**:
- **Padrão da Indústria**: REST é o padrão mais amplamente utilizado para APIs web
- **Stateless**: Cada requisição é independente, facilita escalabilidade
- **Cacheable**: Respostas podem ser cacheadas, melhora performance
- **Simples**: Fácil de entender e implementar
- **Suporte Universal**: Qualquer cliente HTTP pode consumir a API (browser, mobile, desktop)
- **JSON**: Formato leve e legível, suportado nativamente por JavaScript

**Formato de Dados**:
- **Request/Response**: JSON (application/json)
- **Métodos HTTP**: GET (leitura), POST (criação)
- **Status Codes**: 
  - 200 OK (sucesso)
  - 201 Created (criação bem-sucedida)
  - 400 Bad Request (validação falhou)
  - 404 Not Found (recurso não encontrado)
  - 500 Internal Server Error (erro do servidor)

**Exemplo de Comunicação**:

**Request (Front-End → Back-End)**:
```http
POST /api/surveys HTTP/1.1
Host: localhost:5023
Content-Type: application/json

{
  "title": "Pesquisa de Satisfação",
  "questions": [
    {
      "text": "Como você avalia nosso serviço?",
      "options": ["Excelente", "Bom", "Regular", "Ruim"]
    }
  ]
}
```

**Response (Back-End → Front-End)**:
```http
HTTP/1.1 201 Created
Content-Type: application/json

{
  "id": 1
}
```

### 7.3. Justificativa da Escolha do Componente Front-End (ASP.NET Core MVC)

**Componente Escolhido**: ASP.NET Core MVC

**Justificativa**:
- **Integração Nativa**: Mesma stack tecnológica do backend (.NET), reduz complexidade e facilita manutenção
- **SEO-Friendly**: Server-side rendering facilita indexação por motores de busca, importante para pesquisas públicas
- **Segurança Built-in**: Proteções contra XSS, CSRF integradas ao framework
- **Rapidez de Desenvolvimento**: Menos configuração comparado a SPAs (React, Angular), ideal para MVP
- **Razor Views**: Sintaxe intuitiva para templates HTML com C#, facilita desenvolvimento
- **Bootstrap Integrado**: Suporte nativo a frameworks CSS modernos, interface responsiva sem configuração adicional
- **Para Stakeholders**: 
  - **Desenvolvedores**: Stack unificada reduz curva de aprendizado
  - **Usuários**: Performance rápida (server-side rendering)
  - **Gestores**: Menor custo de desenvolvimento e manutenção

**Alternativas Consideradas**:
- **React/Angular (SPA)**: Rejeitada - requer mais configuração, pior SEO, mais complexo
- **Blazor**: Rejeitada - ainda em evolução, menos maduro que MVC
- **Razor Pages**: Considerada, mas MVC oferece mais flexibilidade para o escopo

### 7.4. Justificativa da Escolha do Componente Back-End (ASP.NET Core Web API)

**Componente Escolhido**: ASP.NET Core Web API

**Justificativa**:
- **Separação de Responsabilidades**: API separada permite múltiplos clientes (web, mobile, desktop)
- **RESTful Nativo**: Suporte completo a padrões REST, facilita integração
- **Performance**: Alta performance comparável a Node.js e Go
- **Swagger/OpenAPI**: Documentação automática da API, facilita testes e integração
- **Middleware Pipeline**: Flexibilidade para adicionar funcionalidades (CORS, autenticação, logging)
- **Para Stakeholders**:
  - **Desenvolvedores**: Documentação automática (Swagger), facilita desenvolvimento
  - **Arquiteto**: Separação permite evolução independente de front-end e back-end
  - **Gestores**: API pode ser consumida por múltiplos clientes, aumenta valor do produto

**Alternativas Consideradas**:
- **ASP.NET Core MVC (apenas)**: Rejeitada - limita consumo por outros clientes
- **gRPC**: Rejeitada - mais complexo, menos suporte universal que REST
- **SignalR**: Considerada para real-time, mas não necessário para o escopo atual

## 8. Testabilidade

### 8.1. Como os Componentes Podem Ser Testados?

**Camada de Domínio**:
- Testes unitários das entidades
- Validação de regras de negócio

**Camada de Dados (Entity Framework)**:
- Testes de integração com banco em memória (`UseInMemoryDatabase`)
- Validação de migrations
- Testes de relacionamentos (Include/ThenInclude)
- Testes de cascade delete
- **Diagrama de Testes**: Ver seção 5.3 acima

**Camada de Aplicação**:
- Testes unitários dos serviços com mocks do DbContext
- Validação de lógica de negócio
- Testes de tratamento de exceções

**Camada de Apresentação (API)**:
- Testes de integração com `WebApplicationFactory` e `TestServer`
- Validação de endpoints HTTP (GET, POST)
- Testes de validação de ModelState
- Testes de códigos de status HTTP (200, 201, 400, 404, 500)
- Testes de serialização/deserialização JSON

**Camada de Apresentação (Web MVC)**:
- Testes de integração de controllers usando `WebApplicationFactory`
- Testes de renderização de views
- Testes de consumo da API através do `SurveyApiService` (mock do HttpClient)
- Testes de tratamento de erros de rede

### 8.2. Diagrama de Testes do Componente Web (ASP.NET Core MVC)

```
┌─────────────────────────────────────────────────────────┐
│         Testes do Componente Web (MVC)                  │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  1. Teste de Controller                                 │
│     ┌──────────────┐                                    │
│     │  Test Method │                                    │
│     └──────┬───────┘                                    │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ WebApplication   │                                │
│     │ Factory          │ ◄─── Cria host de teste        │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ HttpClient       │                                │
│     │ GET /Surveys/1   │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Assert          │                                │
│     │ - Status 200    │                                │
│     │ - HTML contém   │                                │
│     │   dados da survey│                                │
│     └──────────────────┘                                │
│                                                         │
│  2. Teste de Integração com API                         │
│     ┌──────────────┐                                    │
│     │  Test Method │                                    │
│     └──────┬───────┘                                    │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Mock HttpClient │ ◄─── Isola teste da API real   │
│     │ ou TestServer   │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ SurveyApiService│                                │
│     │ .GetSurveyAsync()│                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Assert          │                                │
│     │ - Dados corretos│                                │
│     │ - Tratamento de │                                │
│     │   erros HTTP    │                                │
│     └──────────────────┘                                │
│                                                         │
│  3. Teste de Renderização de View                       │
│     ┌──────────────┐                                    │
│     │  Test Method │                                    │
│     └──────┬───────┘                                    │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ ViewContext     │                                │
│     │ ViewData        │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Render View     │                                │
│     └──────┬───────────┘                                │
│            │                                            │
│            ▼                                            │
│     ┌──────────────────┐                                │
│     │ Assert          │                                │
│     │ - HTML gerado   │                                │
│     │ - Dados exibidos│                                │
│     └──────────────────┘                                │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

Veja [TESTES.md](./TESTES.md) para detalhes da estratégia de testes.

## 9. Escalabilidade e Evolução

### 8.1. Como a Arquitetura Suporta Crescimento?

- **Adição de Novos Endpoints**: Basta adicionar novos controllers na API
- **Novos Tipos de Cliente**: API REST pode ser consumida por qualquer cliente
- **Mudança de Banco**: Entity Framework permite trocar provedor facilmente
- **Novas Funcionalidades**: Arquitetura em camadas facilita adicionar features sem impactar outras partes

### 8.2. Possíveis Melhorias Futuras

- Adicionar camada de cache (Redis)
- Implementar autenticação/autorização
- Adicionar filas para processamento assíncrono
- Implementar versionamento de API
- Adicionar suporte a múltiplos bancos de dados

## 10. Segurança

### 9.1. Medidas Implementadas

- Validação de entrada (ModelState)
- Proteção contra SQL Injection (EF Core usa parameterized queries)
- CORS configurado adequadamente
- Tratamento de erros sem expor detalhes internos

### 9.2. Recomendações Futuras

- Implementar autenticação JWT
- Adicionar rate limiting
- Implementar HTTPS obrigatório em produção
- Adicionar validação de CSRF tokens

## 11. Conclusão

A arquitetura escolhida oferece:

✅ **Separação de Responsabilidades**: Cada camada tem propósito claro
✅ **Testabilidade**: Componentes podem ser testados isoladamente
✅ **Manutenibilidade**: Código organizado facilita manutenção
✅ **Escalabilidade**: Arquitetura suporta crescimento futuro
✅ **Padrões da Indústria**: Usa práticas amplamente aceitas

Esta arquitetura atende aos requisitos do projeto e permite evolução futura sem grandes refatorações.

