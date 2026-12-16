# 🛒 Sistema de Gestão Comercial

Trabalho prático final desenvolvido em grupo para a disciplina de **Desenvolvimento de Sistemas**, referente ao **3º Semestre do Curso Técnico em Desenvolvimento de Sistemas — SENAI**.

* **Instituição:** SENAI
* **Curso:** Técnico em Desenvolvimento de Sistemas (3º Semestre)
* **Disciplina:** Desenvolvimento de Sistemas
* **Professor(a):** Luan Marcel
* **Integrantes do Grupo:**
  * Bernardo Nascimento
  * Julia Santos
  * Laina Vieira
  * Rauhany Ribeiro
  * Thiago Silva

---

## 📋 Sobre o Projeto

O **Sistema de Gestão Comercial** é uma aplicação full-stack criada para otimizar o controle operacional de pequenos e médios comércios. A solução integra o gerenciamento de produtos, controle de estoque, registro de vendas e acompanhamento de indicadores em um painel moderno, contando também com **Inteligência Artificial (Google Gemini)** para geração automática de descrições comerciais.

---

## ✨ Funcionalidades

* **🔐 Autenticação com JWT:** Login seguro com geração de token e proteção de rotas no backend e frontend.
* **👥 Gestão de Clientes (CRUD):** Cadastro, listagem, edição e exclusão de clientes.
* **📦 Gestão de Produtos + Upload de Imagens:** CRUD completo com envio, preview, troca e remoção de fotos dos produtos.
* **🛒 Controle de Vendas:** Registro e listagem de vendas integrando clientes e produtos com atualização de estoque.
* **📊 Dashboard Analítico:** Gráficos e indicadores alimentados com dados reais do banco.
* **🗄️ Banco de Dados MySQL:** Estrutura relacional completa com inicialização automática (`DbInitializer`) e script SQL (`Database.sql`).

* **🔑 Autenticação em Dois Fatores (2FA por E-mail):** Após a validação de login e senha, o sistema envia um código de verificação por e-mail que o usuário deve confirmar antes de liberar o acesso completo.
* **⚡ Notificações em Tempo Real (SignalR):** Comunicação via WebSocket que atualiza automaticamente o dashboard e notifica novas vendas registradas sem necessidade de recarregar a página.
* **✨ Geração de Descrições com IA (Google Gemini):** Sugestão automática de descrições comerciais a partir do nome do produto diretamente no formulário de cadastro e edição.
---

## 🛠️ Tecnologias Utilizadas

* **Backend:** C# / .NET (ASP.NET Core Web API), SignalR, JWT Bearer, MySQL (`MySqlConnector`), Google Gemini API
* **Frontend:** React, TypeScript, Vite, Axios, React Router DOM, CSS3
* **Banco de Dados:** MySQL 8.0+

---

## 📁 Estrutura do Projeto

```text
sistema-gestao-comercial/
├── frontend/
│   └── frontend/              # Aplicação Frontend em React + TypeScript
│       ├── public/
│       ├── src/
|       ├── .env
│       └── package.json
├── MinhaApi/                  # Backend ASP.NET Core Web API
│   ├── Controllers/           # Endpoints REST (Produtos, Vendas, IA)
│   ├── DTOs/                  # Objetos de transferência de dados
│   ├── Hubs/                  # Hubs de comunicação
│   ├── Models/                # Modelos de domínio
│   ├── Repositories/          # Acesso a dados (MySQL)
│   ├── Services/              # Regras de negócio, upload de fotos e integração Gemini
│   ├── Uploads/Produtos/      # Armazenamento das imagens dos produtos
│   ├── DbInitializer.cs       # Criação automática da tabela e seed inicial
│   └── Program.cs             # Configuração da API e injeção de dependências
├── Database.sql               # Script auxiliar do banco de dados
└── README.md
```

## ⚙ Pré-requisitos
* **.NET SDK 8.0+**
* **Node.js 18+**
* **MySQL Server 8.0+**

---

## 🚀 Como Executar o Projeto
* **1. Clonar o Repositório**
* git clone [https://github.com/SEU-USUARIO/sistema-gestao-comercial.git](https://github.com/SEU-USUARIO/sistema-gestao-comercial.git)
* cd sistema-gestao-comercial

* **2. Criar o banco de dados no MySQL**
* CREATE DATABASE minha_api_db;

* **3. Configurar as variáveis locais do Backend**
```text
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=minha_api_db;Uid=root;Pwd=SUA_SENHA;"
  },
  "Jwt": {
    "Key": "SUA_CHAVE_SECRETA_JWT"
  },
  "Gemini": {
    "ApiKey": "SUA_CHAVE_API_GEMINI"
  }
}
```

* **4. Iniciar o Backend**
* cd MinhaApi
* dotnet run

* **5. Iniciar o Frontend**
* cd frontend/frontend
* npm install
* npm run dev

---

## 📄 Licença
* **Projeto desenvolvido para fins acadêmicos no SENAI.**
