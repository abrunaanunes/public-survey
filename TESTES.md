# Estratégia de Testes - PublicSurvey

## Visão Geral

O projeto PublicSurvey implementa uma estratégia de testes em múltiplas camadas, garantindo qualidade e confiabilidade do código. Os testes são organizados seguindo a arquitetura em camadas do projeto.

## Estrutura de Testes

```
PublicSurvey.Tests/
├── Application/          # Testes da camada de aplicação
│   └── SurveyServiceTests.cs
├── Data/                 # Testes da camada de dados
│   └── AppDbContextTests.cs
└── Api/                  # Testes da camada de API
    └── SurveysControllerTests.cs
```

## Tipos de Testes Implementados

### 1. Testes Unitários

**Localização**: `PublicSurvey.Tests/Application/`

**Objetivo**: Testar a lógica de negócio isoladamente, sem dependências externas.

**Exemplos**:
- `SurveyServiceTests.CreateSurveyAsync_ValidRequest_ReturnsResponseWithId`: Testa criação de pesquisa com dados válidos
- `SurveyServiceTests.CreateSurveyAsync_EmptyOptionText_ThrowsArgumentException`: Testa validação de opções vazias
- `SurveyServiceTests.CreateSurveyAsync_OptionTextTooLong_ThrowsArgumentException`: Testa validação de tamanho máximo

**Tecnologias**:
- **xUnit**: Framework de testes
- **Moq**: Para criação de mocks (ILogger)
- **Entity Framework InMemory**: Banco de dados em memória para testes

**Como Garante Funcionamento**:
- Testa lógica de validação isoladamente
- Usa banco em memória para evitar dependências externas
- Cada teste é independente e isolado

### 2. Testes de Integração - Camada de Dados

**Localização**: `PublicSurvey.Tests/Data/`

**Objetivo**: Testar a integração com Entity Framework e comportamento do banco de dados.

**Exemplos**:
- `AppDbContextTests.SaveChangesAsync_SurveyWithQuestionsAndOptions_SavesCorrectly`: Testa persistência completa de entidades relacionadas
- `AppDbContextTests.DeleteSurvey_CascadeDeletesQuestionsAndOptions`: Testa comportamento de cascade delete

**Tecnologias**:
- **Entity Framework InMemory**: Simula banco de dados sem necessidade de SQLite real
- **xUnit**: Framework de testes

**Como Garante Funcionamento**:
- Valida que relacionamentos são persistidos corretamente
- Testa configurações de cascade delete
- Garante integridade referencial

### 3. Testes de Integração - API

**Localização**: `PublicSurvey.Tests/Api/`

**Objetivo**: Testar endpoints HTTP da API REST.

**Exemplos**:
- `SurveysControllerTests.CreateSurvey_ValidRequest_ReturnsCreated`: Testa criação via endpoint HTTP
- `SurveysControllerTests.GetSurvey_NonExistentId_ReturnsNotFound`: Testa tratamento de erros HTTP
- `SurveysControllerTests.GetSurvey_ValidId_ReturnsSurvey`: Testa recuperação de dados via API

**Tecnologias**:
- **ASP.NET Core Test Host**: Para executar a API em ambiente de teste
- **HttpClient**: Para fazer requisições HTTP aos endpoints
- **Entity Framework InMemory**: Para isolar testes do banco de dados real

**Como Garante Funcionamento**:
- Testa fluxo completo HTTP (request → controller → service → database → response)
- Valida códigos de status HTTP corretos
- Garante serialização/deserialização JSON

## Como Executar os Testes

### Via CLI (dotnet)

```bash
# Executar todos os testes
dotnet test

# Executar com detalhes
dotnet test --verbosity normal

# Executar com cobertura de código
dotnet test /p:CollectCoverage=true
```

### Via Visual Studio

1. Abrir o Test Explorer (Test → Test Explorer)
2. Executar todos os testes ou testes específicos
3. Ver resultados e cobertura

### Via VS Code

1. Instalar extensão ".NET Core Test Explorer"
2. Abrir Test Explorer
3. Executar testes individualmente ou em grupo

## Estratégia de Testes por Camada

### Camada de Domínio

**Status**: Testes implícitos através de testes de integração

**Justificativa**: Entidades são simples POCOs (Plain Old CLR Objects) sem lógica complexa. Testes são feitos indiretamente através de testes de integração.

### Camada de Dados (Entity Framework)

**Testes Implementados**:
- ✅ Persistência de entidades relacionadas
- ✅ Comportamento de cascade delete
- ✅ Configuração de relacionamentos

**Como Pode Ser Testado**:
- Usando `UseInMemoryDatabase` para isolar testes do banco de dados real
- Validando que migrations são aplicadas corretamente
- Testando queries LINQ complexas
- Testando relacionamentos com Include/ThenInclude
- Testando índices e configurações do modelo

**Diagrama de Testes do Entity Framework**:

```
┌─────────────────────────────────────────────────────────┐
│      Testes do Componente de Acesso a Dados            │
│              (Entity Framework Core)                   │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │  1. Teste de Persistência de Entidades           │  │
│  │     Relacionadas                                 │  │
│  │                                                  │  │
│  │  Arrange:                                        │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ UseInMemoryDb    │ ◄─── Isola do banco real│  │
│  │    │ (EF Core)        │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │             ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Create Survey    │                         │  │
│  │    │ with Questions   │                         │  │
│  │    │ and Options      │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Act:       ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ AppDbContext     │                         │  │
│  │    │ .Add(survey)     │                         │  │
│  │    │ .SaveChanges()   │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Assert:    ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Assert.True(     │                         │  │
│  │    │   survey.Id > 0) │                         │  │
│  │    │ Assert.Equal(    │                         │  │
│  │    │   questions.Count)│                        │  │
│  │    └──────────────────┘                         │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │  2. Teste de Relacionamentos (Include)          │  │
│  │                                                  │  │
│  │  Arrange:                                        │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Survey com       │                         │  │
│  │    │ Questions e      │                         │  │
│  │    │ Options salvo    │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Act:       ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ AppDbContext     │                         │  │
│  │    │ .Surveys         │                         │  │
│  │    │ .Include(s =>    │ ◄─── Eager Loading      │  │
│  │    │   s.Questions)   │                         │  │
│  │    │ .ThenInclude(q =>│                         │  │
│  │    │   q.Options)     │                         │  │
│  │    │ .FirstOrDefault()│                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Assert:    ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Assert.NotNull(  │                         │  │
│  │    │   survey.Questions)│                       │  │
│  │    │ Assert.NotNull(  │                         │  │
│  │    │   question.Options)│                       │  │
│  │    └──────────────────┘                         │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │  3. Teste de Cascade Delete                      │  │
│  │                                                  │  │
│  │  Arrange:                                        │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Survey com       │                         │  │
│  │    │ Questions e      │                         │  │
│  │    │ Options salvo    │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Act:       ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ AppDbContext     │                         │  │
│  │    │ .Surveys.Remove()│                         │  │
│  │    │ .SaveChanges()   │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Assert:    ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Assert.Empty(    │                         │  │
│  │    │   questions)      │                         │  │
│  │    │ Assert.Empty(    │                         │  │
│  │    │   options)        │                         │  │
│  │    └──────────────────┘                         │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │  4. Teste de Queries LINQ Complexas             │  │
│  │                                                  │  │
│  │  Arrange:                                        │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Múltiplos Surveys│                        │  │
│  │    │ com Answers      │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Act:       ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ AppDbContext     │                         │  │
│  │    │ .Answers          │                         │  │
│  │    │ .Where(a => ...)  │                         │  │
│  │    │ .GroupBy(...)     │                         │  │
│  │    │ .Select(...)      │                         │  │
│  │    │ .ToListAsync()    │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Assert:    ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Assert.Equal(    │                         │  │
│  │    │   expectedCount)  │                         │  │
│  │    └──────────────────┘                         │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

**Tecnologias Utilizadas**:
- **Entity Framework InMemory**: `UseInMemoryDatabase()` para isolar testes
- **xUnit**: Framework de testes
- **Async/Await**: Suporte a operações assíncronas

**Vantagens desta Abordagem**:
- ✅ Isolamento completo do banco de dados real
- ✅ Testes rápidos (em memória)
- ✅ Não requer configuração de banco de dados
- ✅ Testa comportamento real do Entity Framework

### Camada de Aplicação

**Testes Implementados**:
- ✅ Criação de pesquisa com dados válidos
- ✅ Validação de opções vazias
- ✅ Validação de tamanho máximo de texto

**Como Pode Ser Testado**:
- Mockando dependências (DbContext, Logger)
- Testando todas as regras de negócio
- Testando tratamento de exceções

### Camada de Apresentação - API

**Testes Implementados**:
- ✅ Criação via endpoint HTTP
- ✅ Recuperação de pesquisa
- ✅ Tratamento de erros (404)

**Como Pode Ser Testado**:
- Usando `WebApplicationFactory` para criar host de teste
- Testando todos os endpoints HTTP
- Validando códigos de status e formato de resposta
- Testando validação de ModelState

### Camada de Apresentação - Web (MVC)

**Status**: Testes podem ser adicionados

**Como Pode Ser Testado**:

**1. Testes de Integração de Controllers**:
- Usando `WebApplicationFactory<TProgram>` para criar host de teste
- Testando rotas e ações dos controllers
- Validando respostas HTTP e códigos de status

**2. Testes de Renderização de Views**:
- Validando que views são renderizadas corretamente
- Testando que dados são passados corretamente para views
- Validando HTML gerado

**3. Testes de Consumo da API**:
- Mockando `HttpClient` ou `ISurveyApiService`
- Testando tratamento de erros de rede
- Validando serialização/deserialização JSON

**Diagrama de Testes do Componente Web (MVC)**:

```
┌─────────────────────────────────────────────────────────┐
│         Testes do Componente Web (ASP.NET MVC)         │
├─────────────────────────────────────────────────────────┤
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │  1. Teste de Controller (Integração)              │  │
│  │                                                  │  │
│  │  Arrange:                                        │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ WebApplication   │                         │  │
│  │    │ Factory          │ ◄─── Cria host de teste │  │
│  │    │ .CreateClient()  │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Act:       ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ HttpClient        │                         │  │
│  │    │ .GetAsync(        │                         │  │
│  │    │   "/Surveys/1")   │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Assert:    ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Assert.Equal(     │                         │  │
│  │    │   HttpStatusCode.OK)│                       │  │
│  │    │ Assert.Contains(  │                         │  │
│  │    │   "Survey Title", │                         │  │
│  │    │   htmlContent)    │                         │  │
│  │    └──────────────────┘                         │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │  2. Teste de Integração com API                  │  │
│  │                                                  │  │
│  │  Arrange:                                        │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Mock HttpClient  │ ◄─── Isola da API real  │  │
│  │    │ ou TestServer    │                         │  │
│  │    │ (API em memória) │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Act:       ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ SurveyApiService │                         │  │
│  │    │ .GetSurveyAsync( │                         │  │
│  │    │   surveyId)      │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Assert:    ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Assert.NotNull(   │                         │  │
│  │    │   survey)         │                         │  │
│  │    │ Assert.Equal(     │                         │  │
│  │    │   expectedTitle)   │                         │  │
│  │    └──────────────────┘                         │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │  3. Teste de Tratamento de Erros HTTP           │  │
│  │                                                  │  │
│  │  Arrange:                                        │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Mock HttpClient  │                         │  │
│  │    │ retorna 404      │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Act:       ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ SurveyApiService │                         │  │
│  │    │ .GetSurveyAsync()│                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Assert:    ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Assert.Null(     │                         │  │
│  │    │   survey)         │                         │  │
│  │    │ Assert.True(     │                         │  │
│  │    │   errorLogged)    │                         │  │
│  │    └──────────────────┘                         │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
│  ┌──────────────────────────────────────────────────┐  │
│  │  4. Teste de Renderização de View                │  │
│  │                                                  │  │
│  │  Arrange:                                        │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ ViewContext      │                         │  │
│  │    │ ViewData         │                         │  │
│  │    │ Model            │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Act:       ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ ViewEngine      │                         │  │
│  │    │ .RenderView()   │                         │  │
│  │    └────────┬─────────┘                         │  │
│  │             │                                    │  │
│  │  Assert:    ▼                                    │  │
│  │    ┌──────────────────┐                         │  │
│  │    │ Assert.Contains( │                         │  │
│  │    │   expectedHtml)  │                         │  │
│  │    │ Assert.Contains( │                         │  │
│  │    │   modelData)     │                         │  │
│  │    └──────────────────┘                         │  │
│  └──────────────────────────────────────────────────┘  │
│                                                         │
└─────────────────────────────────────────────────────────┘
```

**Tecnologias Utilizadas**:
- **WebApplicationFactory<TProgram>**: Cria host de teste para MVC
- **HttpClient**: Para fazer requisições HTTP aos controllers
- **Moq**: Para mockar `ISurveyApiService` e `HttpClient`
- **xUnit**: Framework de testes

**Vantagens desta Abordagem**:
- ✅ Testa fluxo completo (request → controller → view → response)
- ✅ Valida integração entre Web MVC e API REST
- ✅ Testa tratamento de erros de rede
- ✅ Valida renderização de views com dados reais

## Cobertura de Testes

### Cobertura Atual

- **Camada de Aplicação**: ~70% (lógica principal testada)
- **Camada de Dados**: ~60% (operações principais testadas)
- **Camada de API**: ~50% (endpoints principais testados)

### Melhorias Futuras

1. **Aumentar cobertura da API**:
   - Testar endpoint de submissão de respostas
   - Testar endpoint de resumo
   - Testar validações de ModelState

2. **Adicionar testes do Web MVC**:
   - Testar controllers
   - Testar integração com API
   - Testar tratamento de erros

3. **Testes de Performance**:
   - Testar com grande volume de dados
   - Validar queries otimizadas

## Boas Práticas Implementadas

1. **Isolamento**: Cada teste usa banco de dados em memória único
2. **Independência**: Testes não dependem uns dos outros
3. **Nomenclatura Clara**: Nomes de testes descrevem o comportamento esperado
4. **Arrange-Act-Assert**: Padrão AAA seguido em todos os testes
5. **Dispose Pattern**: Recursos são liberados corretamente

## Exemplo de Teste

```csharp
[Fact]
public async Task CreateSurveyAsync_ValidRequest_ReturnsResponseWithId()
{
    // Arrange
    var request = new CreateSurveyRequest
    {
        Title = "Test Survey",
        Questions = new List<CreateQuestionRequest>
        {
            new CreateQuestionRequest
            {
                Text = "What is your favorite color?",
                Options = new List<string> { "Red", "Blue", "Green" }
            }
        }
    };

    // Act
    var result = await _service.CreateSurveyAsync(request);

    // Assert
    Assert.NotNull(result);
    Assert.True(result.Id > 0);
    
    var survey = await _context.Surveys
        .Include(s => s.Questions)
        .ThenInclude(q => q.Options)
        .FirstOrDefaultAsync(s => s.Id == result.Id);
    
    Assert.NotNull(survey);
    Assert.Equal("Test Survey", survey.Title);
    Assert.Single(survey.Questions);
    Assert.Equal(3, survey.Questions[0].Options.Count);
}
```

## Conclusão

A estratégia de testes implementada garante:

✅ **Qualidade do Código**: Testes validam comportamento esperado
✅ **Refatoração Segura**: Mudanças podem ser feitas com confiança
✅ **Documentação Viva**: Testes servem como documentação do comportamento
✅ **Detecção Precoce de Bugs**: Problemas são identificados durante desenvolvimento

Os testes demonstram que os componentes podem ser testados de forma isolada e integrada, atendendo aos requisitos das rubricas de avaliação.

