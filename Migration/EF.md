Comando de uso do EF para esta aplicação

1 solução "BancoSqlLite" deve estar carregada para que consiga fazer o setup
2 o projeto de inicialização deve ser o "Migration"
3 abrir o teminal do Nuget  
4 No terminal do nuget, o projeto padrao selecionado tem que ser o "SQLLiteDB"
5 Add-Migration ddmmaaaahhmm --project SQLiteDB


6 testar o update 
  dotnet ef database update --project SQLiteDB

7 se precisar fazer o downgrade
  dotnet ef database update NomeDaMigrationAnterior --project SeuApp.Data
