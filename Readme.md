# GloboClima

## Visão Geral

A solução GloboClima é composta por três projetos principais, organizados em uma arquitetura de microsserviços, todos desenvolvidos em .NET 8 e integrados na AWS:

- **GloboClimaLambda.FavoriteManager**: Serviço responsável pelo gerenciamento de favoritos (cidades e países), autenticação de usuários e persistência no DynamoDB.
- **GloboClimaLambda.PublicDataApi**: Serviço dedicado ao consumo de APIs públicas (OpenWeatherMap e REST Countries), expondo endpoints RESTful para consulta de clima e informações de países.
- **GloboClima.Blazor**: Frontend responsivo desenvolvido em Blazor WebAssembly, que consome os dois serviços backend para exibir dados e permitir o gerenciamento de favoritos.

#  Arquitetura da Solução
![Diagrama da Arquitetura](diagram.png)
---

## Integração e Comunicação entre Projetos

- **Microsserviços Independentes**:  
  Cada backend (FavoriteManager e PublicDataApi) é implementado e hospedado como um serviço independente (Lambda), seguindo o padrão de microsserviços. Isso permite escalabilidade, deploys independentes e isolamento de responsabilidades.
- **Comunicação via HTTP/REST**:  
  O frontend Blazor consome ambos os serviços via HTTP, utilizando endpoints RESTful documentados com Swagger. Não há acoplamento direto entre os serviços backend: cada um expõe sua API e pode ser evoluído de forma independente.
- **Autenticação e Segurança**:  
  O serviço de favoritos implementa autenticação JWT, exigindo token válido para operações protegidas. O frontend armazena e envia o JWT nas requisições.
- **Consumo de Dados Dinâmicos**:  
  O GloboClimaLambda.PublicDataApi atua como um gateway para dados dinâmicos de clima e países, encapsulando lógica de cache, tratamento de erros e integração com APIs externas.

---

## Estrutura de Camadas

### GloboClimaLambda.FavoriteManager (.NET 8)
- **Estrutura em camadas:** API, Application, Domain, Infrastructure.
- **API RESTful para Favoritos:**
  - Criar favorito: `POST /favorites`
  - Buscar favorito por ID: `GET /favorites/{userId}/{favoriteType}/{favoriteId}`
  - Listar favoritos de um usuário (com filtro opcional por tipo): `GET /favorites/user/{userId}?favoriteType=Clima`
  - Deletar favorito: `DELETE /favorites/{userId}/{favoriteType}/{favoriteId}`
- **Validação e padrões:**
  - DTOs de request com método `Validate()`
  - Commands/Queries intermediando dados e lógica
  - Notification Pattern para validação
  - Result Pattern para padronizar respostas da API
- **Persistência:**
  - Integração com DynamoDB para salvar, buscar e deletar favoritos
  - Repositório génerico com métodos SaveAsync , GetAsync e DeleteAsync.
- **Injeção de dependência:** Handlers e repositórios registrados no DI
- **Swagger:** Documentação automática da API configurada
- **Async/Await:** Todos os acessos a dados e handlers usam async/await corretamente
- **Autenticação JWT:** Implementada e endpoints sensíveis protegidos
- **CORS:** Configurado para integração frontend-backend
- **Configuração via Options Pattern:** Uso de `IOptions<T>` para chaves de API e configurações externas
- **Cache em memória:** Implementado com `IMemoryCache` para otimizar chamadas a APIs públicas
- **Logging estruturado:** Uso de `ILogger` para rastreabilidade e integração com CloudWatch
- **Organização do DI:** Métodos de extensão em `ApplicationConfig.cs` para serviços, handlers, repositórios, Swagger, CORS, JWT, etc.

### GloboClimaLambda.PublicDataApi (.NET 8)
- **Consumo de APIs Públicas:**
  - OpenWeatherMap API (clima)
  - REST Countries API (dados de países)
- **Endpoints RESTful** para consulta de clima e países
- **Cache e tratamento de erros** implementados
- **Swagger** para documentação automática

### GloboClima.Blazor (Blazor WebAssembly)
- **Consumo dos endpoints REST** dos dois serviços Lambda
- **Autenticação JWT**: Login, registro, armazenamento e envio do token
- **Telas:** Cadastro, login, consulta de clima, consulta de país, favoritos
- **Feedback ao usuário:** MudBlazor (snackbar, alertas, etc)
- **Responsividade:** Garantida com MudBlazor
- **Handler de autorização:** JWT enviado automaticamente nas requisições protegidas

---

## Padrões Utilizados

- **Clean Architecture:** Separação clara entre camadas.
- **UseCaseHandler Pattern:** Handlers para cada operação.
- **Validation Pattern:** Métodos `Validate()` em DTOs e Commands.
- **Notification Pattern:** Validação centralizada.
- **Result Pattern:** Padronização das respostas da API.
- **Dependency Injection:** Todas as dependências injetadas via construtor.
- **Options Pattern:** Configuração de chaves de API e endpoints externos.
- **Cache em memória:** `IMemoryCache` para otimizar chamadas a APIs públicas.
- **Logging estruturado:** `ILogger` para rastreabilidade e integração com CloudWatch.
- **Swagger/OpenAPI:** Documentação automática e detalhada das APIs.
- **CORS:** Configuração centralizada.
- **Métodos de extensão para DI:** Toda configuração centralizada em `DependencyInjection.cs`.

---

## Fluxo de Dados

1. **Requisição chega na API** (ex: criar favorito).
2. **DTO de request** é validado e mapeado para um Command/Query.
3. **Handler** recebe o Command/Query, aplica regras de validação  e interage com o repositório.
4. **Repositório** executa operações no DynamoDB.
5. **Handler retorna o resultado** para a controller.
6. **Controller padroniza a resposta** usando o Result Pattern e retorna ao cliente.

---

## Testes

### Testes de Integração - GloboClimaLambda.FavoriteManager.IntegrationTests
- **Cobrem todos os endpoints de favoritos e autenticação**, incluindo cenários de criação, consulta, listagem e deleção.
- **Helpers reutilizáveis:** Métodos auxiliares para registro e autenticação centralizados em helpers estáticos.
- **Validação de status code e conteúdo:** Todos os testes validam status HTTP e dados retornados.
- **Isolamento:** Cada teste prepara seu próprio cenário, garantindo independência.

### Testes Unitários - GloboClimaLambda.FavoriteManager.Tests
- **Cobertura de casos de uso e lógica de negócio** (ex: UseCaseHandlerTests).
- **Validação de regras, comandos e queries.**
- **Execução rápida e independente de infraestrutura externa.**

---

## DevOps, Monitoramento e Segurança

- **Hospedagem:** AWS Lambda (serverless).
- **CI/CD:** AWS CodePipeline.
- **Infraestrutura como Código:** CloudFormation.
- **Monitoramento:** Integração com CloudWatch para logs.

---

## Benefícios da Arquitetura

- **Escalabilidade**: Cada serviço pode ser escalado conforme a demanda.
- **Desenvolvimento e Deploy Independentes**: Times podem evoluir cada serviço separadamente.
- **Resiliência**: Falhas em um serviço não afetam diretamente o outro.
- **Facilidade de manutenção**: Separação clara de responsabilidades e código desacoplado.

---
## Aplicação
## Consulta de Clima por Cidade
![alt text](consulta-clima.png)
## Consulta Demográfica de País
![alt text](consulta-pais.png)
## Meus Favoritos
![alt text](meus-favoritos.png)
## Autenticação
![alt text](login.png)
## Cadastro de Usuário
![alt text](cadastro.png)

## Resumo

A arquitetura GloboClima adota microsserviços, comunicação via HTTP/REST, autenticação JWT e integração com AWS, promovendo escalabilidade, segurança e facilidade de evolução para o sistema.
