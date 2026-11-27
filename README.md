# KBJ Control

<p align="center">
  <img src="KBJ-Control/Recursos/KBJ_Control.ico" alt="KBJ Control Logo" width="120">
</p>

<h3 align="center">Sistema Desktop de Controle de Acessos</h3>

<p align="center">
  Sistema desenvolvido para otimizar o registro, gerenciamento e acompanhamento de visitantes, proporcionando mais organização, segurança e praticidade no controle de acesso.
</p>

---

## Sobre o projeto

O **KBJ Control** é um sistema desktop desenvolvido para auxiliar no gerenciamento de visitantes e no controle de entradas e saídas de pessoas, centralizando informações e facilitando as atividades operacionais da recepção.

A aplicação oferece uma interface intuitiva, recursos de cadastro, acompanhamento de visitas e consulta de registros históricos, contribuindo para uma gestão mais eficiente dos acessos.

## Funcionalidades

- **Dashboard:** visão geral dos indicadores e registros de acesso.
- **Recepção:** gerenciamento operacional das entradas e saídas.
- **Cadastro de visitantes:** registro e gerenciamento de informações dos visitantes.
- **Edição de cadastros:** atualização de informações previamente registradas.
- **Histórico de visitas:** consulta e acompanhamento dos registros de movimentação.
- **Auditoria:** acompanhamento de registros e atividades do sistema.
- **Controle de usuários:** gerenciamento de perfis e permissões de acesso.

## Interface do sistema

<p align="center">
  <img src="KBJ-Control/screenshots/dashboard.jpeg" alt="Dashboard KBJ Control" width="850">
</p>

<p align="center">
  <em>Dashboard principal do sistema.</em>
</p>

<!-- Adicione novas capturas de tela abaixo -->

<p align="center">
  <img src="KBJ-Control/screenshots/recepcao.jpeg" alt="Tela de Recepção" width="850">
</p>

<p align="center">
  <em>Interface de gerenciamento da recepção.</em>
</p>

<p align="center">
  <img src="KBJ-Control/screenshots/visitantes.jpeg" alt="Tela de Visitantes" width="850">
</p>

<p align="center">
  <em>Cadastro e gerenciamento de visitantes.</em>
</p>

<p align="center">
  <img src="KBJ-Control/screenshots/historico.jpeg" alt="Tela de Histórico" width="850">
</p>

<p align="center">
  <em>Consulta ao histórico de acessos.</em>
</p>

## Tecnologias utilizadas

| Tecnologia | Aplicação |
|---|---|
| C# | Linguagem de desenvolvimento |
| Windows Forms | Construção da interface desktop |
| MySQL | Armazenamento e gerenciamento de dados |
| Visual Studio | Ambiente de desenvolvimento |

## Arquitetura

O sistema utiliza uma aplicação desktop desenvolvida em C#, integrada a um banco de dados MySQL, responsável pelo armazenamento das informações de visitantes, registros de acesso e dados operacionais.

## Requisitos

- Windows.
- .NET compatível com a versão utilizada no projeto.
- MySQL Server.
- Ambiente de execução configurado para a aplicação.

## Instalação e execução

1. Clone o repositório:

   ```bash
   git clone https://github.com/bgnff/KBJ-Control.git
   ```

2. Abra a solução do projeto no Visual Studio.

3. Configure a conexão com o banco de dados MySQL.

4. Certifique-se de que o banco de dados e suas tabelas estejam devidamente configurados.

5. Compile e execute a aplicação.

## Estrutura do projeto

```text
KBJ-Control/
├── Controles/
├── Telas/
│   ├── Inicial/
│   ├── Login/
│   ├── Principal/
│   ├── Recepcao/
│   ├── Visitantes/
│   ├── Historico/
│   └── Administracao/
├── Recursos/
│   └── KBJ_Control.ico
├── ...
```

<em>A estrutura acima representa uma organização ilustrativa dos principais módulos e diretórios do projeto.</em>

---

<p align="center">
  <strong>KBJ Control</strong><br>
  Sistema Desktop de Controle de Acessos
</p>
