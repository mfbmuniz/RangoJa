# RangoJá — Frontend Angular

Interface Angular standalone integrada aos contratos HTTP da API, com Angular Material, formulários reativos e SCSS.

## Execução local

Ambiente validado: Node.js 24.18, npm 12.2 e SDK .NET compatível com o backend.

Em `src/backend`, inicie a API:

```powershell
dotnet run --project RangoJa.App
```

A API precisa de `Jwt:Key`. Caso ainda não esteja configurada, defina uma chave local na sessão do terminal:

```powershell
$env:Jwt__Key = 'RangoJa-Chave-Local-De-Desenvolvimento-2026'
$env:ASPNETCORE_ENVIRONMENT = 'Development'
dotnet run --project RangoJa.App
```

Em outro terminal, em `src/frontend`:

```powershell
npm ci
npm start
```

Abra [http://localhost:4200](http://localhost:4200).

O proxy encaminha `/api` para `http://localhost:5000`. Reinicie `npm start` após alterar `proxy.conf.json`.

O seed atual contém `admin@rangoja.example`, senha `123456`. Também é possível criar uma conta pela interface; o cadastro público não envia roles administrativas.

## Estado da integração

Login, cadastro e localização utilizam operações implementadas. Outras telas já possuem formulários, serviços e rotas de integração, mas suas operações no backend ainda podem retornar HTTP 501.

`GET /api/users/me` fornece perfil, roles e permissões. Enquanto retornar 501, o login abre o layout com aviso e opção de tentar novamente; os menus por perfil permanecem indisponíveis. Não existe perfil simulado para contornar esse controle.

A sessão e o carrinho ficam em memória. Atualizar a página exige novo login. O banco SQLite em memória é reconstruído ao reiniciar a API.

A recuperação de senha usa e-mail e depende do SMTP configurado no backend. O endpoint acadêmico que devolve o token de recuperação permanece disponível pelo Swagger.

## Verificação

```powershell
npm run build
npm test -- --watch=false
npm exec prettier -- --check "src/**/*.{ts,html,scss}"
```

O build fica em `dist/rangoja/browser`. Em hospedagem, configure fallback das rotas Angular para `index.html` e encaminhe `/api` ao backend. O proxy do Angular CLI vale apenas para desenvolvimento.

## Organização

- `src/app/core`: sessão, guards, interceptor, layout e feedback compartilhado.
- `src/app/configs`: endpoints e navegação.
- `src/app/modules`: authentication, dashboard, user, restaurant, order, payment e application-settings.
- Cada módulo mantém components, configs, entities, models, services e enums; pastas vazias possuem `.gitkeep`.
- `src/environments`: URL base por ambiente.
- `src/styles.scss`: tema Material e estilos compartilhados.

Preços oficiais, compatibilidade, estoque e transições de pedidos são responsabilidade do backend.

Consulte `FRONTEND_ANALYSIS.md` e `FRONTEND_IMPLEMENTATION.md` na raiz para os contratos e as limitações detalhadas.
