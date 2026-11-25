# Agenda de Tarefas

Aplicativo mobile desenvolvido em **.NET MAUI** para a disciplina de Desenvolvimento Mobile — Trabalho Final.

## Sobre o sistema

App de organização pessoal para cadastro e acompanhamento de **tarefas**, organizadas por **categorias** e **prioridades**. Implementa CRUD completo sobre as três entidades, com persistência local em **SQLite** e arquitetura **MVVM**.

## Funcionalidades

- **Dashboard** com resumo (total, pendentes, concluídas, atrasadas) e próximas tarefas
- **CRUD de Tarefas**: criar, listar, editar e excluir, com marcação de concluída por CheckBox
- **CRUD de Categorias** e **CRUD de Prioridades** (com nível numérico e cor)
- **Busca em tempo real** por título, descrição ou categoria + filtro "somente atrasadas"
- **Abas** Todas / Pendentes / Concluídas na listagem de tarefas
- **Validação de formulários** com mensagens por campo
- **Confirmação antes de excluir** (DisplayAlert) e bloqueio de exclusão de categoria/prioridade vinculada a tarefas
- Feedback ao usuário com **Toast** e **Snackbar**
- Detalhe da tarefa em página **modal**

## Componentes de interface utilizados

| Componente | Onde é usado |
|---|---|
| `Label` (TextView) | Títulos, textos, chips de status e erros de validação |
| `Entry` / `Editor` (EditText) | Campos dos formulários e descrição |
| `Button` | Salvar, cancelar, excluir, ações do dashboard, FABs |
| `CheckBox` | Tarefa concluída (lista e form), "somente atrasadas", "ativa" |
| `RadioButton` | Escolha exclusiva de prioridade no formulário de tarefa |
| `Picker` | Escolha de categoria no formulário de tarefa |
| `DatePicker` | Data limite da tarefa |
| `Image` (ImageView) | Logo do app no dashboard, lista vazia e tela Sobre |
| `CollectionView` (RecyclerView) | Listas de tarefas, categorias e prioridades |
| `SearchBar` | Busca em tempo real nas listagens |
| `SwipeView` | Ações Editar/Excluir ao deslizar itens |
| `Grid` | Layout dos cartões do dashboard e dos itens |
| `Toast` / `Snackbar` | Mensagens rápidas de sucesso/erro |
| `DisplayAlert` | Confirmação de exclusão e avisos |
| `RefreshView` | Atualização das listas por gesto "puxar" |

## Navegação

- **Flyout** (Shell `FlyoutItem`): Início, Tarefas, Categorias, Prioridades, Sobre
- **Tabbed** (abas inferiores): Todas / Pendentes / Concluídas em Tarefas
- **Navigation pages** (pilha): formulários de cadastro/edição
- **Modal** (`Shell.PresentationMode="ModalAnimated"`): detalhe da tarefa

## Banco de dados — SQLite (`sqlite-net`)

| Tabela | Campos |
|---|---|
| `Prioridades` | Id (int), Nome (texto), Nivel (número), Cor (texto), Ativa (booleano) |
| `Categorias` | Id (int), Nome (texto), Cor (texto), Ativa (booleano) |
| `Tarefas` | Id (int), Titulo (texto), Descricao (texto), DataLimite (data), Concluida (booleano), CategoriaId (FK), PrioridadeId (FK), CriadoEm (data) |

A camada de acesso a dados (`Data/AgendaDatabase.cs`) funciona como DAO, centralizando todas as operações. Dados de exemplo são inseridos na primeira execução.

## Estrutura do projeto (MVVM)

```
Models/        Entidades das tabelas (Tarefa, Categoria, Prioridade)
Data/          AgendaDatabase — DAO/Contexto SQLite
ViewModels/    ViewModels (CommunityToolkit.Mvvm — ObservableObject/RelayCommand)
Views/         Páginas XAML + code-behind
AppShell.xaml  Shell com Flyout e Tabs
MauiProgram.cs Injeção de dependência (banco, VMs, páginas)
```

## Como executar

Pré-requisitos: .NET 9 SDK + workload `maui-android` + Android SDK.

```bash
dotnet workload install maui-android
dotnet build -f net9.0-android -c Debug
```

Para instalar em um emulador/dispositivo conectado (visível em `adb devices`):

```bash
dotnet build -f net9.0-android -c Debug -t:Install
```

Ou abra o projeto no **Visual Studio** (Windows/Mac) e execute em um emulador Android pelo botão Run.

## Pacotes NuGet

- `sqlite-net-pcl` + `SQLitePCLRaw.bundle_e_sqlite3` — persistência SQLite
- `CommunityToolkit.Mvvm` — helpers MVVM (ObservableObject, RelayCommand)
- `CommunityToolkit.Maui` — Toast, Snackbar e conversores

## Documentação

O arquivo `docs/Documentacao.pdf` descreve o sistema e apresenta prints de todas as telas.
