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

* **📦 Gestão de Produtos (CRUD):** Cadastro, listagem, edição e exclusão de produtos com controle de preço, estoque e status.
* **✨ Descrições com Inteligência Artificial:** Geração automática de descrições comerciais a partir do nome do produto via integração com a API do Google Gemini.
* **📷 Upload e Gerenciamento de Fotos:** Envio de imagens no cadastro e na edição de produtos, visualização de preview instantâneo, troca e remoção de fotos.
* **🚀 Inicialização Automática do Banco (Seed):** Criação automática da tabela e carga inicial de produtos padrão com imagens ao iniciar a API pela primeira vez.
* **💰 Controle de Vendas e Indicadores:** Registro de vendas e visualização de métricas operacionais no dashboard.

---

## 🛠️ Tecnologias Utilizadas

### Backend
* **C# / .NET (ASP.NET Core Web API)**
* **MySQL** & **MySqlConnector**
* **Google Gemini API**
* **Swagger / OpenAPI**

### Frontend
* **React** + **TypeScript**
* **Vite**
* **Axios**
* **React Router DOM**
* **CSS3**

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

## 🚀 Como Executar o Projeto
* **1. Clonar o Repositório**
* git clone [https://github.com/SEU-USUARIO/sistema-gestao-comercial.git](https://github.com/SEU-USUARIO/sistema-gestao-comercial.git)
* cd sistema-gestao-comercial

* **2. Criar o banco de dados no MySQL**
* CREATE DATABASE minha_api_db;

* **3. Configurar as variáveis locais do Backend**
```text
* {
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Port=3306;Database=minha_api_db;Uid=root;Pwd=SUA_SENHA;"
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

## 📄 Licença
* **Projeto desenvolvido para fins acadêmicos no SENAI.**
