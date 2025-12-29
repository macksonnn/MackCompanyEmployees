# Como conectar ao SQL Server local

## Credenciais

- **Servidor**: `localhost,1433` ou `127.0.0.1,1433`
- **Autenticação**: SQL Server Authentication
- **Usuário**: `sa`
- **Senha**: `YourStrong@Passw0rd`
- **Banco de dados**: `CompanyEmployees`

## Ferramentas para conectar

### 1. SQL Server Management Studio (SSMS)
- Baixe em: https://aka.ms/ssmsfullsetup
- Use as credenciais acima

### 2. Azure Data Studio
- Baixe em: https://aka.ms/azuredatastudio
- Use as credenciais acima

### 3. VS Code com extensão SQL Server
- Instale a extensão "SQL Server (mssql)"
- Pressione `Ctrl+Shift+P` e digite "SQL: Connect"
- Use as credenciais acima

### 4. Linha de comando (sqlcmd dentro do container)
```bash
docker exec -it company-employees-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C
```

### 5. Usando Docker exec
```bash
docker exec -it company-employees-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C -Q "SELECT @@VERSION"
```

## Connection String

```
Server=localhost,1433;Database=CompanyEmployees;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;
```

## Troubleshooting

Se não conseguir conectar:

1. Verifique se o container está rodando:
   ```bash
   docker-compose ps
   ```

2. Verifique os logs:
   ```bash
   docker-compose logs sqlserver
   ```

3. Teste a conexão do container:
   ```bash
   docker exec -it company-employees-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C -Q "SELECT 1"
   ```

4. Verifique se a porta 1433 está acessível:
   ```bash
   netstat -an | findstr 1433
   ```

