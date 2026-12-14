# Progresso do RangoJá

**Registro inicial: 13/12/2026 — E1, em desenvolvimento.**

Este documento é um acompanhamento preliminar, não o relatório final do checkpoint da E3. Deverá ser atualizado com evidências do código e das funcionalidades efetivamente concluídas antes da tag `v3.0-rc`.

## O que está pronto

- [x] Repositório e estrutura da solução.
- [x] Arquitetura em camadas e referências entre projetos.
- [x] API e Swagger.
- [x] EF Core e SQLite relacional em memória.
- [x] Infraestrutura automática de migrations e seeds.
- [x] Fluxo HealthTest validado pelo desenvolvedor: Controller → Service → Repository → banco.
- [x] Discussão e consolidação inicial do modelo de 38 tabelas.
- [x] Croqui inicial e DER consolidado de planejamento.

## Em andamento

- [ ] Implementação estrutural delegada ao Codex: entidades, enums, auditoria, exclusão lógica, mapeamentos, DTOs, repositories, migration e seeds.
- [ ] Geração e revisão do `IMPLEMENTATION_REPORT.md`.
- [ ] Conferência da migration e dos dados iniciais contra o modelo aprovado.



## O que falta — E1

| Requisito | Atividade | Status |
|---|---|---|
| RF01 | Cadastro de restaurantes e itens de cardápio | Pendente |
| RF02 | Criação de pedidos e cálculo de subtotal | Pendente |
| RF03 | Singletons clássicos de configuração e identificadores | Pendente |
| RF04 | Factory Method para aplicativo, balcão e telefone | Pendente |
| RF05 | Abstract Factory para provedores de pagamento | Pendente |
| Complementar | Services, controllers, validações e endpoints necessários | Pendente |
| Complementar | Autenticação e autorização, conforme prioridade | Pendente |
| Documentação | Conferir participantes e diagramas reais dos padrões | Pendente |
| Demonstração | Validar requisitos no Swagger e preparar execução | Pendente |

Testes automatizados não fazem parte do escopo atual; a validação funcional e a compilação continuam necessárias.

## Entregas posteriores

| Marco | Escopo previsto | Situação |
|---|---|---|
| E2 | RF06–RF09: Builder, Adapter, Facade, Decorator | Pendente |
| Checkpoint E3 | Pelo menos dois dos quatro padrões comportamentais e relatório atualizado | Pendente |
| E3 | RF10–RF14: Strategy, Template Method, Observer, Command e integração final | Pendente |

## Riscos e ações de mitigação

| Risco | Mitigação planejada |
|---|---|
| Prazo da E1 e excesso de escopo | Priorizar RF01–RF05 e os três padrões obrigatórios, postergando funcionalidades complementares. |
| Código estrutural gerado com divergências | Revisar relatório, entidades, migration, seeds e compilação; não presumir que o Codex concluiu a tarefa. |
| Concorrência na geração de códigos e pagamentos | Implementar sincronização, restrições de unicidade e consistência transacional. |
| Exclusão lógica e relações históricas | Conferir filtros globais, índices e consultas de pedidos históricos. |
| Precisão monetária no SQLite | Manter decimal no domínio e revisar a representação física adotada. |
| Credenciais de demonstração | Armazenar hashes e restringir as credenciais conhecidas ao protótipo acadêmico. |
| Integração futura com o legado Java | Preservar o código fornecido e definir a interoperabilidade na E2. |
| Execução em outro computador | Conferir SDK, comandos de execução e inicialização automática sem servidor externo. |

## Marcos previstos no enunciado

- E1: 13/12/2026 — `v1.0`.
- E2: 25/01/2027 — `v2.0`.
- Checkpoint da E3: 31/01/2027 — `v3.0-rc`.
- E3: 02/02/2027 — `v3.0` e apresentação.


