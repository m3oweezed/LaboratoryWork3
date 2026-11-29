using System.Diagnostics;

namespace Lab3 // var 4
{
    class Program
    {
        static private readonly double pi = Math.PI;
        static private Random _rand = new Random();

        static void PrintArray(int[] array)
        {
            if (array.Length > 10)
            {
                Console.WriteLine("\nМассивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                foreach (int i in array) Console.Write("{0} ", i);    
            }
        }

        static int ReadInt()
        {
            int value;
            while (!int.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Некорректное значение! Введите число заново: ");
            }

            return value;
        }

        public static double ReadDouble()
        {
            double value;
            while (!double.TryParse(Console.ReadLine(), out value))
            {
                Console.Write("Некорректное значение! Введите число заново: ");
            }

            return value;
        }

        static double? FunctionForGuess(double a, double b)
        {
            if (b <= 0)
            {
                Console.WriteLine("По ОДЗ b не должно быть меньше или равно нулю. Нет решений.");
                return null;
            }

            double aRad = a * (pi / 180);
            double logValue = Math.Log(Math.Pow(b, 4));
            if (logValue < 0 || double.IsInfinity(logValue))
            {
                Console.WriteLine("Ошибка. Значение под корнем меньше 0, решения не существует.");
                return null;
            }

            double c = Math.Pow(Math.Cos(pi), 7) + Math.Sqrt(logValue); // числитель
            double d = Math.Pow(Math.Sin((pi / 2) + aRad), 2); // знаменатель
            if (d == 0)
            {
                Console.WriteLine("Произошло деление на ноль, решения не существует.");
                return null;
            }

            return c / d;
        }

        static bool LogicGuess(double userAnswer, double targetAnswer)
        {
            return userAnswer == targetAnswer;
        }

        static void PlayGuessingGame(double targetAnswer)
        {
            int attemptsLeft = 3;
            bool isGuessed = false;
            Console.WriteLine(
                "Вычисления завершены! Попробуйте угадать ответ (округлённый до 2 знаков после запятой)\n");
            while (!isGuessed && attemptsLeft > 0)
            {
                Console.WriteLine("Осталось попыток: {0}/3", attemptsLeft);
                Console.Write("Введите ответ: ");
                double userGuess = ReadDouble();
                if (LogicGuess(userGuess, targetAnswer))
                {
                    isGuessed = true;
                    Console.WriteLine("\nВы угадали правильный ответ! (Ответ: {0})", targetAnswer);
                }
                else
                {
                    attemptsLeft--;
                    Console.WriteLine("Неправильный ответ! -1 попытка\n");
                }
            }

            if (!isGuessed)
            {
                Console.WriteLine("Вы проиграли!... Правильный ответ был {0}", targetAnswer);
            }

            Console.WriteLine("Для выхода в меню нажмите любую клавишу...");
            Console.ReadKey();
        }

        static void GuessAnswer()
        {
            double a, b;
            double? result;
            
            Console.WriteLine("Введите значение числа a: ");
            a = ReadDouble();
            Console.WriteLine("Введите значение числа b: ");
            b = ReadDouble();
            
            result = FunctionForGuess(a, b);
            if (result.HasValue)
            {
                result = Math.Round(result.Value, 2);
                PlayGuessingGame(result.Value);
            }
        }

        static void SimpleMathTest()
        {
            int guessedNums = 0, firstNum, secondNum, mathTestResult = 0;
            for (int i = 0; i < 3; i++)
            {
                firstNum = _rand.Next(10);
                secondNum = _rand.Next(10);
                switch (_rand.Next(0, 3))
                {
                    case 0:
                        mathTestResult = firstNum + secondNum;
                        Console.WriteLine($"Сколько будет {firstNum} + {secondNum}?");
                        Console.Write($"{firstNum} + {secondNum} = ");
                        break;
                    case 1:
                        mathTestResult = firstNum * secondNum;
                        Console.WriteLine($"Сколько будет {firstNum} * {secondNum}?");
                        Console.Write($"{firstNum} * {secondNum} = ");
                        break;
                    case 2:
                        Console.WriteLine($"Сколько будет {firstNum} - {secondNum}?");
                        Console.Write($"{firstNum} - {secondNum} = ");
                        mathTestResult = firstNum - secondNum;
                        break;
                }

                if (ReadInt() == mathTestResult)
                {
                    guessedNums++;
                }
            }

            Console.WriteLine("Количество правильных ответов: {0}/3", guessedNums);
            Console.WriteLine("Для выхода в меню нажмите на любую клавишу...");
            Console.ReadKey();
        }

        static void BubbleSort(int[] arraySortedByBubble)
        {
            int length = arraySortedByBubble.Length;
            int temp;
            bool isSwapped = false;
            for (int i = 0; i < length - 1; i++)
            {
                isSwapped = false;
                for (int j = 0; j < length - i - 1; j++)
                {
                    if (arraySortedByBubble[j] > arraySortedByBubble[j + 1])
                    {
                        temp = arraySortedByBubble[j + 1];
                        arraySortedByBubble[j + 1] = arraySortedByBubble[j];
                        arraySortedByBubble[j] = temp;
                        isSwapped = true;
                    }
                }
                if (!isSwapped) break;
            }
        }

        static void ShellSort(int[] arraySortedByShell)
        {
            int length = arraySortedByShell.Length;
            int temp;
            int j;
            for (int gap = length / 2; gap > 0; gap /= 2) // [8,3,5,7,1] -> [1,3,5,7,8] n = 5
            {
                for (int i = gap; i < length; i++)
                {
                    temp = arraySortedByShell[i];
                    for (j = i; j >= gap && arraySortedByShell[j - gap] > temp; j -= gap)
                    {
                        arraySortedByShell[j] = arraySortedByShell[j - gap];
                    }

                    arraySortedByShell[j] = temp;
                }
            }
        }

        public static int ReadLengthArray()
        {
            int length;
            Console.Write("Введите размерность массива: ");
            length = ReadInt();
            while (length <= 0)
            {
                Console.WriteLine("[Ошибка] Введено неверное значение размерности массива (равный нулю или меньше)");
                Console.Write("Введите размерность снова: ");
                length = ReadInt();
            }

            return length;
        }

        public static int[] InitArray(int[] arrayToInit)
        {
            for (int i = 0; i < arrayToInit.Length; i++)
            {
                arrayToInit[i] = _rand.Next(1, 100);
            }

            return arrayToInit;
        }

        public static int[] CreateArray(int lengthOfArray)
        {
            int[] arrayToCreate = new int[lengthOfArray];
            return InitArray(arrayToCreate);
        }

        public static int[] CloneArray(int[] arrayToClone)
        {
            return (int[])arrayToClone.Clone();
        }

        static void SortingArray()
        {
            Stopwatch timer = new Stopwatch();
            int lengthOfArrayToSort;
            int[] arrayToSort, arraySortedByShell, arraySortedByBubble;
            double timeSpentBubble, timeSpentShell, timeDifference;
            
            lengthOfArrayToSort = ReadLengthArray();
            arrayToSort = CreateArray(lengthOfArrayToSort);
            arraySortedByBubble = CloneArray(arrayToSort);
            arraySortedByShell = CloneArray(arrayToSort);
            
            timer.Restart();
            BubbleSort(arraySortedByBubble);
            timer.Stop();
            timeSpentBubble = timer.Elapsed.TotalMilliseconds;
            
            timer.Restart();
            ShellSort(arraySortedByShell);
            timer.Stop();
            timeSpentShell = timer.Elapsed.TotalMilliseconds;
            
            Console.Write("\nМассив до сортировки: ");
            PrintArray(arrayToSort);
            
            Console.Write("\nМассив после сортировки пузырьковым методом: ");
            PrintArray(arraySortedByBubble);
            Console.WriteLine($"\nВремя выполнения кода: {timeSpentBubble} мс");
            
            Console.Write("\nМассив после сортировки методом Шелла: ");
            PrintArray(arraySortedByShell);
            Console.WriteLine($"\nВремя выполнения кода: {timeSpentShell} мс");
            
            timeDifference = Math.Round(timeSpentBubble - timeSpentShell, 3);
            Console.Write("Разница по времени между пузырьковой сортировкой и сортировкой Шелла: ");
            Console.Write(timeDifference > 0 ? $"+{timeDifference}" : $"{timeDifference}");
            Console.WriteLine(" мс");
            
            Console.Write("\nДля выхода в меню нажмите на любую клавишу...");
            Console.ReadKey();
        }

        static bool QuitProgram()
        {
            Console.WriteLine("Вы точно хотите выйти? д/н");
            while (true)
            {
                switch (Console.ReadKey(true).KeyChar)
                {
                    default:
                        Console.WriteLine("[Ошибка] Введена неверная клавиша, отличная от д/н.");
                        Console.WriteLine("Для выхода из программы нажмите д, для отмены - н");
                        break;
                    case 'Д': case 'д': case 'Y': case 'y':
                        return true;
                    case 'Н': case 'н': case 'N': case 'n':
                        return false;
                }
            }
        }

        static void AboutAuthor()
        {
            Console.WriteLine("Программа создана Призимирским Евгением Павловичем");
            Console.WriteLine("Студент 1 курса ИВТ, группа 6101-090301D (1 подгруппа)");
            Console.WriteLine("=====================================================");
            Console.WriteLine("Для выхода в меню нажмите на любую клавишу...");
            Console.ReadKey();
        }

        static void Main(string[] args)
        {
            bool isRunning = true, exit;
            while (isRunning)
            {
                Console.WriteLine("Добро пожаловать в программу «Лабораторная работа №2»");
                Console.WriteLine("=====================================================");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Простой математический тест");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Об авторе");
                Console.WriteLine("5. Выход");
                Console.WriteLine("=====================================================");
                Console.Write("Выберите необходимый пункт меню: ");
                switch (Console.ReadKey(true).Key)
                {
                    case ConsoleKey.D1:
                        Console.Clear();
                        GuessAnswer();
                        break;
                    case ConsoleKey.D2:
                        Console.Clear();
                        SimpleMathTest();
                        break;
                    case ConsoleKey.D3:
                        Console.Clear();
                        SortingArray();
                        break;
                    case ConsoleKey.D4:
                        Console.Clear();
                        AboutAuthor();
                        break;
                    case ConsoleKey.D5:
                        Console.Clear();
                        isRunning = !QuitProgram();
                        break;
                    default:
                        Console.Clear();
                        Console.WriteLine("[Ошибка] Была введена неправильная клавиша");
                        Console.WriteLine("Для выхода в меню нажмите на любую клавишу...");
                        Console.ReadKey();
                        break;
                }

                Console.Clear();
            }
        }
    }
}