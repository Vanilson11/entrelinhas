# 📚 Entrelinhas

O **Entrelinhas** é uma plataforma desenvolvida para que leitores possam registrar suas experiências literárias de forma organizada e personalizada.

A aplicação permite que usuários cadastrem livros lidos ou em andamento, escrevam reviews, registrem passagens marcantes e acompanhem seu histórico de leitura ao longo do tempo. Além disso, o sistema disponibiliza relatórios em PDF e Excel para análise dos hábitos de leitura.

---

## ✨ Funcionalidades

### Usuários

* Cadastro e autenticação de usuários.
* Login utilizando JWT (JSON Web Token).
* Controle de acesso baseado em autenticação.

### Livros

* Registro de livros lidos ou em andamento.
* Armazenamento de informações sobre o período de leitura.
* Organização do histórico de leituras.

### Reviews

* Criação de reviews para livros.
* Registro de impressões e avaliações pessoais.
* Armazenamento de passagens e trechos marcantes.

### Relatórios

* Geração de relatórios em PDF.
* Geração de relatórios em Excel.
* Relatórios por período (mensal).
* Relatórios por gênero literário.
* Relatórios de livros lidos e em andamento.

### Segurança

* Endpoints protegidos por autenticação JWT.
* Recursos acessíveis apenas para usuários autenticados quando necessário.

---

## 🏛 Arquitetura

O projeto foi desenvolvido seguindo os princípios do **Domain-Driven Design (DDD)**, promovendo uma separação clara das responsabilidades e facilitando a manutenção, evolução e escalabilidade da aplicação.

A estrutura da solução é organizada em camadas responsáveis por:

* Domínio
* Aplicação
* Infraestrutura
* API

---

## 🛠 Tecnologias Utilizadas

### Backend

* C#
* .NET 8
* ASP.NET Core Web API

### Banco de Dados

* MySQL
* Entity Framework Core

### Bibliotecas e Pacotes

* FluentValidation
* AutoMapper
* ClosedXML
* PDFsharp-MigraDoc
* Shouldly

### Segurança

* JWT (JSON Web Token)

### Testes

* Testes Unitários
* Testes de Integração

---

## 📊 Relatórios

O Entrelinhas permite gerar relatórios para acompanhamento da jornada de leitura do usuário.

Os relatórios podem ser exportados nos formatos:

* PDF
* Excel (.xlsx)

Filtros disponíveis:

* Leituras por mês
* Leituras por gênero
* Livros concluídos
* Livros em andamento

---

## 🧪 Qualidade de Software

Para garantir a confiabilidade da aplicação, foram implementados:

* Testes Unitários
* Testes de Integração
* Validações utilizando FluentValidation
* Mapeamentos automatizados com AutoMapper

---

## 🎯 Objetivo do Projeto

O Entrelinhas nasceu com o objetivo de oferecer aos leitores um espaço para registrar não apenas os livros que leram, mas também as reflexões, opiniões e experiências construídas ao longo de cada leitura.

Mais do que um catálogo de livros, a proposta é criar um histórico pessoal de leitura que permita revisitar pensamentos, acompanhar a evolução como leitor e preservar momentos marcantes encontrados entre as páginas.

---

## 🚀 Possíveis Evoluções

* Perfis públicos de usuários.
* Compartilhamento de reviews.
* Feed de leituras da comunidade.
* Sistema de seguidores.
* Curtidas e comentários em reviews.
* Recomendações de livros personalizadas.
* Estatísticas avançadas de leitura.

---

## 👨‍💻 Autor

Desenvolvido por **Vanilson Sousa**.
