# Como Corrigir Conexão SSMS com SQL Server no Docker

## Problema
O SSMS está tentando usar Named Pipes, mas o SQL Server no Docker só aceita conexões TCP/IP.

## Solução 1: Usar TCP/IP explicitamente no SSMS

1. **Abra o SSMS**
2. **Na tela de conexão, clique em "Options >>"**
3. **Vá para a aba "Connection Properties"**
4. **Em "Network protocol", selecione "TCP/IP"** (não "Default" ou "Named Pipes")
5. **Preencha:**
   - Server name: `localhost,1433` ou `127.0.0.1,1433`
   - Authentication: SQL Server Authentication
   - Login: `sa`
   - Password: `YourStrong@Passw0rd`
6. **Clique em "Connect"**

## Solução 2: Usar o formato correto do Server Name

Use um destes formatos:
- `tcp:localhost,1433`
- `tcp:127.0.0.1,1433`
- `localhost,1433` (com TCP/IP selecionado)

## Solução 3: Criar um Alias no SQL Server Configuration Manager

1. Abra o **SQL Server Configuration Manager** (se tiver instalado)
2. Vá em **SQL Native Client Configuration** > **Aliases**
3. Clique com botão direito e selecione **New Alias**
4. Configure:
   - **Alias name**: `LocalDockerSQL`
   - **Port No**: `1433`
   - **Protocol**: `TCP/IP`
   - **Server**: `localhost` ou `127.0.0.1`
5. Clique em **OK**
6. No SSMS, use `LocalDockerSQL` como server name

## Solução 4: Usar Azure Data Studio (Recomendado)

O Azure Data Studio funciona melhor com SQL Server em Docker:
1. Baixe: https://aka.ms/azuredatastudio
2. Clique em "New Connection"
3. Preencha:
   - **Server**: `localhost,1433`
   - **Authentication type**: SQL Login
   - **User name**: `sa`
   - **Password**: `YourStrong@Passw0rd`
   - **Database**: `CompanyEmployees`
   - **Trust server certificate**: ✓ (marque)
4. Clique em "Connect"

## Solução 5: Connection String para outras ferramentas

```
Server=tcp:localhost,1433;Database=CompanyEmployees;User Id=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;
```

Note o prefixo `tcp:` que força o uso de TCP/IP.

## Verificação

Para verificar se a conexão está funcionando, execute:

```powershell
docker exec company-employees-sqlserver /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P 'YourStrong@Passw0rd' -C -Q "SELECT @@VERSION"
```

Se este comando funcionar, o SQL Server está OK e o problema é apenas a configuração do SSMS.

