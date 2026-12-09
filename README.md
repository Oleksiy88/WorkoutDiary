# WorkoutDiary

Тема проєкту: «Щоденник тренувань».

WorkoutDiary — вебзастосунок для обліку тренувань. Він дає змогу
зберігати назву заняття, дату, тривалість, дистанцію, показники пульсу,
статус виконання та власні нотатки.

Основний тип даних — Workout. Запис тренування містить ідентифікатор,
назву, дату проведення, тривалість у хвилинах, дистанцію в кілометрах,
мінімальний і максимальний пульс, статус та необов'язкову нотатку.

Особливість проєкту — порівняння двох періодів. Користувач зможе обрати
два проміжки часу та побачити поруч кількість тренувань, сумарну
тривалість, загальну дистанцію і динаміку показників.

## Діаграма класів

```mermaid
classDiagram
    class Workout {
        +int Id
        +string Title
        +DateOnly PerformedOn
        +int DurationMinutes
        +decimal DistanceKilometers
        +int MinHeartRate
        +int MaxHeartRate
        +string? Notes
        +WorkoutStatus Status
        +int SportId
        +int ExerciseId
    }
    class Sport {
        +int Id
        +string Name
    }
    class Exercise {
        +int Id
        +string Name
    }
    class WorkoutStatus {
        <<enumeration>>
        Planned
        Completed
        Skipped
    }
    Sport "1" --> "*" Workout
    Exercise "1" --> "*" Workout
    Workout --> WorkoutStatus
```
## Скріншоти

![Перелік тренувань](docs/workouts-list.png)
![Зведення](docs/summary.png)
![Форма створення тренування](docs/workout-create.png)

## Вебсервіс

Опис інтерфейсу (лише в середовищі розробки): `/scalar`, JSON-опис: `/openapi/v1.json`.

- `GET /api/workouts` — перелік усіх тренувань.
- `GET /api/workouts/{id}` — одне тренування за ідентифікатором; якщо запису немає, повертається 404.
- `GET /api/summary` — зведення за видами спорту: кількість тренувань і сумарна тривалість у хвилинах.

Приклади звертань — у файлі `WorkoutDiary/Workouts.http`.

## Контейнеризація (Docker)

На машині розробника Docker не встановлено, тому образ не збирався. Порядок дій для машини з Docker (команди виконують у каталозі застосунку `WorkoutDiary/WorkoutDiary`):

1. Створити образ засобами .NET SDK без Dockerfile:

   `dotnet publish -c Release --os linux --arch x64 -p:ContainerImageTag=latest /t:PublishContainer`

   Образ отримує назву `workoutdiary:latest` (назва збірки малими літерами) і слухає порт 8080. Перевірити: `docker images`.

2. Створити том для бази даних: `docker volume create workoutdiary-data`.

3. Запустити контейнер:

    docker run --rm -p 8080:8080 `
      -v workoutdiary-data:/home/app/data `
      -e ConnectionStrings__Default="Data Source=/home/app/data/workouts.db" `
      workoutdiary:latest