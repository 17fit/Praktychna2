using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

class Question
{
    public string Text;
    public string[] Answers;
    public int Correct;

    public Question(string text, string[] answers, int correct)
    {
        Text = text;
        Answers = answers;
        Correct = correct;
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Високосний рік");
            Console.WriteLine("2. Трикутник");
            Console.WriteLine("3. Хто хоче стати мільйонером");
            Console.WriteLine("4. Калькулятор");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть завдання: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    LeapYear();
                    break;
                case "2":
                    Triangle();
                    break;
                case "3":
                    Millionaire();
                    break;
                case "4":
                    Calculator();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невірний вибір");
                    break;
            }
        }
    }

    static bool IsLeap(int year)
    {
        if (year % 400 == 0)
        {
            return true;
        }
        if (year % 100 == 0)
        {
            return false;
        }
        return year % 4 == 0;
    }

    static void LeapYear()
    {
        Console.Write("Введіть рік: ");
        if (!int.TryParse(Console.ReadLine(), out int year) || year <= 0)
        {
            Console.WriteLine("Некоректний рік");
            return;
        }

        if (IsLeap(year))
        {
            Console.WriteLine("Рік високосний");
        }
        else
        {
            Console.WriteLine("Рік не високосний");
        }
    }

    static void Triangle()
    {
        Console.Write("Введіть висоту трикутника: ");
        if (!int.TryParse(Console.ReadLine(), out int height) || height <= 0)
        {
            Console.WriteLine("Некоректна висота");
            return;
        }

        for (int i = 1; i <= height; i++)
        {
            Console.Write(new string(' ', height - i));
            for (int j = 0; j < i; j++)
            {
                Console.Write(i + " ");
            }
            Console.WriteLine();
        }
    }

    static void Millionaire()
    {
        List<Question> questions = new List<Question>
        {
            new Question("Які кольори у прапора України?",
                new[] { "жовтий і блакитний", "червоний і зелений", "чорний і жовтий", "зелений і фіолетовий" }, 1),
            new Question("В якому місті знаходиться ДТЕУ?",
                new[] { "Вінниця", "Київ", "Львів", "Одеса" }, 2),
            new Question("Яка столиця України?",
                new[] { "Харків", "Дніпро", "Київ", "Запоріжжя" }, 3),
            new Question("Скільки днів у тижні?",
                new[] { "5", "6", "8", "7" }, 4),
            new Question("Яка мова програмування створена компанією Microsoft?",
                new[] { "C#", "Swift", "Ruby", "Go" }, 1)
        };

        int score = 0;

        for (int i = 0; i < questions.Count; i++)
        {
            Question q = questions[i];

            Console.WriteLine("Current User Score: " + score);
            Console.WriteLine("Питання " + (i + 1) + ", " + q.Text);

            for (int j = 0; j < q.Answers.Length; j++)
            {
                Console.WriteLine((j + 1) + "." + q.Answers[j]);
            }

            Console.Write("Ваша відповідь: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int answer) && answer == q.Correct)
            {
                Console.WriteLine("Correct answer");
                score += 100;
            }
            else
            {
                Console.WriteLine("Wrong Answer");
                Console.WriteLine("кінець програми.");
                return;
            }
        }

        Console.WriteLine("Current User Score: " + score);
        Console.WriteLine("Вітаємо, ви виграли!");
    }

    static double Calculate(string expression)
    {
        string[] parts = expression.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        List<double> numbers = new List<double>();
        List<char> operators = new List<char>();

        numbers.Add(double.Parse(parts[0], CultureInfo.InvariantCulture));

        for (int i = 1; i < parts.Length; i += 2)
        {
            char op = parts[i][0];
            double next = double.Parse(parts[i + 1], CultureInfo.InvariantCulture);

            if (op == '*')
            {
                numbers[numbers.Count - 1] *= next;
            }
            else if (op == '/')
            {
                if (next == 0)
                {
                    throw new DivideByZeroException();
                }
                numbers[numbers.Count - 1] /= next;
            }
            else if (op == '+' || op == '-')
            {
                operators.Add(op);
                numbers.Add(next);
            }
            else
            {
                throw new FormatException();
            }
        }

        double result = numbers[0];

        for (int i = 0; i < operators.Count; i++)
        {
            if (operators[i] == '+')
            {
                result += numbers[i + 1];
            }
            else
            {
                result -= numbers[i + 1];
            }
        }

        return result;
    }

    static void Calculator()
    {
        Console.WriteLine("Введіть вираз через пробіли, наприклад: 5 + 5 * 10 + 4 / 2 - 3");
        string expression = Console.ReadLine();

        try
        {
            double result = Calculate(expression);
            Console.WriteLine("Відповідь програми: " + result.ToString(CultureInfo.InvariantCulture));
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Ділення на нуль неможливе");
        }
        catch (Exception)
        {
            Console.WriteLine("Некоректний вираз");
        }
    }
}