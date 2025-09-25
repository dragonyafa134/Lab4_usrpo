using System;
using System.Data.SqlTypes;
using System.Runtime.InteropServices;

namespace Program
{
    class Program
    {
        static void Main(string[] args)
        {
            //int[] num ; //объявили массив
            //int[] nums = new int[5]; //длина массива
            //int[] num2 = new int[5] { 1, 3, 4, 5, 6 };
            //int[] num3 = new int[] { 1, 2,3,4,5,6,7,8 };
            //int[] num4 = {1,2,3,4,5,6,8,9 };
            //int[] num5 = [1, 2, 3, 4];

            //индексация
            //int[] num5 = [1, 2, 3, 4];
            //Console.WriteLine(num5[3]); //4
            //var n = num5[1];
            //Console.WriteLine(n); //2

            ////изменить элемент
            //num5[1] = 505;
            //Console.WriteLine(num5[1]); //505

            //int[] num = [1, 2, 3, 4, 5];//длина массива
            //Console.WriteLine(num.Length); //5

            //Получение элементов с конца массива
            //int[] num = [1, 2, 3, 4, 5];
            //Console.WriteLine(num[num.Length - 1]); //последний элемент 
            //Console.WriteLine(num[num.Length - 2]); //предпослежний элемент
            //Console.WriteLine(num[num.Length - 3]); //третий элеент с конца

            //Console.WriteLine(num[^1]); //последний элемент 
            //Console.WriteLine(num[^2]); //предпослежний элемент
            //Console.WriteLine(num[^3]); //третий элеент с конца

            //перебор массивов
            //int[] num = [1, 2, 3, 4, 5];
            //foreach (int i in num)
            //{
            //    Console.WriteLine(i);
            //}

            //for (int i = 0; i < num.Length; i++)
            //{
            //    Console.WriteLine(i);
            //}

            //for (int i = 0; i < num.Length; i++)
            //{
            //    num[i] = num[i]*2;
            //    Console.WriteLine(num[i]);
            //}

            //int i = 0;
            //while (i < num.Length)
            //{
            //    Console.WriteLine(num[i]);
            //    i++;
            //}


            //fdsМногомерные массивы
            //int[] num1 = { 1, 2, 3 }; //одномернвй массив
            //int[,] num2 = { { 1, 2, 3, 4 }, { 5, 6, 7, 8 } }; //двухмерный массив

            //object[] s = ["Иван", "бебе", 6, 6.6];
            //s[2] = 2;
            //dynamic[] s2 = ["Иван", "бебе", 6, 6.6];
            //s2[2] = 2;
            //Console.WriteLine(s[2].GetType());
            //Console.WriteLine(s2[2].GetType());

            //Шаг 6. Задачи с массивами
            //int[] num = { -1, -2, -3, -4, -5, -6, 0, 4, 3, 4, 5, 6, 78, 85, 45, 345, 534 };
            //int r = 0;
            //int i = 0;
            //foreach (int i in num)
            //{
            //    if (i > 0)
            //        r++;
            //}
            //Console.WriteLine($"Числа больше нуля {r}");

            //while (i < num.Length)
            //{
            //    if (num[i] > 0)
            //    {
            //        r++; 
            //    }
            //    i++;

            //}
            //Console.WriteLine($"Числа больше нуля {r}");

            //for (i = 0; i < num.Length; i++)
            //{
            //    if (num[i] > 0)
            //    {
            //        r++;
            //    }
            //}
            //Console.WriteLine($"Числа больше нуля {r}");

            //Инвертировать массив 
            //int[] num = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            ////определяем середину массива
            //int n = num.Length;
            //int k = n / 2;
            //int temp;
            //for (int i = 0; i < k; i++)
            //{
            //    temp = num[i];
            //    num[i] = num[n - i - 1];
            //    num[n - i - 1] = temp;
            //}
            //foreach(int i in num)
            //{
            //    Console.WriteLine($"{i} \t");
            //}

            //сортировки массивов
            //int[] num = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
            //int temp;
            //for (int i = 0; i < num.Length; i++)
            //{
            //    for (int j = i + 1; j < num.Length; j++)
            //    {
            //        if (num[i] > num[j])
            //        {
            //            temp = num[i];
            //            num[i] = num[j];
            //            num[j] = temp;
            //        }
            //    }
            //}
            //Console.WriteLine("Вывод массива");
            //for (int i = 0; i < num.Length; i++)
            //{
            //    Console.WriteLine(num[i]);
            //}

            //Шаг 7. Списки
            // можем создать пустой список
            //List<string> people = new List<string>();
            //List<string> list = [];
            //List<string> student = new List<string>() { "Иван", "Игорь", "Александр" };
            //List<string> list2 = ["Иван", "Игорь", "Александр"];

            //List<string> list = ["Иван", "Игорь", "Александр"];
            //var rt = new List<string>(list);

            //Установка начальной емкости списка
            //List<string> list = new List<string>(10);
            //List<string> list1 = new(10);

            //Обращение к элементам списка
            //List<string> list = ["Иван", "Игорь", "Александр"];
            //string d = list[0]; //получаем первй элеент
            //Console.WriteLine(d); //Иван
            //list[0] = "Богдан"; //меняем
            //Console.WriteLine(list[0]); //Богдан 

            //Длина списка
            //List<string> list = ["Иван", "Игорь", "Александр"];
            //Console.WriteLine(list.Count); //3

            //перебор списка
            //List<string> list = ["Иван", "Игорь", "Александр"];
            //foreach (var i in list)
            //{
            //    Console.WriteLine(i);
            //}

            //популярные команды
            //List<string> list = ["Иван", "Игорь", "Александр"];
            //list.Add("bs"); //добовлем новый элемент спика
            //list.AddRange(["DFS", "FSDF"]); 
            //list.Insert(1, "Кирилл"); //вставляет элемент по индексу
            //list.InsertRange(1, ["Ть", "Fds"]); //начиная с 1 вствалет коллекцию индексав
            //list.Insert(5, "Михаил"); //что и с вверху
            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            //var pa = new List<string>() { "АВ", "DS", "DSA", "SA" };
            //pa.RemoveAt(1); //удаляет второй элемиент
            //pa.Remove("DS"); //удаляет DS 
            //pa.RemoveRange(1, 2); 
            //pa.Clear();

            //Самостоятельные задания
            // Задание 1
            //List<string> list = new List<string>();
            //list.Add("sword");
            //list.Add("shield");
            //list.Add("potion");
            //list.Add("sword");
            //list.Add("potion");
            //list.Add("potion");
            //Console.WriteLine(string.Join(", ", list)); //как в питоне..

            //2 задания
            //int[] raynd1 = {1,2,3,4,5};
            //int[] raynd2 = { 1, 12, 34, 5 };
            //int s1 = 0;
            //int s2 = 0;
            //for (int i = 0;  i < raynd1.Length; i++)
            //{
            //    s1 += raynd1[i];
            //}
            //for (int j = 0; j < raynd2.Length; j++)
            //{
            //    s2 += raynd2[j];
            //}
            //Console.WriteLine($"Первый раунд  {s1}");
            //Console.WriteLine($"Второй раунд  {s2}");

            //3 задания 
            //int[] num = { -1, -2, -3, -4, -5, -6, 0, 4, 3, 4, 5, 6, 78, 85, 45, 345, 534 };
            //int r = num[0];

            //for (int i = 1; i < num.Length; i++)
            //{
            //    if (num[i] > r)
            //    {
            //        r = num[i];
            //    }
            //}
            //Console.WriteLine($"Максимально число {r}");

            //4 задания
            //int[] num = { 1, 2, 3 };
            //int nech = 0;
            //int ch = 0;

            //foreach (int i in num)
            //{
            //    if (i % 2 == 0)
            //    {
            //        ch++;
            //    }
            //    else
            //    {
            //        nech++;
            //    }
            //}
            //Console.WriteLine($"Четных чисел {ch}");
            //Console.WriteLine($"Нечетных чисел {nech}");

            //5 задания
            //int[] num = { 120, 95, 110, 105, 100 };
            //int r = num[0];

            //for (int i = 1; i < num.Length; i++)
            //{
            //    if (num[i] < r)
            //    {
            //        r = num[i];
            //    }
            //}
            //Console.WriteLine($"Быстрое время {r}");

            //6 задания
            //string[] boi = { "win", "loss", "win", "win", "loss" };
            //int win = 0;
            //int loss = 0;
            //foreach (string i in boi)
            //{
            //    if (i == "win")
            //    {
            //        win++;
            //    }
            //    else if (i == "loss")
            //    {
            //        loss++;
            //    }
            //}
            //Console.WriteLine($"Победы {win}");
            //Console.WriteLine($"Поражения {loss}");

            //7 задания
            //int[] num = { 15, 20, 25, 30, 10 };
            //int r = 0;

            //for (int i = 0; i < num.Length; i++)
            //{
            //    r += num[i];
            //}

            //double s = r/num.Length;
            //Console.WriteLine($"среднее количество очков:{s}");

            //8 задания
            //List<string> list = new List<string>() { "Меч", "Ласточка", "Бомба", "Зелье Гром", "Ласточка" };
            ////////list[1] = "Кошка";
            ////////list[4] = "Кошка";
            ////////foreach (var item in list)
            ////////{
            ////////    Console.WriteLine(item);
            ////////}

            //for (int i = 0; i < list.Count; i++)
            //{
            //    if (list[i] == "Ласточка")
            //    {
            //        list[i] = "Кошка";
            //    }
            //}
            //foreach (var j in list)
            //{
            //    Console.WriteLine(j);
            //}

            //9 задания
            //List<string> compon = new List<string>() { "Garrus", "Tali", "Mordin", "Grunt", "Jack" };
            //List<string> rolu = new List<string>() { "Лидер команды", "Техник", "Биотик", "Солдат", "Поддержка" };
            //for (int i = 0; i < compon.Count; i++)
            //{
            //    for (int j = 0; j < rolu.Count; j++)
            //    {
            //        Console.WriteLine($"{rolu[j]+ " "  + compon[i]}");
            //        i++;
            //    }
            //}
        }
    }
}