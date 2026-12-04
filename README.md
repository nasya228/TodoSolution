# Todo.Core

Простая учебная библиотека для работы со списком задач (.NET 8):
добавление, удаление, поиск, отметка выполненной, сохранение/загрузка в JSON.

## Установка пакета из GitHub Packages

1. Создайте Personal Access Token (classic) с правом `read:packages`
   (GitHub → Settings → Developer settings → Personal access tokens).
2. Добавьте источник пакетов (замените `<OWNER>`, `<USERNAME>`, `<TOKEN>`):

   ```bash
   dotnet nuget add source "https://nuget.pkg.github.com/<OWNER>/index.json" \
     --name github --username <USERNAME> --password <TOKEN> --store-password-in-clear-text
   ```

   В Visual Studio: *Tools → Options → NuGet Package Manager → Package Sources* →
   добавить `https://nuget.pkg.github.com/<OWNER>/index.json`; логин — ваш GitHub-логин, пароль — PAT.
3. Установите пакет:

   ```bash
   dotnet add package Todo.Core --version 0.1.0 --source github
   ```

   или через *Manage NuGet Packages* → источник `github` → `Todo.Core`.

## Использование

```csharp
using Todo.Core;

var list = new TodoList();
var item = list.Add("Buy milk");
item.MarkDone();

foreach (var found in list.Find("milk"))
    Console.WriteLine($"{found.Title} — {(found.IsDone ? "done" : "todo")}");

list.Save("todo.json");     // сохранить в JSON

var restored = new TodoList();
restored.Load("todo.json"); // загрузить из JSON

list.Remove(item.Id);
```

## API

| Член | Описание |
|------|----------|
| `TodoList.Add(string)` | добавляет задачу, возвращает `TodoItem` |
| `TodoList.Remove(Guid)` | удаляет задачу по Id, `true` если удалена |
| `TodoList.Find(string)` | поиск по подстроке без учёта регистра |
| `TodoList.Save(string)` / `Load(string)` | сохранение / загрузка JSON |
| `TodoItem.MarkDone()` / `MarkUndone()` / `Rename(string)` | изменение задачи |

## Разработка

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet pack Todo.Core/Todo.Core.csproj -c Release -o ./artifacts
```

CI (`.github/workflows/ci.yml`) собирает, тестирует и упаковывает проект;
после успешного CI `publish-package.yml` публикует `.nupkg` в GitHub Packages.
