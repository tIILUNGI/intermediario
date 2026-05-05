# Relatório de Análise: Sistema SALYA Payroll

Este documento apresenta a análise técnica dos repositórios do sistema SALYA (Sistema Integrado de Gestão de Salários), focado no mercado angolano.

---

## 1. Visão Geral do Sistema
O SALYA é uma solução completa para gestão de folha de pagamento, adaptada à legislação fiscal de Angola. O sistema permite a gestão de colaboradores, processamento de salários, emissão de recibos em PDF, e acompanhamento de indicadores via Dashboard.

## 2. Análise do Frontend
**Repositório:** [https://github.com/tIILUNGI/SALYA](https://github.com/tIILUNGI/SALYA)

### Tech Stack
- **Framework:** React 18
- **Linguagem:** TypeScript
- **Estilização:** Tailwind CSS
- **Gráficos:** Recharts
- **Relatórios:** html2pdf.js
- **Notificações/Modais:** SweetAlert2
- **Build Tool:** Create React App (react-scripts)

### Arquitetura e Organização
- **Gerenciamento de Estado:** Utiliza `React Context API` (`AppContext`) para estados globais como autenticação, empresa ativa e dados de colaboradores.
- **Serviços:** Centralizados em `src/services/api.ts`, utilizando `fetch` com interceptores para tratamento de erros e autenticação (JWT).
- **Componentização:** Estrutura clara dividida em `components` (reutilizáveis como Sidebar e Header) e `pages` (visualizações completas).

### Funcionalidades Implementadas
1.  **Dashboard:** Resumo de custos, total de funcionários e alertas de compliance (contratos/documentos expirando).
2.  **Gestão de Colaboradores:** CRUD completo com abas para dados pessoais, fiscais, contratuais e arquivo digital de documentos.
3.  **Processamento Salarial:**
    - Cálculo automático de **IRT** (conforme Lei n.º 14/25) e **INSS** (3%).
    - Suporte a regimes de dias fixos (22 dias) ou variáveis (calendário real com feriados).
    - Gestão de subsídios (Alimentação, Transporte, Férias, Natal) e horas extras.
4.  **Geração de Documentos:** Exportação de recibos de vencimento profissionais em PDF.

---

## 3. Análise do Backend
**Repositório:** [https://github.com/lucianalfred/salya.ilungi.api](https://github.com/lucianalfred/salya.ilungi.api)

### Status de Acesso
O repositório do backend não pôde ser analisado diretamente pois encontra-se **privado** ou **inacessível**.

### Inferências (Baseado no Frontend)
A partir da integração do frontend, é possível deduzir que o backend:
- É uma **API REST** (provavelmente Spring Boot/Java, dada a nomenclatura de endpoints e DTOs).
- **Endpoints Principais:**
    - `/api/auth/*`: Autenticação e registro.
    - `/api/trabalhadores`: Gestão de funcionários.
    - `/api/empresas`: Configurações da entidade empregadora.
    - `/api/processamentos/processar-salario`: Lógica central de cálculo.
- **Autenticação:** Baseada em Bearer Token (JWT).
- **Mock Server:** O projeto inclui um `db.json` e `routes.json` para uso com `json-server`, permitindo o desenvolvimento e demonstração completa das funcionalidades sem o backend real.

---

## 4. Considerações Técnicas e Próximos Passos
1.  **Legislação:** A lógica de cálculo no frontend (`Processamento.tsx`) está bem detalhada e segue as regras de escalões de IRT de Angola.
2.  **Ambiente:** Para rodar o frontend localmente:
    - `npm install`
    - `npm start` (Frontend)
    - `npm run server` (Mock Backend na porta 8081)
3.  **Sugestão:** Recomenda-se a verificação das permissões do repositório backend para uma análise de segurança e performance do lado do servidor.
