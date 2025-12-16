# PublicSurvey - Sistema de Pesquisas Públicas

## 📋 Sobre o Projeto

PublicSurvey é uma aplicação web desenvolvida em .NET 8.0 para criação e gerenciamento de pesquisas públicas. O sistema permite criar pesquisas com múltiplas questões e opções, coletar respostas dos usuários e visualizar resumos estatísticos das respostas.

## 🏗️ Arquitetura

O projeto segue uma **arquitetura em camadas** (Layered Architecture), separando responsabilidades em diferentes projetos:

```
PublicSurvey.sln
├── PublicSurvey.Domain/      # Camada de Domínio (Entidades)
├── PublicSurvey.Data/         # Camada de Acesso a Dados (Entity Framework)
├── PublicSurvey.Application/  # Camada de Aplicação (Serviços e DTOs)
├── PublicSurvey.Api/         # Camada de Apresentação - API REST
└── PublicSurvey.Web/          # Camada de Apresentação - Frontend MVC
```

### Justificativa da Arquitetura em Camadas

A arquitetura em camadas foi escolhida porque:

1. **Separação de Responsabilidades**: Cada camada tem uma responsabilidade bem definida, facilitando manutenção e evolução
2. **Testabilidade**: Permite testar cada camada isoladamente
3. **Reutilização**: Componentes podem ser reutilizados em diferentes contextos
4. **Escalabilidade**: Facilita adicionar novas funcionalidades sem impactar outras camadas
5. **Padrão da Indústria**: Arquitetura amplamente conhecida e utilizada em projetos .NET

## 🛠️ Tecnologias Utilizadas

### Backend

- **.NET 8.0**: Framework escolhido por ser a versão mais recente e estável, com melhorias de performance e recursos modernos
- **ASP.NET Core Web API**: Para criação de APIs RESTful, oferecendo alta performance e suporte nativo a JSON
- **Entity Framework Core 8.0**: ORM escolhido para simplificar acesso a dados e gerenciar migrations
- **SQLite**: Banco de dados escolhido para desenvolvimento e prototipagem, por ser leve e não requerer servidor separado

### Frontend

- **ASP.NET Core MVC**: Framework server-side para renderização de views, escolhido por integração nativa com .NET e facilidade de desenvolvimento
- **Bootstrap 5**: Framework CSS para interface responsiva
- **jQuery**: Biblioteca JavaScript para manipulação do DOM e requisições AJAX

### Justificativa das Escolhas Tecnológicas

As escolhas tecnológicas foram feitas considerando os diferentes stakeholders do projeto: desenvolvedores, usuários finais, equipe de manutenção e gestores de projeto.

#### Por que .NET 8.0?

**Para Desenvolvedores**:
- **Linguagem C#**: Sintaxe moderna, type-safe, com excelente suporte a IntelliSense
- **Ecosistema Maduro**: Grande quantidade de bibliotecas NuGet disponíveis
- **Ferramentas**: Visual Studio, VS Code, Rider oferecem excelente experiência de desenvolvimento
- **Documentação**: Documentação extensa e comunidade ativa

**Para Gestores de Projeto**:
- **Suporte de Longo Prazo (LTS)**: Versão LTS com suporte até 2026, reduz riscos de obsolescência
- **Custo**: Open-source, sem custos de licenciamento
- **Time-to-Market**: Stack conhecida acelera desenvolvimento
- **Multiplataforma**: Funciona em Windows, Linux e macOS, flexibilidade de infraestrutura

**Para Usuários Finais**:
- **Performance**: Melhorias significativas de performance em relação a versões anteriores
- **Confiabilidade**: Stack Microsoft com histórico de estabilidade e segurança

**Para Equipe de Manutenção**:
- **Padrões da Indústria**: Stack amplamente utilizada, facilita contratação de desenvolvedores
- **Atualizações Regulares**: Microsoft fornece atualizações de segurança regulares

#### Por que ASP.NET Core Web API?

**Para Desenvolvedores**:
- **RESTful Nativo**: Suporte completo a padrões REST, facilita desenvolvimento de APIs
- **Swagger/OpenAPI**: Documentação automática da API, facilita testes e integração
- **Middleware Pipeline**: Flexibilidade para adicionar funcionalidades (CORS, autenticação, logging) de forma modular
- **Performance**: Alta performance comparável a Node.js e Go

**Para Arquitetos**:
- **Separação de Responsabilidades**: API separada permite múltiplos clientes (web, mobile, desktop)
- **Escalabilidade**: API pode ser escalada independentemente do front-end
- **Integração**: Facilita integração com outros sistemas através de REST

**Para Gestores de Projeto**:
- **Reutilização**: API pode ser consumida por múltiplos clientes, aumenta valor do produto
- **Documentação Automática**: Swagger reduz necessidade de documentação manual

**Para Usuários Finais**:
- **Performance**: API otimizada para alta performance
- **Confiabilidade**: Framework maduro e estável

#### Por que Entity Framework Core?

**Para Desenvolvedores**:
- **Produtividade**: Reduz código boilerplate em ~70%, acelera desenvolvimento
- **LINQ**: Consultas type-safe com IntelliSense, reduz erros em tempo de compilação
- **Code First**: Desenvolvimento orientado a código, não banco de dados
- **Migrations**: Sistema robusto de versionamento do banco de dados

**Para Equipe de Manutenção**:
- **Migrations**: Facilita evolução do esquema do banco sem perder dados
- **Proteção SQL Injection**: Usa parameterized queries automaticamente
- **Multiplataforma**: Suporta SQLite (dev), SQL Server, PostgreSQL, MySQL, etc.

**Para Gestores de Projeto**:
- **Redução de Custo**: Menos tempo de desenvolvimento = menor custo
- **Flexibilidade**: Pode migrar entre diferentes bancos de dados facilmente

**Para Arquitetos**:
- **Abstração**: Abstrai detalhes de SQL, facilita manutenção
- **Relacionamentos**: Gerencia relacionamentos complexos automaticamente

#### Por que SQLite?

**Para Desenvolvedores**:
- **Simplicidade**: Não requer instalação de servidor de banco de dados
- **Zero Configuração**: Funciona out-of-the-box
- **Portabilidade**: Arquivo único facilita versionamento e backup

**Para Gestores de Projeto**:
- **Custo Zero**: Não requer licenciamento ou servidor dedicado
- **Adequado para MVP**: Perfeito para desenvolvimento e prototipagem
- **Fácil Migração**: Entity Framework permite migrar para SQL Server/PostgreSQL facilmente quando necessário

**Para Equipe de Manutenção**:
- **Simplicidade**: Menos componentes para gerenciar
- **Backup Fácil**: Arquivo único facilita backup e restore

#### Por que ASP.NET Core MVC para Frontend?

**Para Desenvolvedores**:
- **Integração Nativa**: Mesma stack tecnológica do backend, reduz curva de aprendizado
- **Razor Views**: Sintaxe intuitiva para templates HTML com C#
- **Rapidez de Desenvolvimento**: Menos configuração comparado a SPAs (React, Angular)
- **Bootstrap Integrado**: Suporte nativo a frameworks CSS modernos

**Para Usuários Finais**:
- **Performance**: Server-side rendering oferece performance rápida na primeira carga
- **SEO-Friendly**: Server-side rendering facilita indexação por motores de busca
- **Interface Responsiva**: Bootstrap garante interface moderna e acessível

**Para Gestores de Projeto**:
- **Menor Custo**: Menos complexidade = menor tempo de desenvolvimento
- **Time-to-Market**: Desenvolvimento mais rápido que SPAs

**Para Equipe de Manutenção**:
- **Stack Unificada**: Mesma linguagem (C#) em front-end e back-end
- **Segurança Built-in**: Proteções contra XSS, CSRF integradas ao framework

## 📡 Protocolo de Comunicação

O sistema utiliza **HTTP/HTTPS** como protocolo de comunicação entre frontend e backend, seguindo o padrão **REST (Representational State Transfer)**.

### Endpoints da API

A API REST está disponível em `http://localhost:5023/api` e oferece os seguintes endpoints:

- `POST /api/surveys` - Criar nova pesquisa
- `GET /api/surveys/{id}` - Obter pesquisa por ID
- `POST /api/surveys/{id}/answers` - Submeter respostas de uma pesquisa
- `GET /api/surveys/{id}/summary` - Obter resumo estatístico das respostas

### Formato de Dados

- **Request/Response**: JSON (application/json)
- **Métodos HTTP**: GET, POST
- **Status Codes**: 200 (OK), 201 (Created), 400 (Bad Request), 404 (Not Found), 500 (Internal Server Error)

### CORS

O CORS (Cross-Origin Resource Sharing) está configurado para permitir comunicação entre o frontend (porta 5000/5001) e a API (porta 5023).

## 🧪 Testes

O projeto inclui testes automatizados para garantir qualidade e funcionamento correto:

- **Testes Unitários**: Testam lógica de negócio isoladamente
- **Testes de Integração**: Testam integração entre camadas
- **Testes de API**: Testam endpoints HTTP

Veja mais detalhes em [TESTES.md](./TESTES.md)

## 🚀 Como Executar

### Pré-requisitos

- .NET 8.0 SDK
- Visual Studio 2022 ou VS Code

### Executando a API

```bash
cd PublicSurvey.Api
dotnet run
```

A API estará disponível em `http://localhost:5023`
Swagger UI disponível em `http://localhost:5023/swagger`

### Executando o Frontend

```bash
cd PublicSurvey.Web
dotnet run
```

O frontend estará disponível em `http://localhost:5000` ou `https://localhost:5001`

## 📚 Documentação Adicional

- [ARQUITETURA.md](./ARQUITETURA.md) - Documentação detalhada da arquitetura
- [TESTES.md](./TESTES.md) - Estratégia e documentação de testes

## 👥 Stakeholders e Benefícios das Escolhas Tecnológicas

### Para Desenvolvedores

**Benefícios Técnicos**:
- **C# e .NET**: Linguagem e framework maduros com excelente tooling (IntelliSense, debugging) e suporte da comunidade
- **Arquitetura em Camadas**: Facilita onboarding de novos desenvolvedores, código organizado e fácil de entender
- **Entity Framework**: Reduz tempo de desenvolvimento com acesso a dados, menos código SQL manual
- **ASP.NET Core MVC**: Mesma stack do backend, reduz necessidade de aprender múltiplas tecnologias
- **Swagger**: Documentação automática da API, facilita testes e integração

**Justificativa da Linguagem C#**:
- **Type-Safe**: Reduz erros em tempo de compilação
- **Moderno**: Suporta recursos modernos (async/await, LINQ, pattern matching)
- **IntelliSense**: Excelente suporte a autocomplete e refatoração
- **Comunidade**: Grande comunidade e recursos de aprendizado disponíveis

### Para Usuários Finais

**Benefícios de Experiência**:
- **Performance**: Aplicação rápida e responsiva, server-side rendering oferece carregamento inicial rápido
- **Interface Moderna**: Bootstrap garante interface moderna, responsiva e acessível
- **Confiabilidade**: Stack Microsoft com histórico de estabilidade e segurança
- **SEO**: Server-side rendering facilita indexação por motores de busca, importante para pesquisas públicas

### Para Equipe de Manutenção

**Benefícios Operacionais**:
- **Código Organizado**: Arquitetura clara facilita manutenção e localização de bugs
- **Testes Automatizados**: Reduzem regressões em mudanças futuras, aumentam confiança em refatorações
- **Documentação**: Código e arquitetura bem documentados, facilita onboarding
- **Stack Unificada**: Mesma linguagem (C#) em todas as camadas, reduz complexidade
- **Migrations**: Entity Framework facilita evolução do banco de dados sem perder dados

### Para Gestores de Projeto

**Benefícios de Negócio**:
- **Time-to-Market**: Stack conhecida acelera desenvolvimento, reduz tempo de entrega
- **Custo**: Tecnologias open-source reduzem custos de licenciamento
- **Escalabilidade**: Arquitetura permite crescimento futuro sem grandes refatorações
- **Reutilização**: API pode ser consumida por múltiplos clientes (web, mobile), aumenta valor do produto
- **Risco Reduzido**: Stack Microsoft com suporte de longo prazo (LTS), reduz riscos de obsolescência
- **Facilidade de Contratação**: Stack amplamente utilizada, facilita encontrar desenvolvedores qualificados

## 📝 Licença

Este projeto é um trabalho acadêmico.

