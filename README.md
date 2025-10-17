# Netflix Catalog - Azure Functions + Streamlit (Sample Project)

Estrutura do repositório com Azure Functions (.NET 7 isolated), Azure SQL e Storage Account.
- Frontend: Streamlit (rodando localmente)
- Backend: Azure Functions em C#
- Banco: Azure SQL (tabela CatalogoNetflix)
- Storage: Azure Blob Storage (capas)

## Conteúdo
- functions/: código das Azure Functions
- streamlit_frontend/: app Streamlit
- infra/sql/create_table.sql

## Como rodar localmente
- Preencha `functions/local.settings.json` (a partir do template)
- Execute as Functions:
  ```
  cd functions
  dotnet build
  func start
  ```
- Execute o Streamlit:
  ```
  cd streamlit_frontend
  pip install -r requirements.txt
  streamlit run app.py
  ```

## Observações
- Não commit suas credentials em repositórios públicos.
- Use Managed Identity / Key Vault em produção.
