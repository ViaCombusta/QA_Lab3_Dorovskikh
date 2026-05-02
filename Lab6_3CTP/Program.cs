/**
 * \mainpage Структура проекта
 * 
 * \dot
 * digraph ProjectStructure {
 *     rankdir=TB;
 *     node [shape=record, style=filled];
 *     
 *     Fraction [label="Fraction", fillcolor=lightyellow];
 *     SignedFraction [label="SignedFraction", fillcolor=lightgreen];
 *     Element [label="Element", fillcolor=lightyellow];
 *     PreciousElement [label="PreciousElement", fillcolor=lightgreen];
 *     Product2 [label="Product2", fillcolor=lightcoral];
 *     
 *     Fraction -> SignedFraction;
 *     Element -> PreciousElement;
 *     PreciousElement -> Product2;
 *     Element -> Product2;
 * }
 * \enddot
 */
using System;

/// \brief Базовый класс для работы с обыкновенными дробями.
/// 
/// Класс Fraction представляет математическую дробь с целочисленным 
/// числителем и знаменателем. Предоставляет базовые операции для 
/// работы с дробями.
/// 
/// \image html poniatiie-obyknoviennoi-drobi_6.png "Пример дроби" width=300px
/// 
/// \remarks 
/// Класс поддерживает основные операции: инициализацию, ввод/вывод,
/// вычисление дробной части и сложение дробей. При создании дроби
/// автоматически проверяется знаменатель на равенство нулю.
/// 
/// \par Пример использования:
/// \code
/// Fraction f = new Fraction(3, 4);
/// f.Display(); // Выведет: 3/4
/// \endcode
public class Fraction
{
    protected int num;  ///< Числитель дроби
    protected int den;  ///< Знаменатель дроби (не может быть 0)

    /// \brief Конструктор по умолчанию.
    /// Инициализирует дробь значением 0/1.
    public Fraction() : this(0, 1) { }

    /// \brief Конструктор с параметрами.
    /// \param n Числитель дроби
    /// \param d Знаменатель дроби
    public Fraction(int n, int d) => Init(n, d);

    /// \brief Инициализация дроби новыми значениями.
    /// \param n Новый числитель
    /// \param d Новый знаменатель
    /// 
    /// \remarks 
    /// Если знаменатель равен 0, выводится предупреждение и 
    /// знаменатель автоматически заменяется на 1 для избежания 
    /// деления на ноль.
    public void Init(int n, int d)
    {
        // Проверка на деление на ноль - критическая ошибка
        if (d == 0)
        {
            Console.WriteLine("Предупреждение: знаменатель = 0 > заменён на 1.");
            d = 1;
        }
        num = n;
        den = d;
    }

    /// \brief Чтение дроби с консоли.
    /// 
    /// \remarks 
    /// Ожидается ввод двух целых чисел через пробел: 
    /// сначала числитель, затем знаменатель.
    /// Если введено только одно число, знаменатель по умолчанию = 1.
    public void Read()
    {
        Console.Write("Введите числитель и знаменатель: ");
        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        num = int.Parse(parts[0]);
        // Если знаменатель не указан, используем 1 по умолчанию
        den = parts.Length > 1 ? int.Parse(parts[1]) : 1;
        if (den == 0) { Console.WriteLine("Некорректный знаменатель → 1."); den = 1; }
    }

    /// \brief Виртуальный метод отображения дроби на консоли.
    /// 
    /// \remarks 
    /// Метод помечен как virtual для возможности переопределения 
    /// в производных классах (например, SignedFraction).
    /// Формат вывода: "числитель/знаменатель"
    public virtual void Display() => Console.Write($"{num}/{den}");

    /// \brief Вычисление дробной части числа.
    /// 
    /// \return Дробная часть значения дроби как double
    /// 
    /// \remarks 
    /// Дробная часть вычисляется по формуле:
    /// \f[
    ///   frac(x) = x - \lfloor |x| \rfloor \cdot \text{sign}(x)
    /// \f]
    /// где x = num/den - значение дроби.
    /// 
    /// Для отрицательных дробей дробная часть также отрицательна.
    public virtual double FractionPart()
    {
        // Защита от деления на ноль
        if (den == 0) return 0.0;

        // Вычисляем действительное значение дроби
        double value = (double)num / den;

        // Вычисляем дробную часть с учётом знака
        // Math.Floor(Math.Abs(value)) - целая часть по модулю
        // Math.Sign(value) - восстанавливаем знак
        return value - Math.Floor(Math.Abs(value)) * Math.Sign(value);
    }

    /// \brief Сложение двух дробей.
    /// \param a Первая дробь
    /// \param b Вторая дробь
    /// \return Новая дробь, равная сумме a + b
    /// 
    /// \remarks 
    /// Сложение выполняется по правилу:
    /// \f[
    ///   \frac{a_{num}}{a_{den}} + \frac{b_{num}}{b_{den}} = 
    ///   \frac{a_{num} \cdot b_{den} + b_{num} \cdot a_{den}}{a_{den} \cdot b_{den}}
    /// \f]
    public Fraction Add(Fraction a, Fraction b)
    {
        Fraction res = new Fraction();
        // Приводим к общему знаменателю и складываем числители
        res.Init(a.num * b.den + b.num * a.den, a.den * b.den);
        return res;
    }

    /// \brief Получение числителя дроби.
    /// \return Значение числителя (int)
    public int GetNum() => num;

    /// \brief Получение знаменателя дроби.
    /// \return Значение знаменателя (int)
    public int GetDen() => den;
}

/// \brief Класс дроби со знаком.
/// 
/// Наследуется от Fraction и добавляет возможность явного 
/// указания знака дроби независимо от знаков числителя и знаменателя.
/// 
/// \remarks 
/// Знак (znak) может принимать значения:
/// - -1: отрицательная дробь
/// - 0: нулевая дробь
/// - 1: положительная дробь
/// 
/// \sa Fraction
public class SignedFraction : Fraction
{
    private int znak; // -1, 0, 1

    /// \brief Конструктор по умолчанию.
    /// Инициализирует дробь как 0/1 со знаком 0.
    public SignedFraction() : this(0, 1, 0) { }

    /// \brief Конструктор с параметрами.
    /// \param n Числитель
    /// \param d Знаменатель
    /// \param z Знак (-1, 0 или 1)
    public SignedFraction(int n, int d, int z) : base(n, d) => SetZnak(z);

    /// \brief Инициализация дроби со знаком.
    /// \param n Числитель
    /// \param d Знаменатель
    /// \param z Знак (-1, 0 или 1)
    public void Init(int n, int d, int z)
    {
        base.Init(n, d);
        SetZnak(z);
    }

    /// \brief Получение текущего знака.
    /// \return Значение знака (-1, 0 или 1)
    public int GetZnak() => znak;

    /// \brief Установка знака дроби.
    /// \param z Новый знак (-1, 0 или 1)
    /// 
    /// \remarks 
    /// Если передано недопустимое значение (не -1, 0 или 1),
    /// выводится сообщение об ошибке и знак устанавливается в 0.
    public void SetZnak(int z)
    {
        // Валидация: знак должен быть строго -1, 0 или 1
        znak = (z == -1 || z == 0 || z == 1) ? z : 0;
        if (z != -1 && z != 0 && z != 1)
            Console.WriteLine("Ошибка: znak должен быть -1, 0 или 1. Установлен 0.");
    }

    /// \brief Переопределённый метод отображения дроби.
    /// 
    /// \remarks 
    /// Выводит знак перед дробью:
    /// - "-" для отрицательных (znak = -1)
    /// - "0" для нулевых (znak = 0)
    /// - ничего для положительных (znak = 1)
    public override void Display()
    {
        if (znak == -1) Console.Write("-");
        else if (znak == 0) { Console.Write("0"); return; }
        base.Display();
    }

    /// \brief Переопределённое вычисление дробной части.
    /// \return Дробная часть с учётом знака
    /// 
    /// \remarks 
    /// В отличие от базового класса, учитывает поле znak
    /// для определения знака дробной части.
    public override double FractionPart()
    {
        if (den == 0) return 0.0;
        double value = (double)num / den;
        // Вычисляем модуль дробной части
        double absFrac = value - Math.Floor(Math.Abs(value));
        // Применяем знак из поля znak
        return znak == -1 ? -absFrac : absFrac;
    }

    /// \brief Присваивание обычной дроби знаковой.
    /// \param baseFrac Исходная дробь типа Fraction
    /// 
    /// \remarks 
    /// Копирует числитель и знаменатель из baseFrac.
    /// Автоматически определяет знак:
    /// - 0 если числитель = 0
    /// - -1 если |num| < |den| (правильная дробь)
    /// - 1 если |num| >= |den| (неправильная дробь)
    public void Assign(Fraction baseFrac)
    {
        num = baseFrac.GetNum();
        den = baseFrac.GetDen();
        int n = Math.Abs(num);
        int d = Math.Abs(den);
        // Определяем знак на основе соотношения модулей
        znak = (num == 0) ? 0 : (n < d ? -1 : 1);
    }
}

/// \brief Базовый класс элемента изделия.
/// 
/// Представляет элемент с весом и ценой за грамм.
/// Используется как базовый класс для элементов с дополнительными
/// свойствами (например, PreciousElement).
/// 
/// \dot
/// digraph inheritance {
///     rankdir=LR;
///     Element [shape=box];
///     PreciousElement [shape=box];
///     Element -> PreciousElement [label="наследует"];
/// }
/// \enddot
/// 
/// \remarks 
/// Класс предоставляет базовую функциональность для расчёта 
/// стоимости элемента и ввода/вывода данных.
public class Element
{
    protected int weight;           ///< Вес элемента в граммах
    protected double pricePerGram;  ///< Цена за один грамм

    /// \brief Конструктор по умолчанию.
    /// Инициализирует элемент нулевым весом и ценой.
    public Element() : this(0, 0.0) { }

    /// \brief Конструктор с параметрами.
    /// \param w Вес элемента (граммы)
    /// \param ppg Цена за грамм
    public Element(int w, double ppg) => Init(w, ppg);

    /// \brief Инициализация элемента.
    /// \param w Вес в граммах
    /// \param ppg Цена за грамм
    public void Init(int w, double ppg)
    {
        weight = w;
        pricePerGram = ppg;
    }

    /// \brief Чтение данных элемента с консоли.
    /// 
    /// \remarks 
    /// Ожидается ввод двух чисел через пробел:
    /// сначала вес (целое), затем цена за грамм (дробное).
    public void Read()
    {
        Console.Write("Введите вес (г) и цену за грамм: ");
        string[] parts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        weight = int.Parse(parts[0]);
        pricePerGram = double.Parse(parts[1]);
    }

    /// \brief Виртуальный метод отображения информации об элементе.
    /// 
    /// \remarks 
    /// Выводит вес, цену за грамм и общую стоимость элемента.
    /// Метод virtual для переопределения в производных классах.
    public virtual void Display()
    {
        Console.Write($"Вес: {weight} г, цена/г: {pricePerGram:F2} руб. → стоимость: {GetCost():F2} руб.");
    }

    /// \brief Вычисление стоимости элемента.
    /// \return Общая стоимость (вес × цена за грамм)
    /// 
    /// \remarks 
    /// Формула расчёта:
    /// \f[
    ///   \text{cost} = \text{weight} \times \text{pricePerGram}
    /// \f]
    public virtual double GetCost() => weight * pricePerGram;

    /// \brief Получение веса элемента.
    /// \return Вес в граммах (int)
    public int GetWeight() => weight;

    /// \brief Получение цены за грамм.
    /// \return Цена за грамм (double)
    public double GetPricePerGram() => pricePerGram;
}

/// \brief Элемент с драгоценными примесями.
/// 
/// Наследуется от Element и добавляет учёт стоимости примесей
/// на 100 грамм веса элемента.
/// 
/// \sa Element
/// 
/// \remarks 
/// Используется для элементов, содержащих драгоценные металлы
/// или другие ценные компоненты, стоимость которых рассчитывается
/// отдельно от базовой стоимости материала.
public class PreciousElement : Element
{
    private double impurityCostPer100g; ///< Стоимость примесей на 100 грамм

    /// \brief Конструктор по умолчанию.
    public PreciousElement() : this(0, 0.0, 0.0) { }

    /// \brief Конструктор с параметрами.
    /// \param w Вес элемента
    /// \param ppg Цена за грамм базового материала
    /// \param imp Стоимость примесей на 100 грамм
    public PreciousElement(int w, double ppg, double imp) : base(w, ppg)
    {
        impurityCostPer100g = imp;
    }

    /// \brief Инициализация элемента с примесями.
    /// \param w Вес
    /// \param ppg Цена за грамм
    /// \param imp Стоимость примесей на 100г
    public void Init(int w, double ppg, double imp)
    {
        base.Init(w, ppg);
        impurityCostPer100g = imp;
    }

    /// \brief Переопределённое отображение элемента.
    /// 
    /// \remarks 
    /// Выводит информацию базового класса плюс стоимость примесей.
    public override void Display()
    {
        base.Display();
        Console.Write($", примеси: {impurityCostPer100g:F2} руб./100г");
    }

    /// \brief Получение стоимости примесей.
    /// \return Стоимость примесей на 100 грамм
    public double GetImpurityCostPer100g() => impurityCostPer100g;

    /// \brief Установка стоимости примесей.
    /// \param imp Новая стоимость примесей на 100г
    public void SetImpurityCostPer100g(double imp) => impurityCostPer100g = imp;

    /// \brief Переопределённый расчёт стоимости с учётом примесей.
    /// \return Полная стоимость элемента
    /// 
    /// \remarks 
    /// Формула расчёта:
    /// \f[
    ///   \text{total} = (\text{weight} \times \text{pricePerGram}) + 
    ///   \left(\frac{\text{weight}}{100} \times \text{impurityCostPer100g}\right)
    /// \f]
    public override double GetCost() =>
        base.GetCost() + (weight / 100.0) * impurityCostPer100g;
}

/// \brief Класс изделия, состоящего из нескольких элементов.
/// 
/// Product2 представляет готовое изделие, которое включает:
/// - Обычные элементы (Element)
/// - Элементы с драгоценными примесями (PreciousElement)
/// - Стоимость сборки
/// 
/// \remarks 
/// Класс позволяет рассчитать общую стоимость изделия как сумму:
/// - Стоимости всех обычных элементов (с учётом количества)
/// - Стоимости всех элементов с примесями (с учётом количества)
/// - Стоимости сборки
/// 
/// \par Диаграмма классов:
/// \dot
/// digraph Product2_structure {
///     rankdir=TB;
///     node [shape=box];
///     Product2 -> Element [label="содержит elem1"];
///     Product2 -> PreciousElement [label="содержит elem2"];
/// }
/// \enddot
public class Product2
{
    private string name = "Без названия";   ///< Название изделия
    private Element elem1 = new Element();  ///< Первый элемент (обычный)
    private PreciousElement elem2 = new PreciousElement(); ///< Второй элемент (с примесями)
    private int count1, count2;  ///< Количество элементов каждого типа
    private double assemblyCost; ///< Стоимость сборки изделия

    /// \brief Инициализация изделия.
    /// \param n Название изделия
    /// \param e1 Первый элемент (обычный)
    /// \param e2 Второй элемент (с примесями)
    /// \param c1 Количество первых элементов
    /// \param c2 Количество вторых элементов
    /// \param ass Стоимость сборки
    public void Init(string n, Element e1, PreciousElement e2,
                     int c1, int c2, double ass)
    {
        name = n;
        elem1 = e1;
        elem2 = e2;
        count1 = c1;
        count2 = c2;
        assemblyCost = ass;
    }

    /// \brief Чтение данных изделия с консоли.
    /// 
    /// \remarks 
    /// Последовательно запрашивает:
    /// 1. Название изделия
    /// 2. Данные первого элемента (обычного)
    /// 3. Данные второго элемента (с примесями)
    /// 4. Количество каждого типа элементов
    /// 5. Стоимость сборки
    public void Read()
    {
        Console.Write("Введите название изделия: ");
        name = Console.ReadLine();

        Console.WriteLine("Элемент 1 (обычный):");
        elem1.Read();
        Console.WriteLine("Элемент 2 (с драгоценными примесями):");
        elem2.Read();

        Console.Write("Количество (обычный, с примесями): ");
        string[] counts = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        count1 = int.Parse(counts[0]);
        count2 = int.Parse(counts[1]);

        Console.Write("Стоимость сборки (руб.): ");
        assemblyCost = double.Parse(Console.ReadLine());
    }

    /// \brief Отображение полной информации об изделии.
    /// 
    /// \remarks 
    /// Выводит:
    /// - Название изделия
    /// - Информацию о каждом элементе с количеством
    /// - Стоимость сборки
    /// - Итоговую стоимость
    public void Display()
    {
        Console.WriteLine($"\n=== Изделие: {name} ===");
        Console.Write($"Элемент 1 (×{count1}): "); elem1.Display(); Console.WriteLine();
        Console.Write($"Элемент 2 (×{count2}, с примесями): "); elem2.Display(); Console.WriteLine();
        Console.WriteLine($"Сборка: {assemblyCost:F2} руб.");
        Console.WriteLine($"Итого: {TotalCost():F2} руб.");
    }

    /// \brief Расчёт полной стоимости изделия.
    /// \return Общая стоимость в рублях
    /// 
    /// \remarks 
    /// Формула:
    /// \f[
    ///   \text{total} = \text{assemblyCost} + 
    ///   \text{count1} \times \text{elem1.GetCost()} + 
    ///   \text{count2} \times \text{elem2.GetCost()}
    /// \f]
    public double TotalCost() =>
        assemblyCost + count1 * elem1.GetCost() + count2 * elem2.GetCost();
}


/// \brief Главный класс программы.
/// 
/// Содержит точку входа в приложение и демонстрирует 
/// работу всех реализованных классов.
public class Program
{
    /// \brief Точка входа в программу.
    /// 
    /// \remarks 
    /// Демонстрирует:
    /// 1. Работу классов Fraction и SignedFraction
    /// 2. Операции с дробными частями
    /// 3. Присваивание базовой дроби знаковой
    /// 4. Работу с массивами SignedFraction
    /// 5. Создание и расчёт стоимости изделий (Product2)
    /// 6. Интерактивный ввод изделия пользователем
    public static void Main()
    {
        Console.WriteLine("=== Лабораторная работа 6 (Вариант 2, C#) ===");

        // === 1. SignedFraction ===
        Console.WriteLine("\n1. SignedFraction ← Fraction");

        Fraction fBase = new Fraction(2, 5);
        SignedFraction sf = new SignedFraction(2, 5, -1);

        Console.Write("fBase = "); fBase.Display();
        Console.WriteLine($" → FractionPart = {fBase.FractionPart():F4}");

        Console.Write("sf = "); sf.Display();
        Console.WriteLine($" → FractionPart = {sf.FractionPart():F4} (отрицательная!)");

        // Присваивание (п.f)
        SignedFraction assign = new SignedFraction();
        assign.Assign(fBase);
        Console.Write("После assign = Fraction(2,5): "); assign.Display();
        Console.WriteLine($" (znak = {assign.GetZnak()})");

        // Массив
        SignedFraction[] arr = new SignedFraction[2];
        arr[0] = new SignedFraction(5, 2, 1);   // +0.5
        arr[1] = new SignedFraction(5, 2, -1);  // -0.5

        double sumFrac = 0.0;
        for (int i = 0; i < 2; i++)
        {
            Console.Write($"arr[{i}] = "); arr[i].Display();
            double fp = arr[i].FractionPart();
            Console.WriteLine($" → дробная часть = {fp:F4}");
            sumFrac += fp;
        }
        Console.WriteLine($"Сумма дробных частей = {sumFrac:F4}");

        // === 2. PreciousElement + Product2 ===
        Console.WriteLine("\n2. Element → PreciousElement ");

        Element e1 = new Element(200, 0.5);
        PreciousElement e2 = new PreciousElement(100, 1.0, 50.0);

        Console.Write("\nОбычный элемент: "); e1.Display(); Console.WriteLine();
        Console.Write("С примесями: "); e2.Display(); Console.WriteLine();

        Product2 shelf = new Product2();
        shelf.Init("Полка", e1, e2, 2, 1, 150.0);
        Console.WriteLine("\nИзделие:");
        shelf.Display();

        // Ввод от пользователя
        Console.WriteLine("\n=== Ваше изделие ===");
        Product2 user = new Product2();
        user.Read();
        Console.WriteLine("\nРезультат:");
        user.Display();


    }
}