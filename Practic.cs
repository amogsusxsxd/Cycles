using System;
using System.Collections.Generic;

namespace InteractiveNovel
{
    class Program
    {
        static void Main(string[] args)
        {
            NovelGame game = new NovelGame();
            game.Start();
        }
    }

    public class NovelGame
    {
        private string[] endings = {
            "Вы нашли легендарное сокровище древних королей и стали самым богатым человеком в королевстве! Ваше имя вошло в историю.",
            "В темной пещере вы встретили мудрого дракона, который научил вас древней магии. Вы стали великим волшебником.",
            "Пробираясь через лес, вы нашли загадочный портал в другой мир. Решаете шагнуть в неизвестность...",
            "Вы спасли принцессу от злого колдуна и получили в награду полкоролевства и руку прекрасной принцессы.",
            "Ваши смелые исследования привели к великому археологическому открытию. Теперь ваше имя знает весь научный мир.",
            "Вы основали новый город на неизведанных землях и стали его первым правителем. Начинается новая эра!",
            "В древнем храме вы нашли знания предков, которые изменили ваше понимание мира. Вы обрели просветление.",
            "Вы решили остаться в тихой деревне и нашли настоящее счастье в простой жизни среди добрых людей.",
            "Ваше путешествие привело к открытию нового континента. Географы назовут его в вашу честь.",
            "Вернувшись домой, вы поняли, что настоящее сокровище - это семья и друзья, которые ждали вашего возвращения."
        };

        private string[] locations = {
            "Таинственный лес",
            "Заброшенный замок", 
            "Глубокие пещеры",
            "Древний храм",
            "Горный перевал",
            "Морское побережье",
            "Подземные катакомбы",
            "Волшебная поляна",
            "Загадочный остров",
            "Старый город"
        };

        private int foundEndings = 0;
        private int iterations = 0;
        private HashSet<int> discoveredEndings = new HashSet<int>();

        public void Start()
        {
            Console.WriteLine(" ДОБРО ПОЖАЛОВАТЬ В ИНТЕРАКТИВНУЮ НОВЕЛЛУ! ");
            Console.WriteLine("===============================================");
            Console.WriteLine("Исследуйте мир, делайте выбор и находите 10 уникальных концовок!");
            Console.WriteLine("У вас есть 20 попыток, чтобы найти как можно больше концовок.\n");

            while (iterations < 20 && foundEndings < 10)
            {
                PlayIteration();
                
                if (iterations < 20 && foundEndings < 10)
                {
                    Console.WriteLine("\n Продолжаем ваше приключение...\n");
                    Console.WriteLine("Нажмите любую клавишу для продолжения...");
                    Console.ReadKey();
                    Console.Clear();
                }
            }

            ShowFinalResults();
        }

        private void PlayIteration()
        {
            iterations++;
            Console.WriteLine($"=== ИТЕРАЦИЯ {iterations}/20 ===");
            
            int currentLocation = new Random().Next(0, locations.Length);
            Console.WriteLine($" Вы находитесь в: {locations[currentLocation]}");
            
            Console.WriteLine("\nЧто будете делать?");
            Console.WriteLine("1 - Исследовать местность");
            Console.WriteLine("2 - Поговорить с местными жителями");
            Console.WriteLine("3 - Искать скрытые проходы");
            Console.WriteLine("4 - Отдохнуть и подумать");
            Console.Write("Ваш выбор (1-4): ");

            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > 4)
            {
                Console.Write("Пожалуйста, введите число от 1 до 4: ");
            }

            int endingIndex = CalculateEnding(currentLocation, choice);
            ShowEnding(endingIndex);
        }

        private int CalculateEnding(int location, int choice)
        {
            int baseValue = (location * 4 + choice) % 10;
            
            Random rand = new Random();
            int variation = rand.Next(0, 3);
            
            return (baseValue + variation) % 10;
        }

        private void ShowEnding(int endingIndex)
        {
            Console.WriteLine("\n" + new string('═', 60));
            Console.WriteLine($" КОНЦОВКА #{endingIndex + 1}");
            Console.WriteLine(new string('═', 60));
            
            Console.WriteLine(endings[endingIndex]);
            
            if (!discoveredEndings.Contains(endingIndex))
            {
                discoveredEndings.Add(endingIndex);
                foundEndings++;
                Console.WriteLine("\n ВЫ НАШЛИ НОВУЮ КОНЦОВКУ!");
            }
            else
            {
                Console.WriteLine("\n Эта концовка уже была вами найдена ранее.");
            }
            
            Console.WriteLine($" Прогресс: {foundEndings}/10 концовок найдено");
            Console.WriteLine($" Осталось итераций: {20 - iterations}");
            Console.WriteLine(new string('═', 60));
        }

        private void ShowFinalResults()
        {
            Console.WriteLine("\" + new string(60));
            Console.WriteLine(" ВАШЕ ПРИКЛЮЧЕНИЕ ЗАВЕРШЕНО!");
            Console.WriteLine(new string( 60));
            
            Console.WriteLine($" Итоговые результаты:");
            Console.WriteLine($" Всего итераций: {iterations}/20");
            Console.WriteLine($" Найдено концовок: {foundEndings}/10");
            
            if (foundEndings == 10)
            {
                Console.WriteLine("\n ПОЗДРАВЛЯЕМ! ВЫ НАШЛИ ВСЕ КОНЦОВКИ!");
                Console.WriteLine("Вы настоящий мастер приключений! 🏆");
            }
            else if (foundEndings >= 7)
            {
                Console.WriteLine("\n Отличный результат! Вы опытный исследователь!");
            }
            else if (foundEndings >= 4)
            {
                Console.WriteLine("\n Хорошая работа! Есть что исследовать в следующий раз!");
            }
            else
            {
                Console.WriteLine("\n Приключение только начинается! Попробуйте снова!");
            }

            Console.WriteLine("\nСпасибо за игру! До новых встреч! ");
        }
    }
}