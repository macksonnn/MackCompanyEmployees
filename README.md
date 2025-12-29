# Company Employees - Sistema de Gerenciamento de Funcionários

Sistema fullstack completo para gerenciamento de funcionários desenvolvido em .NET 8 e React.

## 🚀 Como Executar

### Backend (Docker Compose)

```bash
docker-compose up -d
```

A API estará disponível em:
- **API**: http://localhost:8080
- **Swagger**: http://localhost:8080/swagger

**Nota**: As migrations são aplicadas automaticamente quando a API inicia. O usuário inicial também é criado automaticamente.

### Frontend

```bash
cd frontend
npm install
npm run dev
```

O frontend estará disponível em:
- **Frontend**: http://localhost:5173

**Configuração**: Crie um arquivo `.env` na pasta `frontend` com:
```
VITE_API_URL=http://localhost:8080
```

## 🏗️ Estrutura do Projeto

### Backend

```
src/
├── Company.Employees.Api/              # Camada de apresentação
│   ├── Controllers/                    # AuthController, EmployeesController
│   ├── Middlewares/                    # ErrorHandlingMiddleware
│   └── Program.cs                      # Configuração e DI
│
├── Company.Employees.Application/      # Casos de uso e DTOs
│   ├── UseCases/                       # Login, Create, Update, Delete, Get
│   ├── DTOs/                           # Request/Response objects
│   └── Interfaces/                     # IEmployeeRepository, IPasswordHasher, IJwtTokenService
│
├── Company.Employees.Domain/           # Entidades e regras de negócio
│   ├── Entities/                       # Employee, Phone
│   ├── ValueObjects/                   # DocumentNumber, PhoneNumber
│   └── Enums/                          # RoleLevel
│
└── Company.Employees.Infrastructure/    # Implementações
    ├── Data/                           # ApplicationDbContext
    ├── Repositories/                   # EmployeeRepository
    └── Services/                       # PasswordHasher, JwtTokenService

tests/
└── Company.Employees.Tests/           # Testes unitários (xUnit)
```

### Frontend

```
frontend/src/
├── features/
│   ├── auth/                           # Login
│   └── employees/                      # List, Create, Edit
├── services/                           # HTTP client, API services
├── state/                              # Auth store (Zustand)
├── routes/                             # PrivateRoute
└── components/                         # ErrorBoundary
```

## 🗄️ Acesso ao Banco de Dados

### Credenciais

- **Servidor**: `localhost,1433` ou `127.0.0.1,1433`
- **Autenticação**: SQL Server Authentication
- **Usuário**: `sa`
- **Senha**: `YourStrong@Passw0rd`
- **Banco de dados**: `CompanyEmployees`

### Connection String

```
Server=localhost,1433;Database=CompanyEmployees;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;
```

### Como Conectar

#### SQL Server Management Studio (SSMS)
1. Abra o SSMS
2. **Server name**: `127.0.0.1,1433`
3. **Authentication**: SQL Server Authentication
4. **Login**: `sa`
5. **Password**: `YourStrong@Passw0rd`
6. Clique em **"Options >>"** → **"Connection Properties"** → **"Network protocol"**: Selecione **"TCP/IP"**
7. Clique em **"Connect"**

#### Azure Data Studio (Recomendado)
1. Baixe: https://aka.ms/azuredatastudio
2. **Server**: `127.0.0.1,1433`
3. **Authentication type**: SQL Login
4. **User name**: `sa`
5. **Password**: `YourStrong@Passw0rd`
6. **Database**: `CompanyEmployees`
7. Marque **"Trust server certificate"**

#### Linha de Comando (Docker)
```bash
docker exec company-employees-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C -Q "SELECT * FROM Employees"
```

## 🔄 Migrations

### Aplicação Automática

As migrations são aplicadas **automaticamente** quando a API inicia. Não é necessário executar manualmente.

**Como funciona:**
1. Ao executar `docker-compose up -d`, a API inicia
2. O método `ApplyMigrationsAsync` no `Program.cs` é executado
3. Faz retry automático (10 tentativas, 5 segundos entre cada)
4. Aplica todas as migrations pendentes

### Migration Inicial

A migration inicial (`InitialCreate`) já está incluída no projeto:
```
src/Company.Employees.Infrastructure/Migrations/20251226210043_InitialCreate.cs
```

Esta migration cria as tabelas:
- `Employees`
- `Phones`
- `__EFMigrationsHistory`

### Criar Nova Migration

Se você alterar as entidades e precisar criar uma nova migration:

```bash
cd src/Company.Employees.Infrastructure
dotnet ef migrations add NomeDaMigration --startup-project ../Company.Employees.Api/Company.Employees.Api.csproj --context ApplicationDbContext
```

Depois, reconstrua o container:
```bash
docker-compose down
docker-compose up -d --build
```

A nova migration será aplicada automaticamente.

### Verificar Migrations Aplicadas

```bash
docker exec company-employees-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C -d CompanyEmployees -Q "SELECT MigrationId FROM __EFMigrationsHistory"
```

## 🔐 Usuário Inicial

O sistema cria automaticamente um usuário inicial quando a API inicia pela primeira vez:

- **Email**: `admin@company.com`
- **Senha**: `Ch@lleng3`
- **Role**: Director

Este usuário pode criar funcionários de qualquer nível.

## 📡 Endpoints da API

### Autenticação
- `POST /api/auth/login` - Login e obtenção de token JWT

### Funcionários
- `GET /api/employees` - Listar todos (autenticado)
- `GET /api/employees/{id}` - Obter por ID (autenticado)
- `POST /api/employees` - Criar (autenticado, respeita hierarquia)
- `PUT /api/employees/{id}` - Atualizar (autenticado)
- `DELETE /api/employees/{id}` - Deletar (apenas Director)

## 🧪 Testes

```bash
cd tests/Company.Employees.Tests
dotnet test
```

## 🛠️ Stack Utilizada

### Backend
- .NET 8
- Entity Framework Core 8
- SQL Server 2022
- JWT Bearer
- Serilog
- xUnit
- Docker & Docker Compose

### Frontend
- React 18
- Vite
- TypeScript
- React Router
- Axios
- Zustand

## 📋 Regras de Negócio

- ✅ Funcionário deve ter no mínimo 18 anos
- ✅ Documento é obrigatório e único
- ✅ Email é obrigatório e único
- ✅ Employee não pode criar Leader ou Director
- ✅ Leader não pode criar Director
- ✅ Director pode criar qualquer nível
