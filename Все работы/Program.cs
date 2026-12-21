//Лабораторная работа №1. Линейные алгоритмы

// Арифметические выражения работа 1
////Console.Write("Введите ваше имя");
////string name = Console.ReadLine();//Console.ReadLine()- Читает строку с клавиатуры
////Console.WriteLine("Меня зовут "+name);
////Console.WriteLine("Меня зовут {0}",name);
//////Console.WriteLine($"Меня зовут {name}");

//Console.WriteLine("Введиите x");
//int x  = int.Parse(Console.ReadLine());
//Console.Write("Введите y");
//int y = Convert.ToInt32(Console.ReadLine());
//int s = x + y;
//Console.WriteLine($"{x}+{y}+{s}");

//float x = 3.7F;
//double y = Math.Pow(x, 7);
//Console.Write("Введите угол в градусах");
//double angle = double.Parse(Console.ReadLine());
//double y = Match.Sin(angle*Math.PI / 180);
//Console.WriteLine($"y={y={y:f2}");

//double number = double.Parse(Console.ReadLine());
//double y = Math.Exp(7 * number);
//Console.WriteLine($"y={y:f2}");


//Программирование линейных алгоритмов работа 1.1
//Console.Write("Введите a: ");
//double a = Convert.ToDouble(Console.ReadLine()); //Convert.ToDouble(...) Превращает строку в дробное число (double)
//Console.Write("Введите b: ");
//double b = Convert.ToDouble(Console.ReadLine());
//// сумма
//double s = a + b;
//// разность
//double d = a - b;
//// произведение
//double p = a * b;
//// частное
//double q = a / b;  
//Console.WriteLine("Сумма = " + s);
//Console.WriteLine("Разность = " + d);
//Console.WriteLine("Произведение = " + p);
//Console.WriteLine("Частное = " + q);
//Console.ReadKey();// Чтобы окно консоли не закрывалось сразу


//Целочисленная арифметика работа 1.2
//try
//{
//    Console.Write("Введите номер квартиры (от 1 до 15):");
//    int y = int.Parse(Console.ReadLine());//int.Parse()- превращает строку в целое число 
//    int n = y / (15 / 5);
//    Console.WriteLine($"Номер этажа: {n} ");//{n} подставляется значение переменной n.(результат короче)
//}
//catch (Exception ex) //try и catch - зацита от ошибок ввода (и еще (Exception ex)-ловит любую ошибку)
//{
//    Console.WriteLine(ex.Message);//ex.Message- это текст ошибки
//}


//Лабораторной работы №2. Разветвляющиеся алгоритмы

//Логические выражения 1.3
//Console.Write("X = "); int X = int.Parse(Console.ReadLine());         //int- целое число
//Console.Write("Y = "); int Y = int.Parse(Console.ReadLine());         //bool-правда или ложь
//Console.Write("Z = "); int Z = int.Parse(Console.ReadLine());         //res — имя переменной
//bool A = X % 5 == 0;// X кратно 5                                     //bool res- которая может хранить только true или false, и положи в неё то, что справа
//bool B = Y % 5 == 0;// Y кратно 5
//bool C = Z % 5 == 0;// Z кратно 5
//// ровно одно кратно 5
//bool res = (A && !B && !C) || (!A && B && !C) || (!A && !B && C);                       //(A && !B && !C)- A истинно, а B и C ложны - только X кратно 5
//Console.WriteLine(res ? "Да" : "Нет"); //выполняется ли условие?                        //(!A && B && !C)- B истинно, а A и C ложны - только Y кратно 5 
//(!A && !B && C)- C истинно, а A и B ложны -только Z кратно 5

//Условные операторы 1.4
//try
//{
//    Console.Write("Введите сторону a: ");
//    int a = int.Parse(Console.ReadLine()); //int.Parse- превращает строку в число
//    Console.Write("Введите сторону b: "); 
//    int b = int.Parse(Console.ReadLine());                             //&& — это И
//    Console.Write("Введите сторону c: ");
//    int c = int.Parse(Console.ReadLine());
//    bool canBuild = (a + b > c) && (a + c > b) && (b + c > a);         //a + b > c — c не слишком длинная
//    if (canBuild)                                                      //a + c > b — b не слишком длинная
//        Console.WriteLine("Треугольник построить можно");              //b + c > a — a не слишком длинная
//    else
//        Console.WriteLine("Треугольник построить нельзя");             //canBuild — это переменная типа bool, в неё кладётся ответ: true (треугольник возможен) или false (невозможен).
//}
//catch (Exception ex)                                                   // if- "Если" canBuild равно true — выполни первую строчк
//{
//    Console.WriteLine(ex.Message);
//}

//Оператор выбора 1.5
//Console.WriteLine("Введите x:");
//double x = double.Parse(Console.ReadLine());// дабл-число с дробью
//double a1 = 0.1; //double — тип для дробных чисел
//double b1 = 0.5;
//double z1 = Math.Exp(2.5 * a1 * x);//Exp — экспонент (Это e в степени)
//double y1;
//double porog1 = Math.Pow(b1, 2.5); //Math.Pow(b1, 2.5) там, где b в степени 2.5 (обычная степень).
//if (x <= a1) //если //условие
//{
//    y1 = 3.5 * Math.Pow(Math.Sin(Math.Pow(b1 * x + z1, 3)), 2) - Math.Exp(3.5 * a1);//Формула (вычисление)//Math.Pow(..., 3)-возводим в степень 3
//}
//else if (x <= porog1)//условие //Иначе, если
//{
//    y1 = Math.Log(a1 + Math.Pow(b1, 3) * x) + a1;//Pow — основание любое, ты пишешь сам (2, 5, b, a...).
//}
//else //Иначе //условие
//{
//    y1 = Math.Pow(Math.Cos(Math.Pow(a1, b1) + x * z1), 2) + a1 * a1;//Math.Pow(a1, b1) — это a^b (a в степени b).Math.Pow(.., 2) — квадрат- cos^2.
//}
//Console.WriteLine("Вариант 1: a=0.1, b=0.5, z=" + z1); //Знак + склеивает текст и число. Например, если z1 = 1.28, напечатается
//Console.WriteLine("y = " + y1);
//Console.WriteLine();
////2
//double a2 = 1.2;//дабл-число с дробью
//double b2 = 2.5;
//double z2 = Math.Exp(2.5 * a2 * x);//Exp — экспонент (Это e в степени)
//double y2;
//double porog2 = Math.Pow(b2, 2.5);
////else if срабатывает только если первый if был ложным
//if (x <= a2) //x ≤ a - первая формула
//{
//    y2 = 3.5 * Math.Pow(Math.Sin(b2 * x + z2), 3) - Math.Exp(3.5 * a2);
//}
//else if (x <= porog2) //сюда попадаем, только если x > a уже верно
//{
//    y2 = Math.Log(a2 + Math.Pow(b2, 3) * x) + a2;//Math.Log()-это ln (натуральный логарифм).
//}
//else //ни одно не подошло
//{
//    y2 = Math.Pow(Math.Cos(Math.Pow(a2, b2) + x * z2), 2) + a2 * a2;
//}
//Console.WriteLine("Вариант 2: a=1.2, b=2.5, z=" + z2);
//Console.WriteLine("y = " + y2);
//Console.WriteLine();
////3
//double a3 = 2.5;//дабл-число с дробью
//double b3 = 1.2;
//double z3 = Math.Exp(2.5 * a3 * x);//Exp — экспонент (Это e в степени)
//double y3;
//double porog3 = Math.Pow(b3, 2.5);//
//if (x <= a3)
//{
//    y3 = 3.5 * Math.Pow(Math.Sin(b3 * x + z3), 3) - Math.Exp(3.5 * a3);
//}
//else if (x <= porog3)
//{
//    y3 = Math.Log(a3 + Math.Pow(b3, 3) * x) + a3;
//}
//else
//{
//    y3 = Math.Pow(Math.Cos(Math.Pow(a3, b3) + x * z3), 2) + a3 * a3;
//}
//Console.WriteLine("Вариант 3: a=2.5, b=1.2, z=" + z3);
//Console.WriteLine("y = " + y3);


//Лабораторной работы № 3. Программирования циклических алгоритмов.

//Операторы цикла с предусловием и постусловием 1.6
//try
//{
//    Random random = new Random();//Random-генератор случайных чисел
//    string[] mas = new string[5];//string[]-массив строк (mas-имя массива) и массив из 5 элементов
//    Console.Write("Массив: ");
//    for (int i = 0; i < mas.Length; i++)
//    {
//        mas[i] = Convert.ToString(random.Next(10, 100), 2);//Convert.ToString(..., 2)-переводит число в двоичную систему (2- основание)
//        Console.Write($"{mas[i]}   ");//кладёт двоичную строку в i-й элемент массива
//    }
//    Console.WriteLine();
//    string D = Convert.ToString(random.Next(10, 100), 2);//random.Next(10, 100)-случайное число от 10 до 99 (в десятичной системе)//Convert.ToString(..., 2)-переводим в двоичную систему
//    Console.WriteLine($"Заданное двоичное число D: {D}");//D- заданное двоичное число (строка)
//    int decimalD = Convert.ToInt32(D, 2);//decimalD (число) — чтобы с ним считать (находить разность).//Convert.ToInt32(D, 2) — перевод из двоичной в десятичную.
//    int index = 0;
//    for (int i = 1; i < mas.Length; i++)//int i = 0(счётчик начинается с 0)//mas.Length- длина массива = 5//for — это цикл (повторение)
//    {
//        int currentVal = Convert.ToInt32(mas[i], 2);//currentVal-текущий элемент в десятичной системе
//        int maxVal = Convert.ToInt32(mas[index], 2);// decimalD -D в десятичной системе (для расчётов)
//        if (Math.Abs(currentVal - decimalD) > Math.Abs(maxVal - decimalD))//maxVal-элемент по индексу index (текущий «рекордсмен»)//Math.Abs(...)-модуль числа (убирает минус)//for — это цикл (повторение)
//        {
//            index = i;//index-индекс текущего рекордсмена (самого далёкого элемента)//i- индекс элемента, который мы сейчас проверяем
//        }
//    }
//    Console.WriteLine($"Наиболее удаленное значение: {mas[index]}; его индекс: {index}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//Оператор цикла for 1.7
//try
//{
//    Console.Write("Введите D (> 0): ");
//    double D = double.Parse(Console.ReadLine());//double.Parse(...) — превращаем строку в число
//    double A1 = 1;
//    double A2 = 2;
//    int N = 3;//N — номер текущего члена (начинаем с 3, потому что A1 и A2 уже заданы)
//    double AN;//AN — здесь будем хранить вычисленный член последовательности  
//    while (true)  // бесконечный цикл (выйдем через break) (повторяем, пока не скажем break)
//    {
//        AN = (A1 + A2) / 2;
//        if (Math.Abs(AN - A2) < D)//модуль разности
//        {
//            break;//(прервать)выходим из цикла, если условие выполнилось
//        }
//        A1 = A2;  // старое A(N-1) становится A(N-2)
//        A2 = AN;  // текущее AN становится A(N-1) для следующего шага
//        N++;      // переходим к следующему номеру(увеличиваем номер на 1)
//    }
//    Console.WriteLine($"K = {N}");
//    Console.WriteLine($"A(K-1) = A({N - 1}) = {A2}");
//    Console.WriteLine($"A(K) = A({N}) = {AN}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//Вычисление бесконечных сумм 1.8
//try
//{
//    Console.Write("Введите x: ");
//    double x = double.Parse(Console.ReadLine());//x — число, которое подставляем в ряд (может быть дробным, поэтому double)
//    Console.Write("Введите количество членов n: ");
//    int n = int.Parse(Console.ReadLine());//количество членов ряда//int.Parse- Превращает текст в целое число
//    double S = 0;   // сумма (сюда будем складывать члены)
//    double a = 1;   // первый член ряда (a₀ = 1)
//    int k = 0;      // номер текущего члена (начинаем с 0)
//    while (k < n)
//    {
//        S = S + a;// добавляем текущий член к сумме
//        k = k + 1;
//        a = a * (2 * x) / k;// считаем следующий член по формуле
//    }
//    Console.WriteLine($"Сумма {n} членов ряда = {S}");
//    Console.WriteLine($"Для проверки: e^(2x) = {Math.Exp(2 * x)}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//Табулирование функций 1.9
//try
//{
//    double xStart = 1.1;//xStart-с какого x начинаем 
//    double xEnd = 2.9;
//    double step = 0.2;//шаг- на сколько увеличиваем x каждый раз 
//    Console.WriteLine("Табулирование функции y = x^3 - 6x^2 + 2");
//    Console.WriteLine("=========================================");
//    Console.WriteLine($"{"x",10} | {"y",10}");
//    Console.WriteLine("-----------------------------------------");
//    // Цикл табулирования
//    double x = xStart;
//    while (x <= xEnd + 0.001)
//    {
//        double y = Math.Pow(x, 3) - 6 * Math.Pow(x, 2) + 2;
//        Console.WriteLine($"{x,10:F2} | {y,10:F4}");//Буква F (фиксированный). Цифра после- сколько знаков после запятой показать.
//        x = x + step;//Это увеличение x на шаг- переход к следующей точке.
//    }
//    Console.WriteLine();
//    Console.WriteLine("График функции:");
//    Console.WriteLine();
//    // Вызов метода построения графика
//    DrawGraph(xStart, xEnd);// DrawGraph — это имя работника
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}
//    static void DrawGraph(double xStart, double xEnd)// void- означает, что метод ничего не возвращает в ответ. 
//    {
//         // Ищем минимум и максимум y
//        double yMin = double.MaxValue;
//        double yMax = double.MinValue;
//        double x = xStart;
//        while (x <= xEnd + 0.001)
//        {
//            double y = Math.Pow(x, 3) - 6 * Math.Pow(x, 2) + 2;
//            if (y < yMin) yMin = y;
//            if (y > yMax) yMax = y;
//            x += 0.2;
//        }

//        int height = 20;// высота графика в строках (20 строк)
//        int width = 40;// ширина графика в символах (40 столбцов)
//    for (int row = height; row >= 0; row--)
//        {

//            double yVal = yMin + (yMax - yMin) * row / height;//row — ряд, в котором ты сейчас (сверху вниз).
//            string line = "";//string- тип данных (текст)//string line = ""; — это и есть «взять чистый лист»
//        for (int col = 0; col <= width; col++)//col — столбец, в котором ты сейчас (слева направо).//col <= width- доля столбца 
//        {
//                double xCur = xStart + (xEnd - xStart) * col / width;//(xEnd - xStart) длина всего интервала (2.9 − 1.1 = 1.8)
//            double y = Math.Pow(xCur, 3) - 6 * Math.Pow(xCur, 2) + 2;

//                double yRowMin = yMin + (yMax - yMin) * (row - 0.5) / height;
//                double yRowMax = yMin + (yMax - yMin) * (row + 0.5) / height;

//                if (y >= yRowMin && y <= yRowMax)//yRowMin — нижняя граница полоски//yRowMax — верхняя граница полоски
//                line += "*";
//                else
//                    line += " ";
//            }

//            Console.WriteLine($"{yVal,8:F2} | {line}");
//        }

//        // Ось X
//        Console.WriteLine($"{"",8} +{new string('-', width)}");
//        Console.WriteLine($"{"",8}  {xStart:F1}{new string(' ', width - 10)}{xEnd:F1}");
//    }

//  Лабораторная работа №4 Массивы
//Одномерные массивы 2.0
//try
//{
//    int[] mas = new int[17]; //int[] — массив целых чисел //mas — имя массива//[17] — размер (17 элементов, индексы от 0 до 16)
//    Console.WriteLine("Введите 17 целых чисел:");
//    for (int i = 0; i < mas.Length; i++) //mas.Length- длина массива = 17//for- повтори
//    {
//        Console.Write($"mas[{i}] = ");
//        mas[i] = int.Parse(Console.ReadLine());//mas[i]- i-й элемент массива//int.Parse(...)-превращяет введенный текст в число
//    }
//    double sumPos = 0;   // сумма положительных (double, т.к. среднее будет дробным)
//    int countPos = 0;    // количество положительных
//    for (int i = 0; i < mas.Length; i++)//for- повтори
//    {
//        if (mas[i] > 0) //mas[i] > 0 -проверка: число положительное?
//        {
//            sumPos += mas[i];    // прибавляем к сумме
//            countPos++;          // увеличиваем счётчик
//        }
//    }
//    double srednee = sumPos / countPos;//sumPos — сумма всех положительных (3 + 5 + 7 = 15)// countPos — их количество (например, 3) 
//    Console.WriteLine($"Среднее арифметическое положительных: {srednee:F2}");//srednee = 15 / 3 = 5.0
//    double sumBig = 0;   // сумма подходящих элементов
//    int countBig = 0;    // их количество
//    for (int i = 0; i < mas.Length; i++)
//    {
//        if (Math.Abs(mas[i]) > srednee)   // |mas[i]| >(> srednee)-больше среднего?//Math.Abs(mas[i])-модуль числа (убирает минус)
//        {
//            sumBig += mas[i];    // прибавляем сам элемент (со знаком!) к сумме
//            countBig++;          // увеличиваем счётчик(считаем количество)
//        }
//    }
//    Console.WriteLine($"Количество элементов: {countBig}");
//    Console.WriteLine($"Их сумма: {sumBig}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//Двумерные массивы 2.1
//try
//{
//    Console.Write("Введите количество строк N: ");
//    int N = int.Parse(Console.ReadLine());//превращает его в настоящее целое число
//    Console.Write("Введите количество столбцов M: ");//int — тип коробки (только для целых чисел).//N — имя коробки(строка)//= — положить результат внутрь.
//    int M = int.Parse(Console.ReadLine());//для столбцов//new- создать новый массив
//    int[,] matrix = new int[N, M];//int[,]- двумерный массив целых чисел (две запятые в скобках = 2 измерения)//[N, M]-N строк и M столбцов
//    Console.WriteLine("Введите элементы матрицы:");//matrix-имя массива
//    for (int i = 0; i < N; i++)// i — номер строки
//    {
//        for (int j = 0; j < M; j++)// j — номер столбца// for- для или повторить N раз//i = 1 (первый раз)
//        {
//            Console.Write($"matrix[{i},{j}] = ");// Console.Write - выводит текст на экран без перехода на новую строку 
//            matrix[i, j] = int.Parse(Console.ReadLine());// matrix[i, j]- число 7 кладётся в ячейку матрицы с адресом (i, j).
//        }                         //matrix[i, j]- Это обращение к конкретной ячейке двумерного массива.
//    }
//    Console.WriteLine("\nМатрица:");// (\n)- чтобы пропустить одну строку(короче для красоты)
//    for (int i = 0; i < N; i++)//Внешний (i) — идёт по строкам (0, 1, 2, ..., N-1)
//    {
//        for (int j = 0; j < M; j++)//Внутренний (j) — идёт по столбцам (0, 1, 2, ..., M-1)//for- повтори
//        {
//            Console.Write($"{matrix[i, j],4}");//:4 — выделяет под каждое число 4 символа, чтобы таблица была ровной.
//        }
//        Console.WriteLine();
//    }
//    int minCount = M + 1;   // минимальное количество (начинаем с большого числа)
//    int minRow = 0;         // номер строки с минимумом
//    for (int i = 0; i < N; i++)
//    {
//        int count = 0;  // счётчик одинаковых элементов в строке i
//        for (int j = 0; j < M; j++)//for- повтори
//        {
//            for (int k = 0; k < M; k++)//k- ищем такой же элемент в другом столбце той же строки
//            { 
//                if (j != k && matrix[i, j] == matrix[i, k])//j != k — не сравниваем элемент сам с собой//matrix[i, j] == matrix[i, k] — элементы равны
//                {
//                    count++;  // нашли пару — увеличиваем счётчик
//                    break;    // переходим к следующему j (не считаем дважды)
//                }
//            }
//        }
//        Console.WriteLine($"Строка {i}: одинаковых элементов = {count}");
//        if (count < minCount)//В этой строке одинаковых элементов меньше, чем в предыдущем рекорде?
//        {
//            minCount = count;//count- сколько одинаковых в текущей строке//minCount- сколько одинаковых в лучшей (минимальной) строке, которую мы нашли раньше
//            minRow = i;//номер этой лучшей строки//minCount = count-запоминаем новое минимальное значение
//        }
//    }
//    Console.WriteLine($"\nСтрока с минимальным числом одинаковых элементов: {minRow}");
//    Console.WriteLine($"Количество одинаковых элементов в ней: {minCount}");
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);//ex.Message- текст ошибки
//}


//Тема №5 Работа со строками

//Строковый тип данных 2.2
//try
//{
//    Console.Write("Введите строку: ");//s = Console.ReadLine()- "привет мир" → s = "привет мир".
//    string s = Console.ReadLine();//string — это тип данных для текста (строки)//string — это много символов подряд.
//    string result = "";//"" — это пустая строка (ноль символов)
//    for (int i = 0; i < s.Length; i++)// s.Length- длина строки//i++ - переходим к следующему символу//// идём по каждому символу строки//for- повтори
//    {
//        if (s[i] != ' ')// если символ НЕ пробел
//        {
//            result += s[i];// приклеиваем его к результату
//        }
//        else if (i == 0 || s[i - 1] != ' ') // иначе, если это первый символ ИЛИ перед ним не пробел
//        {
//            result += ' ';// приклеиваем ОДИН пробел// ||-(ИЛИ)
//        }          
//    }
//    Console.WriteLine("Результат: " + result);//В коде знак + — это и есть твоя рука, которая дописывает переменную result после слова "Результат: ".

//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//Символьный тип данных 2.3
//try
//{
//    Console.Write("Введите английские слова через пробел: ");
//    string input = Console.ReadLine();//string input- Переменная типа текст с именем input//Console.ReadLine()-Читает то, что ты напечатала, как строку.
//    string[] words = input.Split(' ');//string[]- массив строк (каждый элемент — одно слово).//words- имя массива//input.Split(' ')- разрезает строку по пробелам
//    Array.Sort(words);//отсортировать массив//Array-содержит готовые функции для работы с массивами(класс помощник)
//    Console.WriteLine("Слова по алфавиту:");//Печатает подсказку на экране (без перехода на новую строку).
//    for (int i = 0; i < words.Length; i++)//words.Length-(тип int) количество слов//for- повтори
//    {
//        Console.Write(words[i] + " ");  //words[i]- i-е слово//i -счётчик цикла (индекс)
//    }
//    Console.WriteLine();  
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//методы и библиотеки №6
//на гитхабе

//Структуры и перечесление №7

//Структуры 2.4
//struct Train//создаём свой тип данных "Поезд"
//{
//    public int number;// номер поезда
//    public string arrivalStation;// пункт прибытия
//    public DateTime arrivalTime;// время прибытия//DateTime.Parse(...) — превращает текст, введённый пользователем (например, "08:30"), в настоящее значение даты-времени, с которым можно работать математически.
//    public string departureStation;// пункт отбытия//string — это буквы, слова, предложения или любые другие символы.
//    public DateTime departureTime; // время отбытия
//    public void Print()//«Создай открытую команду "Напечатать", которая просто выводит информацию на экран и ничего не требует взамен».
//    {
//        Console.WriteLine($"№ поезда: {number}");
//        Console.WriteLine($"  Прибытие:  {arrivalStation}, {arrivalTime:HH:mm}");
//        Console.WriteLine($"  Отбытие:   {departureStation}, {departureTime:HH:mm}");
//        TimeSpan diff = departureTime - arrivalTime;//(Время отбытия) МИНУС (Время прибытия) = (Сколько поезд был в пути)//arrivalTime (прибытие) = 08:00//departureTime (отбытие) = 16:30
//        Console.WriteLine($"  В пути:    {diff.Hours} ч {diff.Minutes} мин");//diff — это как электронные часы. diff.Hours показывает цифры до двоеточия
//    }
//}

//try//«Попробуй выполнить код».
//{
//    Console.Write("Сколько поездов вводить? ");
//    int n = int.Parse(Console.ReadLine()!);

//    Train[] trains = new Train[n];//Train[]- массив структур типа Train//new Train[n]- создать n "анкет"

//    // Заполнение массива структур
//    for (int i = 0; i < trains.Length; i++)
//    {
//        Console.WriteLine($"\n--- Поезд №{i + 1} ---");
//        Console.Write("Номер поезда: ");
//        trains[i].number = int.Parse(Console.ReadLine()!);
//        Console.Write("Пункт прибытия: ");
//        trains[i].arrivalStation = Console.ReadLine()!;
//        Console.Write("Время прибытия (HH:mm): ");
//        trains[i].arrivalTime = DateTime.Parse(Console.ReadLine()!);
//        Console.Write("Пункт отбытия: ");
//        trains[i].departureStation = Console.ReadLine()!;//Прочитай то, что я напечатаю на клавиатуре, и запиши это в поле "Станция отбытия" для i-го поезда»
//        Console.Write("Время отбытия (HH:mm): ");
//        trains[i].departureTime = DateTime.Parse(Console.ReadLine()!);//.departureTime — находим в ней графу «Время отбытия».    
//    }                                                                      //DateTime.Parse- Он берёт текст "16:30" и превращает его в настоящий объект времени (DateTime
//Console.ReadLine() — ты диктуешь время диспетчеру: "Шестнадцать тридцать".
//    // Порог: 7 часов 20 минут
//    TimeSpan threshold = new TimeSpan(7, 20, 0);
//    Console.WriteLine("\n=== Поезда в пути больше 7 ч 20 мин ===");
//    bool found = false;
//    for (int i = 0; i < trains.Length; i++)
//    {
//        // Считаем время в пути через TimeSpan
//        TimeSpan travelTime = trains[i].departureTime - trains[i].arrivalTime;//trains[i].departureTime — время, когда поезд отбыл (например, 16:30).
//        // Если поезд едет через полночь — добавляем сутки                 trains[i].arrivalTime — время, когда поезд прибыл (например, 08:00).
//        if (travelTime < TimeSpan.Zero)
//        {
//            travelTime = travelTime.Add(new TimeSpan(24, 0, 0));//travelTime — имя переменной куда мы кладём этот отрезок.
//        }                                            // .Add(...)- Это команда «прибавить». Она берёт то, что в скобках (24 часа), и складывает с переменной travelTime.
//«Посчитай (travelTime + 24 часа) и положи этот новый результат обратно в переменную travelTime».
//        if (travelTime > threshold)//Если время в пути больше, чем 7 часов 20 минут (наш порог)
//        {
//            trains[i].Print();
//            found = true;//Хотя бы один подходящий поезд найден
//        }
//    }

//    if (!found)//Если галочка НЕ стоит
//    {
//        Console.WriteLine("Таких поездов нет.");
//    }
//}
//catch (Exception ex)
//{
//    Console.WriteLine(ex.Message);
//}

//Лабораторная работа №8. Работа с датой и временем.
//DateTime dateNow = DateTime.Now;// DateTime.Now — это как посмотреть на настенные часы и записать, сколько сейчас времени
//Console.WriteLine($"Текущая дата: {dateNow}");//DateTime dateNow-Создаём переменную типа «дата и время»
//Console.WriteLine(new string('-', 40));//Создаёт строку из 40 символов - — это просто разделитель --//($"..") Интерполированная строка — вместо {dateNow} подставится значение переменной
//Console.WriteLine($"Текущая дата: {dateNow}");
//Console.WriteLine(new string('-', 40));
//string[] fullNames = { "Иванов Иван Иванович", "Петрова Анна Сергеевна", "Сидоров Петр Алексеевич" };
//char[] genders = { 'м', 'ж', 'м' };
//DateTime[] birthDates = { DateTime.Parse("1955-05-20"), DateTime.Parse("1960-08-15"), DateTime.Parse("1990-01-01") };
//DateTime[] hireDates = { DateTime.Parse("1985-10-10"), DateTime.Parse("1990-03-01"), DateTime.Parse("2015-06-15") };

//Console.WriteLine(" Возраст и стаж в днях ");//DateTime.Parse("1955-05-20") превращает текст в дату, с которой можно работать (складывать, вычитать).
//for (int i = 0; i < fullNames.Length; i++)//Вычисление возраста и стажа////i = 0 — начинаем с первого сотрудника
//{                              ////i < fullNames.Length — пока не дойдём до конца (Length = 3)
//    int age = dateNow.Year - birthDates[i].Year;//Просто вычитаем год рождения из текущего годаНапример: 2026 - 1955 = 71
//   Проверка дн рождения
//    if (dateNow < birthDates[i].AddYears(age))//birthDates[i].AddYears(age) — берём дату рождения и прибавляем к ней вычисленный возраст
//    {      //Пример: Иванов родился 20.05.1955. Сегодня 21.12.2026.//Если сегодня меньше этой даты → день рождения ещё не наступил → уменьшаем возраст на 1
//        age--;// уменьшаем на 1, если день рождения ещё не наступил
//    }
//Пример: Иванов принят 10.10.1985. Сегодня 21.12.2026.
//    TimeSpan diff = dateNow - hireDates[i];//TimeSpan — это разница между двумя датами (промежуток времени)////hireDates[i] — это дата, когда сотрудника приняли на работу
//    int daysWorked = diff.Days;//берёт количество дней из разницы между двумя датами и сохраняет его в переменную daysWorked//.Days — берём из этого промежутка количество дней
//    Console.WriteLine($"Сотрудник: {fullNames[i]}");//Выведи на экран слово "Сотрудник:", а следом подставь имя сотрудника под номером i из нашего списка»
//    Console.WriteLine($"  Дата рождения: {birthDates[i]:dd.MM.yyyy} (Возраст: {age} лет)");//Программа видит $"..." и понимает, что нужно искать фигурные скобки.
//Console.WriteLine(" Возраст и стаж в днях ");
//for (int i = 0; i < fullNames.Length; i++)
//{
//    int age = dateNow.Year - birthDates[i].Year;
//    if (dateNow < birthDates[i].AddYears(age))
//    {
//        age--;
//    }
//    TimeSpan diff = dateNow - hireDates[i];
//    int daysWorked = diff.Days;
//    Console.WriteLine($"Сотрудник: {fullNames[i]}");
//    Console.WriteLine($"  Дата рождения: {birthDates[i]:dd.MM.yyyy} (Возраст: {age} лет)");
//    Console.WriteLine($"  Дата приема: {hireDates[i]:dd.MM.yyyy} (Отработано дней: {daysWorked})");
//    Console.WriteLine();
//}
//Console.WriteLine(new string('-', 40));
//Console.WriteLine(" Пенсионеры со стажем > 30 лет ");

//for (int i = 0; i < fullNames.Length; i++)//for Цикл — повторяет одно и то же действие несколько раз
//{      //int i = 0- Создаём счётчик i, начинаем с 0 (первый сотрудник)//i < fullNames.Length- Пока i меньше количества сотрудников (3), продолжаем
//    int age = dateNow.Year - birthDates[i].Year;//dateNow.Year = 2026 (текущий год)//birthDates[i].Year = 1955 (год рождения)
//    if (dateNow < birthDates[i].AddYears(age)) age--;//age = 2026 - 1955 = 71// (dateNow < birthDates[i].AddYears(age))-сегодняшняя дата меньше даты дня рождения?
//    bool isOver30Years = hireDates[i].AddYears(30) < dateNow;//age-- НЕ выполняется//bool isOver30Years-Создаём переменную, которая будет хранить true (да) или false (нет)
//      (genders[i] == 'м' && age >= 60)//genders[i] == 'м' — пол мужской? -Мужчина-пенсионер//&& — И (оба условия должны быть true)//age >= 60 — возраст 60 лет или больше?
//    bool isPensioner = (genders[i] == 'м' && age >= 60) || (genders[i] == 'ж' && age >= 55);//hireDates[i]-Берём дату, когда сотрудника приняли на работу
//if (isPensioner && isOver30Years)//.AddYears(30)они выполняются только тогда, когда сотрудник — пенсионер И работает больше 30 лет.
//    if (isPensioner && isOver30Years)//.AddYears(30)- Прибавляем к этой дате 30 лет//(genders[i] == 'м' && age >= 60) || (genders[i] == 'ж' && age >= 55) человек пенсионер, если он ИЛИ мужчина 60+ ИЛИ женщина 55+.
//    {                     ////(genders[i] == 'м' && age >= 60) || (genders[i] == 'ж' && age >= 55) человек пенсионер, если он, ИЛИ мужчина 60+ ИЛИ женщина 55+.
//        Console.WriteLine($"Найден: {fullNames[i]}");//fullNames[i] - Подставляет ФИО сотрудника под номером i//($"- можно вставлять переменные в {}
//        Console.WriteLine($"  Пол: {genders[i]}, Возраст: {age}, Стаж > 30 лет. Принят: {hireDates[i]:dd.MM.yyyy}");//hireDates[i]- Массив (список) дат приёма сотрудников на работу
//    }
//}
//Console.ReadLine();//Прочитать строку, которую введёт пользователь

//Лабораторная работа №9. Классы и объекты.
//гитхаб Lad9Data

//Лабораторная работа №10. Наследование от простых классов.
//using System;   // библиотека для Console

//namespace Lab12  
//{
//    class Coin
//    {
//        public int nominal;   // поле 1: номинал монеты (1, 2, 5, 10..)
//        public int count;     // поле 2: количество монет
//        // Конструктор — заполняет поля при создании объекта
//        public Coin(int n, int c)//Два параметра, которые передаём при создании//public- Можно вызывать снаружи
//        {
//            nominal = n; //Записываем параметр n в поле nominal
//            count = c;//Записываем параметр c в поле count
//        }
//        // Функция обработки из табл. 10.1: сумма монет = номинал * количество
//        public virtual int Sum()//virtual-Потомок может переопределить этот метод (заменить формулу)//Sum() — вычисляет сумму//Sum() = 5 × 10 = 50 грн
//        {
//            return nominal * count;//Умножает номинал на количество и возвращает результат.
//        }
//        // Вывод информации об объекте
//        public virtual void Show()//Show() — выводит информацию
//        {
//            Console.WriteLine("Монета: номинал " + nominal + " грн, количество " + count);//Склеивает текст и значения полей через +.
//            Console.WriteLine("  Сумма монет = " + Sum() + " грн");//Sum() — вызывает метод Sum(), который считает nominal * count
//        }
//    }   // ← закрываем родителя
//    // : Coin — наследует поля и методы родителя (отношение is-a)
//    class DollarCoin : Coin//Это объявление класса-потомка- строка, которая говорит: «DollarCoin наследует всё от Coin».
//    {////class DollarCoin : Coin — это наследование: потомок берёт у родителя всё (кроме конструктора) и добавляет своё.
        
//        public double rateUSD;   // поле потомка: стоимость 1 $ в гривне

//        // Конструктор потомка: 3 параметра
//        // : base(n, c) — первые 2 передаём в конструктор РОДИТЕЛЯ
//        public DollarCoin(int n, int c, double r) : base(n, c)//: base(n, c) — это как эстафета: «Родитель, возьми n и c, заполни свои поля, а r я сам обработаю».
//        {
//            rateUSD = (r <= 0) ? 1 : r;   // защита от деления на ноль.
//        }

//        // Функция обработки из табл. 11.4: стоимость монет в ЦЕНТАХ
//        // Логика: сумма_в_грн / курс_грн_за_$ = доллары; *100 = центы
//        public double Cents()
//        {
//            return Sum() / rateUSD * 100;   // Sum() берём у родителя
//        }

//        // override — переопределяем Show(), добавляем курс и центы
//        public override void Show()//void — означает «ничего не возвращать».
//        {
//            Console.WriteLine("Монета (долларовая): номинал " + nominal + " грн, количество " + count);
//            Console.WriteLine("  Сумма монет = " + Sum() + " грн");
//            Console.WriteLine("  Курс $ в грн: " + rateUSD.ToString("F2"));
//            Console.WriteLine("  Стоимость монет в центах: " + Cents().ToString("F2"));
//        }
//    }

   
//    class Program
//    {
//        static void Main(string[] args)//Это точка входа (кнопка «Старт») в любую консольную программу на C#.
//        {
//            Console.OutputEncoding = System.Text.Encoding.UTF8;//Настрой консоль так, чтобы она правильно отображала русский текст и спецсимволы.
//            Console.WriteLine("=== Класс-родитель (Coin) ===");
//            Console.Write("Номинал монеты: ");
//            int n1 = int.Parse(Console.ReadLine());     // читаем целое число
//            Console.Write("Количество монет: ");
//            int c1 = int.Parse(Console.ReadLine());

//            Coin coin = new Coin(n1, c1);   // вызов конструктора родителя//new Coin(n1, c1) — завод собирает объект по твоим введённым числам.
//            coin.Show();//сoin.Show() — объект распечатывает свой «паспорт» на экран.

//            Console.WriteLine("\n=== Класс-потомок (DollarCoin) ===");
//            Console.Write("Номинал монеты: ");
//            int n2 = int.Parse(Console.ReadLine());
//            Console.Write("Количество монет: ");
//            int c2 = int.Parse(Console.ReadLine());
//            Console.Write("Курс $ в грн: ");
//            double r2 = double.Parse(Console.ReadLine());   // читаем дробное число
//            DollarCoin dcoin = new DollarCoin(n2, c2, r2);   // конструктор потомка
//            dcoin.Show();
//            // Переменная типа родителя = объект потомка (это и есть is-a)
//            Console.WriteLine("\n=== Проверка наследования (is-a) ===");
//            Coin refCoin = new DollarCoin(10, 5, 40);   // потомок в переменной родителя
//            refCoin.Show();   // вызовется Show() ПОТОМКА (override) — полиморфизм

//            Console.ReadLine();
//        }
//    }
//}

//Лабораторная работа №11. Полиморфизмы методов класса
// гитхаб Lab11

