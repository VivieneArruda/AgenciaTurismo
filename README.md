# AgenciaTurismo

Sistema web de uma agência de turismo, feito em ASP.NET Core Razor Pages com Entity Framework Core e SQLite. Dá para cadastrar clientes, pacotes turísticos com vários destinos e reservas, com controle de vagas.

## Como rodar

1. Abrir a pasta da solução no VS Code (ou no Visual Studio).
2. No terminal, entrar na pasta `AgenciaTurismo` e rodar `dotnet run` (ou apertar F5).
3. Abrir o endereço que aparece no terminal.

O banco SQLite é criado sozinho na primeira execução, já com alguns países, cidades, pacotes e clientes de exemplo.

## Login de teste

- Usuário: admin
- Senha: turismo123

As páginas de nova reserva, novo pacote, logs e o CRUD de reservas pedem login.

## Exercícios

| Exercício | Onde está |
|---|---|
| 1 - Delegate de desconto | Delegates/CalculateDelegate.cs, Pages/CalcularDesconto |
| 2 - Multicast delegate de logs | Services/SistemaLog.cs, Pages/Logs, Services/ReservaService.cs |
| 3 - Func com lambda | Pages/CalcularTotal |
| 4 - Evento CapacityReached | Models/Reserva.cs, Services/ReservaService.cs, Program.cs |
| 5 - Cadastro com validação | Pages/CreateReserva, Pages/CreatePacoteTuristico |
| 6 - Cadastro com objeto complexo | Pages/CreateCliente, Models/Cliente.cs |
| 7 - Detalhes pela rota | Pages/PacoteTuristicoDetails (/PacoteTuristicoDetails/1), Pages/Index |
| 8 - Notas em arquivo | Pages/ViewNotes, wwwroot/files |
| 9 - DbContext | Data/AgenciaTurismoContext.cs, Program.cs, appsettings.json |
| 10 - Entidades e relacionamentos | Models, Data/AgenciaTurismoContext.cs, Data/DadosIniciais.cs |
| 11 - CRUD com scaffolding | Pages/Reservas (gerado com dotnet aspnet-codegenerator e personalizado) |
| 12 - Exclusão lógica e autenticação | Pages/Reservas/Delete, Pages/Reservas/Index, Pages/Login, Pages/Logout, Program.cs |
