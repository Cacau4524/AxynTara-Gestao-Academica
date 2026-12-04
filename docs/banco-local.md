# MySQL local de desenvolvimento

O Compose inicia apenas o banco MySQL e o publica em loopback (`127.0.0.1`).
Ele não publica credenciais e guarda os dados no volume `axyntara-mysql`.

```powershell
Copy-Item .env.example .env
# Edite .env e substitua as senhas de exemplo por segredos locais.
docker compose up -d mysql
docker compose ps
```

Configure a API com a mesma senha definida para `MYSQL_PASSWORD`:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=127.0.0.1;Port=3306;Database=academic_management;User ID=academic_app;Password=SUA_SENHA_LOCAL;"
```

Depois aplique as migrations e inicie a API conforme o [README](../README.md).
`docker compose down` para o container e preserva o volume. Não use este banco
para dados reais ou de produção.
