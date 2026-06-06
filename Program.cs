using AngouriMath;
using NCalc;
using System;

namespace Лагранж
{
    internal class Program
    {
        static void Main()
        {
            var lagranj = new Lagranj();
            lagranj.TipoMain();
        }
    }
    internal class Lagranj
    {
        public void TipoMain()
        {
            //sin(x)/x -5; 5
            NCalc.Expression Function;
            List<string> parameters = new List<string>();
            int Porydok;
            double NishGran; //потом проверку допишу
            double VerhGran;

            string Vuvod()
            {
                return Function.ExpressionString;
            }
            bool VvodIProverkaFunction()
            {
                Function = new NCalc.Expression(Console.ReadLine().Replace(",", "."), ExpressionOptions.IgnoreCaseAtBuiltInFunctions);
                if (Function.HasErrors())
                {
                    Console.Write("Ошибка в функции! Введите функцию еще раз ");
                    return false;
                }
                parameters = Function.GetParameterNames();

                if (parameters.Count == 0)
                {
                    Console.Write("Введенная \"функция\" не содержит аргументов, поэтому не является функцией. Введите функцию еще раз ");
                    return false;
                }
                if (parameters.Count != 1) // отработка на несколько аргументов
                {
                    Console.Write("Введена функция с несколькими аргументами, такую не вычисляем! Введите функцию еще раз ");
                    return false;
                }
                Function.Parameters[parameters[0]] = 1;
                if (Function.Evaluate() is bool)
                {
                    Console.Write("Ошибка в функции! Введите функцию еще раз1 ");
                    return false;
                }
                return true;
            }
            bool VvodIProverkaPorydka()
            {
                if (!int.TryParse(Console.ReadLine(), out Porydok))
                {
                    Console.Write("Ошибка! Введите порядок полинома еще раз ");
                    return false;
                }
                else if (Porydok <= 0)
                {
                    Console.Write("Порядок должен быть больше 0. Введите порядок еще раз ");
                    return false;
                }
                else
                    return true;
            }
            double VvodIProverkaGran(string name)
            {
                Console.Write($"Введите {name} ");
                double value;
                while (true)
                {
                    if (!double.TryParse(Console.ReadLine(), out value))
                        Console.Write($"Ошибка! Введите {name} еще раз ");
                    else
                        break;
                }
                return value;
            }
            //==================================
            Console.WriteLine("При вводе тригонометрических и логарифмических аргумент записывать в скобках ()" +
                             "\nДля возведения в степень использовать **" +
                             "\nДля модуля использовать конструкцию abs()" +
                             "\nВ качестве переменных можно использовать только английские буквы");
            Console.Write("Введите функцию. y = ");
            while (!VvodIProverkaFunction()) ;
            //Console.WriteLine("Успех! " + Vuvod());
            Console.Write("Введите порядок полинома ");
            while (!VvodIProverkaPorydka()) ;
            NishGran = VvodIProverkaGran("нижнюю границу промежутка");
            VerhGran = VvodIProverkaGran("верхнюю границу промежутка");
            double[] xx = new double[Porydok + 1];
            double delta = Math.Abs(VerhGran - NishGran);
            for (int i = 0; i < xx.Length; i++)
            {
                if (i == 0)
                    xx[i] = NishGran;
                else
                    xx[i] = NishGran + delta / Porydok * i;
            }
            Console.WriteLine("xx: " + string.Join(", ", xx));
            double[] yy = new double[Porydok + 1];
            for (int i = 0; i < yy.Length; i++)
            {
                while (true)
                {
                    yy[i] = y(xx[i]);
                    if (double.Equals(yy[i], double.NaN) ||
                        double.Equals(yy[i], double.NegativeInfinity) ||
                        double.Equals(yy[i], double.PositiveInfinity))
                    {
                        xx[i] += 0.1;
                    }
                    else
                        break;
                }
            }
            double y(double x)
            {
                Function.Parameters[parameters[0]] = x;
                return (double)Function.Evaluate();
            }
            Console.WriteLine("yy: " + string.Join(", ", yy));
            //=======================================================================================
            /*int Porydok = 3;
            var xx = new double[] { 1, 2, 3, 5 };
            var yy = new double[] { 1, 5, 14, 81 };*/
            string[] kuski = new string[Porydok + 1];
            for (int i = 0; i < kuski.Length; i++)
            {
                string[] chiskuski = new string[Porydok];
                int ink = i;
                int jnk = 0;
                for (int j = 0; j < chiskuski.Length; j++)
                {
                    if (ink + 1 + jnk == kuski.Length)
                    {
                        ink = 0;
                        jnk = -1;
                    }
                    chiskuski[j] = $"(x - {xx[ink + 1 + jnk]})";
                    //Console.WriteLine("chis: " + chiskuski[j] + " ink: " + ink + " i: " + i + " j: " + j + " jnk: " + jnk);
                    jnk++;
                }
                string[] znamkuski = new string[Porydok];
                ink = i;
                jnk = 0;
                for (int j = 0; j < chiskuski.Length; j++)
                {
                    if (ink + 1 + jnk == kuski.Length)
                    {
                        ink = 0;
                        jnk = -1;
                    }
                    znamkuski[j] = $"({xx[i]} - {xx[ink + 1 + jnk]})";
                    //Console.WriteLine("znam: " + znamkuski[j] + " ink: " + ink + " i: " + i + " j: " + j + " jnk: " + jnk);
                    jnk++;
                }
                kuski[i] = yy[i] + "*" + string.Join("*", chiskuski) + "/(" + string.Join("*", znamkuski) + ")";
            }
            string rawExpr = string.Join("+", kuski);
            rawExpr = rawExpr.Replace(',', '.');
            Entity expr = rawExpr;
            Entity expanded = expr.Expand();
            var Engine = new MathFlow.Core.MathEngine();
            //Console.WriteLine(expanded.Simplify());
            Console.WriteLine("Полином: " + Engine.Simplify(expanded.Simplify().ToString()));
            Console.WriteLine("Для завершения работы нажмите Enter");
            Console.ReadLine();
        }
    }
}

