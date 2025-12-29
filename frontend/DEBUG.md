# Debug do Frontend

## Problema: Tela em branco após login

### Passos para debug:

1. **Abra o Console do Navegador** (F12)
2. **Verifique se há erros** no console
3. **Verifique a aba Network** para ver se as requisições estão sendo feitas
4. **Verifique o localStorage**:
   ```javascript
   localStorage.getItem('auth-storage')
   ```

### Possíveis causas:

1. **Erro de JavaScript**: Verifique o console
2. **Problema de CORS**: Verifique se a API está permitindo requisições do frontend
3. **Token inválido**: Verifique se o token está sendo salvo corretamente
4. **Erro na API**: Verifique se a API está retornando os dados corretos

### Teste manual:

1. Abra o console do navegador (F12)
2. Execute:
   ```javascript
   // Verificar estado de autenticação
   JSON.parse(localStorage.getItem('auth-storage') || '{}')
   
   // Testar chamada à API
   fetch('http://localhost:8080/api/employees', {
     headers: {
       'Authorization': 'Bearer ' + JSON.parse(localStorage.getItem('auth-storage') || '{}').state?.token
     }
   }).then(r => r.json()).then(console.log)
   ```

### Verificar variável de ambiente:

Certifique-se de que o arquivo `.env` existe com:
```
VITE_API_URL=http://localhost:8080
```

