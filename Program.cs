// int lessonNumber = 5;

// while (lessonNumber >= 1) {
//     Console.WriteLine($"Пара {lessonNumber}");
//     lessonNumber--;
// }

// Console.WriteLine("Пары закончились");

// Console.WriteLine("Вводите оценки по одной, для завершения введите -1:");
// int grade = int.Parse(Console.ReadLine());
// int count = 0;

// while (grade != -1) {
//     Console.WriteLine($"Оценка принята: {grade}");
//     grade = int.Parse(Console.ReadLine());
//     count++;
// }

// Console.WriteLine("Ввод завершён");
// Console.WriteLine($"Количество введенных оценок: {count}");



// int sum = 0;
// int count = 0;
// int max = 0;

// Console.WriteLine("Вводите оценки, для завершения введите -1:");
// int grade = int.Parse(Console.ReadLine());

// while (grade != -1) {
//     sum += grade;
//     count++;
//     if(grade > max)
//     {
//         max = grade;
//     }
//     grade = int.Parse(Console.ReadLine());
// }

// if (count > 0)
// {
//     Console.WriteLine($"Средний балл: {(double)sum / count}");
//     Console.WriteLine($"Наибольшая оценка: {max}");
// }
// else
// {
//     Console.WriteLine("Оценок не было введено");
// }


// string correctPassword = "qwerty123";
// int count = 0;
// while (true)
// {
//     Console.Write("Введите пароль от личного кабинета: ");
//     string password = Console.ReadLine();

//     if (password == correctPassword)
//     {
//         Console.WriteLine("Доступ разрешён");
//         break;
//     }
//     count++;
//     Console.WriteLine("Неверный пароль, попробуйте снова");
// }

// Console.WriteLine($"Количество неудачных попыток: {count}");




// string answer;

// do
// {
//     Console.WriteLine("Введите дату посещения (например, 01.09): ");
//     string date = Console.ReadLine();
//     Console.WriteLine("Запись добавлена: {date}");

//     Console.WriteLine("Добавить еще одну запись?(да/нет): ");
//     answer = Console.ReadLine();
// } while (answer == "да");

// Console.WriteLine("Дневник сохранен");





//Самостоятельные задания ★
//Задачка Б
// int count = 0;

// Console.WriteLine("Вводите имена учеников (для завершения введите 'конец'):");
// string name = Console.ReadLine();

// while (name != "конец")
// {
//     count++;
//     name = Console.ReadLine();
// }

// Console.WriteLine($"Всего введено имён: {count}");

// //Задача Г
// while (true)
// {
//     Console.Write("Введите целое число: ");
//     int num = int.Parse(Console.ReadLine());
//     if (num % 7 == 0)
//     {
//         Console.WriteLine("Найдено!");
//         break;
//     }
// }




// Console.Write("Введите свою фамилию: ");
// string surname = Console.ReadLine()!.Trim();
// if (string.IsNullOrEmpty(surname)) {
// Console.WriteLine("Фамилия не введена. Завершение работы.");
// return;
// }
// Random rnd = new(surname.GetHashCode() + DateTime.Now.DayOfYear);
// var assigned = Enumerable.Range(1, 10)
// .OrderBy(_ => rnd.Next())
// .Take(2)
// .OrderBy(x => x)
// .ToList();
// Console.WriteLine($"Задачи: №{assigned[0]} и №{assigned[1]}");




// // Вариант 4
// int count = 0;

// Console.Write("Введите символ: ");
// char c = char.Parse(Console.ReadLine());

// while (c != 'q')
// {
//     count++;
//     Console.Write("Введите символ: ");
//     c = char.Parse(Console.ReadLine());
// }

// Console.WriteLine("Введено символов: " + count);


// // Вариант 9
// int N = 10;
// int sum = 0;

// for (int i = 1; i <= N; i++)
// {
//     if (i % 2 == 0)
//         sum += i;
// }

// Console.WriteLine("Сумма чётных чисел от 1 до " + N + ": " + sum);




//Дополнительное задание.Банкомат.★★★
int correctPin = 5555;
int attempts = 3;
bool access = false;

while (attempts > 0)
{
    Console.Write("Введите PIN-код: ");
    int pin = int.Parse(Console.ReadLine());

    if (pin == correctPin)
    {
        access = true;
        break;
    }

    attempts--;
    Console.WriteLine($"Неверный PIN. Осталось попыток: {attempts}");
}

if (access)
{
    int total = 0;

    while (true)
    {
        Console.Write("Введите сумму снятия (0 - завершить): ");
        int amount = int.Parse(Console.ReadLine());

        if (amount == 0)
        {
            break;
        }

        total += amount;
    }

    Console.WriteLine($"Итоговая снятая сумма: {total}");
}
else
{
    Console.WriteLine("Карта заблокирована");
}