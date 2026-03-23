# stek
Вот готовый файл `README.md` для этого проекта на GitHub:

```markdown
# StackFILO<T>

Простая и эффективная реализация структуры данных "Стек" на C# с использованием принципа FILO (First In, Last Out).

## 📋 Описание

`StackFILO<T>` — это обобщённая (generic) реализация стека, построенная на основе `List<T>`. Класс предоставляет базовый набор операций для работы со стеком и полностью типобезопасен благодаря использованию обобщений.

### Принцип работы
Стек работает по принципу **FILO** (First In, Last Out) — "первым зашёл, последним вышел". Последний добавленный элемент извлекается первым.

## 🚀 Возможности

- ✅ Добавление элементов в стек (`Push`)
- ✅ Просмотр верхнего элемента без удаления (`Peek`)
- ✅ Извлечение верхнего элемента с удалением (`Pop`)
- ✅ Проверка на пустоту (`IsEmpty`)
- ✅ Получение количества элементов (`Count`)
- ✅ Типобезопасность (generic)
- ✅ Обработка ошибок при работе с пустым стеком

## 📦 Установка

Просто скопируйте класс `StackFILO<T>` в ваш проект:

```csharp
public class StackFILO<T>
{
    // ... код класса
}
```

## 💡 Пример использования

```csharp
class Program
{
    static void Main()
    {
        // Создаём стек для целых чисел
        StackFILO<int> stack = new StackFILO<int>();

        // Добавляем элементы
        stack.Push(1);
        stack.Push(2);
        stack.Push(3);

        // Смотрим верхний элемент (без удаления)
        Console.WriteLine($"Верхний элемент: {stack.Peek()}"); // Вывод: 3

        // Извлекаем все элементы из стека
        while (!stack.IsEmpty())
        {
            Console.WriteLine(stack.Pop());
        }
        // Вывод: 3, 2, 1
    }
}
```

### Пример со строками

```csharp
StackFILO<string> history = new StackFILO<string>();

history.Push("Главная страница");
history.Push("Каталог товаров");
history.Push("Корзина");

Console.WriteLine($"Текущая страница: {history.Peek()}"); // Корзина

// Навигация назад
while (!history.IsEmpty())
{
    Console.WriteLine($"Переход на: {history.Pop()}");
}
```

## 🔧 Методы

| Метод | Описание | Исключение |
|-------|----------|------------|
| `Push(T item)` | Добавляет элемент на вершину стека | — |
| `Pop()` | Удаляет и возвращает верхний элемент | `InvalidOperationException` если стек пуст |
| `Peek()` | Возвращает верхний элемент без удаления | `InvalidOperationException` если стек пуст |
| `IsEmpty()` | Проверяет, пуст ли стек | — |
| `Count()` | Возвращает количество элементов в стеке | — |

## ⚙️ Внутренняя реализация

Класс использует `List<T>` в качестве внутреннего хранилища. Все операции выполняются с концом списка, что обеспечивает:

- `Push` — O(1) в среднем (амортизированная сложность)
- `Pop` — O(1)
- `Peek` — O(1)
- `Count` — O(1)

## 🛡️ Обработка ошибок

При попытке вызвать `Pop()` или `Peek()` на пустом стеке выбрасывается исключение `InvalidOperationException` с сообщением "Стек пустой". Рекомендуется всегда проверять стек методом `IsEmpty()` перед извлечением элементов.

```csharp
if (!stack.IsEmpty())
{
    var item = stack.Pop();
}
```

## 📝 Требования

- .NET Framework 4.5+ или .NET Core / .NET 5+
- C# 6.0+

## 🤝 Вклад в проект

Предложения по улучшению приветствуются! Вы можете:
- Сообщить о найденных ошибках через Issues
- Предложить новые возможности
- Улучшить документацию

## 📄 Лицензия

Этот проект распространяется под лицензией MIT. Подробности в файле [LICENSE](LICENSE).

---

⭐ Не забудьте поставить звезду, если этот проект оказался полезным для вас!
```

## Дополнительные файлы (опционально)

### `LICENSE` (MIT License)
```text
MIT License

Copyright (c) 2026 [Ваше имя]

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
```

Этот README содержит:
- Чёткое описание функциональности
- Примеры использования
- Документацию по методам
- Информацию о сложности алгоритмов
- Рекомендации по обработке ошибок
- Требования к окружению
- Лицензию

Вы можете добавить свой GitHub username в ссылки и при необходимости скорректировать описание под свои нужды.