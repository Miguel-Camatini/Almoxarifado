# S.G.D.I. — Sistema de Gestão de Salas e Almoxarifado

Aplicação desktop desenvolvida em **C# (.NET)** como Trabalho de Conclusão de Curso (TCC) do curso **Técnico em Desenvolvimento de Sistemas** (SENAI Campus da Indústria).

O sistema centraliza o cadastro e a organização de salas e almoxarifados, permitindo gerenciar usuários, controlar itens armazenados e realizar transferências entre ambientes.

## Funcionalidades implementadas
- **Autenticação e cadastro de usuários** com validação de login e senhas protegidas por hash criptográfico (**BCrypt.Net-Next**).
- **Gestão de salas e almoxarifados:** criação e visualização por meio de `UserControl` dedicado, dashboard por sala e geração dinâmica de *Radio Buttons* estilizados (bordas arredondadas e efeito 3D) para navegação entre as salas salvas.
- **Gestão de itens:** criação, exclusão e transferência de itens entre salas com persistência em banco de dados relacional.

## Escopo e evoluções planejadas (especificação do TCC)
Além do núcleo funcional acima, a especificação original prevê:
- Reserva e agendamento de salas com controle de datas, horários, responsável e alertas de conflito.
- Relatórios de ocorrências e histórico de empréstimos por usuário.
- Níveis de permissão por ocupação (gerente, secretário, professor, aluno).
- Categorização entre itens identificados (ex.: eletrônicos numerados) e não identificados (ex.: mobiliário por quantidade).
- Busca com filtros, níveis de prioridade de reserva e notificações automáticas.

## Tecnologias utilizadas
- **Linguagem / Plataforma:** C# / .NET (Windows Forms)
- **Banco de dados:** MySQL 8.0 (SQL relacional)
- **Segurança:** BCrypt.Net-Next (baseado nas recomendações de armazenamento de senhas da OWASP)
- **Qualidade:** Plano de Verificação e Validação (V&V) referenciado na norma ISO/IEC 25010:2011

## Como executar localmente
1. Clone este repositório:
   ```bash
   git clone [https://github.com/Miguel-Camatini/Almoxarifado.git](https://github.com/Miguel-Camatini/Almoxarifado.git)
   ```
2. Abra o arquivo de solução (`.sln`) no **Visual Studio**.
3. Restaure os pacotes NuGet do projeto (incluindo `BCrypt.Net-Next` e o conector do banco de dados).
4. Configure o banco de dados local e ajuste a string de conexão conforme o seu ambiente.
5. Compile e execute a aplicação (`F5`).

## Autor
**Miguel Camatini Paraizo** — Líder da equipe de desenvolvimento  
[LinkedIn](https://linkedin.com/in/miguel-camatini) · [E-mail](mailto:miguelcamatini@alunos.utfpr.edu.br)
