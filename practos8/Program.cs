    {
        Console.WriteLine("Простые трёхзначные числа:");

        for (int n = 100; n <= 999; n++) // перебираем числа от 100 до 999
        {
            bool prostoe = true; // думаем, что число простое

            for (int d = 2; d < n; d++) // пробуем делить
            {
                if (n % d == 0) // если делится на d без остатка
                {
                    prostoe = false; // значит, не простое
                    break; // можно остановиться
                }
            }

            if (prostoe)
                Console.Write(n + " "); // выводим простое число
        }

        Console.WriteLine("\nГотово!");
    }
