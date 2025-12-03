# Projeto Final – Aplicação Orientada a Objetos em C#

## Objetivo

Desenvolver uma aplicação de médio porte em C#, utilizando os princípios da Programação Orientada a Objetos e os conhecimentos adquiridos ao longo da disciplina. 

O tema da aplicação é livre (ex: sistema de biblioteca, controle de estoque, agenda pessoal, gerenciador de tarefas, etc.), desde que respeite os requisitos técnicos abaixo.

---

## Requisitos Técnicos

A aplicação deve obrigatoriamente contemplar os seguintes elementos:

### 1. **Herança, Polimorfismo e Encapsulamento**
- Utilizar classes com hierarquia clara
- Aproveitar os conceitos de especialização e abstração

### 2. **Padrões de Projeto**
- Implementar pelo menos um padrão de projeto estudado
- Exemplos: Singleton, Strategy, Observer, Factory

### 3. **Arquitetura MVC**
- Separar claramente as camadas de Model, View e Controller

### 4. **Manipulação de Arquivos**
- A aplicação deve ser capaz de ler e/ou gravar dados em arquivos **TXT** e **JSON**

### 5. **Interface Gráfica**
- Criar uma interface amigável utilizando **Windows Forms** ou **WPF**

### 6. **Validação de Dados**
- Implementar mecanismos de validação para garantir a integridade das informações inseridas pelo usuário

### 7. **Documentação do Código**
- Comentar trechos relevantes do código
- Manter uma estrutura legível e organizada

---

## Entregáveis

### Código e Arquivos
- Código-fonte completo e funcional
- Arquivos de dados utilizados (TXT e JSON)

### Documento Explicativo
Deve conter:
- Tema escolhido
- Diagrama de classes
- Justificativa dos padrões de projeto utilizados
- Explicação da arquitetura MVC aplicada
- Capturas de tela da interface gráfica

---

## Projeto Implementado: Sistema Pomodoro Gamificado

Este projeto implementa um **Timer Pomodoro com elementos de gamificação**, incluindo:

- Gerenciamento de sessões de trabalho e pausas
- Sistema de tarefas com estimativa de pomodoros
- Conquistas e sistema de pontos
- Configurações personalizáveis

### Padrões de Projeto Utilizados
- **Singleton**: Para gerenciamento de configurações (classe Configuracao)
- **Observer**: Para notificações de eventos do timer (interface IObservador)

### Arquitetura
- **Model**: Classes de domínio (Usuario, Tarefa, Conquista, Sessao, etc.)
- **View**: Formulários Windows Forms (FrmPrincipal, FrmTarefas, etc.)
- **Controller**: Lógica de negócio (TimerController, TarefaController, etc.)
