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
try
{
    Random random = new Random();
    string[] mas = new string[5];
    Console.Write("Массив: ");
    for (int i = 0; i < mas.Length; i++)
    {
        mas[i] = Convert.ToString(random.Next(10, 100), 2);
        Console.Write($"{mas[i]}   ");
    }
    Console.WriteLine();
    string D = Convert.ToString(random.Next(10, 100), 2);
    Console.WriteLine($"Заданное двоичное число D: {D}");
    int decimalD = Convert.ToInt32(D, 2);
    int index = 0;
    for (int i = 1; i < mas.Length; i++)
    {
        int currentVal = Convert.ToInt32(mas[i], 2);
        int maxVal = Convert.ToInt32(mas[index], 2);
        if (Math.Abs(currentVal - decimalD) > Math.Abs(maxVal - decimalD))
        {
            index = i;
        }
    }
    Console.WriteLine($"Наиболее удаленное значение: {mas[index]}; его индекс: {index}");
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}