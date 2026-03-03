using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GigachadRPGTumbaUmbaSuperPro3000
{
    internal class Program
    {
        static Random rnd = new Random();//рандом

        // Характеристики игрока
        static int hp, maxHp, gold, potions, arrows;

        // Урон оружия
        static int swordDamageMin = 8, swordDamageMax = 12;
        // глобальные переменные это
        static void Main()
        {
            InitializeGame();
            StartGame();
        }

        static void InitializeGame()
        {
            hp = 100;
            maxHp = 100;
            gold = 10;
            potions = 2;
            arrows = 5;

            Console.WriteLine("Добро пожаловать в $|!Приключения Витька на районе!|$");
            Console.WriteLine("Предыстория:");
            Console.WriteLine("Молодой Виталий с Москвы собирается стать самым свеговым репером на всем пространстве снг.");
            Console.WriteLine("Ради достижения своей цели он летит в город реперов Уфу, но самолет раZбивается и он приземляется в воркуте.");
        }

        static void StartGame()
        {
            for (int step = 1; step <= 15; step++)
            {
                Console.WriteLine($"\nШаг {step}");
                ShowStats();
                ChooseRoom();

                if (hp <= 0)
                {
                    EndGame(false);
                    return;
                }
            }

            FightBoss();
        }

        static void ChooseRoom()
        {
            Console.WriteLine("Перед вами три загадочные улицы:");
            Console.WriteLine("1 — Куда мужики не ходят");
            Console.WriteLine("2 — Не 1 и не 3");
            Console.WriteLine("3 — Очень не левая");
            Console.Write("Выберите подворотню: ");

            Console.ReadLine();

            ProcessRoom();
        }

        static void ProcessRoom()
        {
            int eventType = rnd.Next(1, 9);

            switch (eventType)
            {
                case 1: FightMonster(rnd.Next(20, 51), rnd.Next(5, 16)); break;
                case 2: Trap(); break;
                case 3: OpenChest(); break;
                case 4: OpenCursedChest(); break;
                case 5: VisitMerchant(); break;
                case 6: VisitAltar(); break;
                case 7: MeetDarkMage(); break;
                case 8: MysteryEvent(); break;
            }
        }

        static void FightMonster(int monsterHP, int monsterAttack)
        {
            Console.WriteLine("**********************************************");
            Console.WriteLine($"Бомж. HP: {monsterHP}, Атака: {monsterAttack}");
            Console.WriteLine("**********************************************");

            while (monsterHP > 0 && hp > 0)
            {
                Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                Console.WriteLine("1 — Заточка | 2 — Рогатка | 3 — Балтика 0");
                Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    int dmg = rnd.Next(swordDamageMin, swordDamageMax + 1);
                    monsterHP -= dmg;
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    Console.WriteLine($"Урон заточкой в почку: {dmg}");
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                }
                else if (choice == "2" && arrows > 0)
                {
                    arrows--;
                    int dmg = rnd.Next(15, 26);
                    monsterHP -= dmg;
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    Console.WriteLine($"Урон рагаткой в глаз: {dmg}");
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                }
                else if (choice == "3")
                {
                    UsePotion();
                    continue;
                }

                if (monsterHP > 0)
                {
                    hp -= monsterAttack;
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                    Console.WriteLine($"Бомж нанес {monsterAttack} урона");
                    Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
                }
            }

            if (hp > 0)
            {
                int reward = rnd.Next(5, 11);
                gold += reward;
                Console.WriteLine("********************************************");
                Console.WriteLine($"Бомж побежден. Награбленно мелочи: {reward}");
                Console.WriteLine("********************************************");
            }
        }

        static void Trap()
        {
            int dmg = rnd.Next(5, 21);
            hp -= dmg;
            Console.WriteLine("**************************************************************************");
            Console.WriteLine($"Канализационный люк подвел твое равновесие. Потеряно жизненных сил: {dmg}");
            Console.WriteLine("**************************************************************************");
        }

        static void OpenChest()
        {
            int reward = rnd.Next(1, 4);

            if (reward == 1)
            {
                gold += 10;
                Console.WriteLine("***************************");
                Console.WriteLine("Найдено 10 рублев на дороге");
                Console.WriteLine("***************************");
            }
            else if (reward == 2)
            {
                potions++;
                Console.WriteLine("************************");
                Console.WriteLine("Отобрал балтику 0 у деда");
                Console.WriteLine("************************");
            }
            else
            {
                arrows += 3;
                Console.WriteLine("***************************************************");
                Console.WriteLine("Найдено 3 камешка (местные мелкокалиберные патроны)");
                Console.WriteLine("***************************************************");
            }
        }

        static void OpenCursedChest()
        {
            gold += 15;

            if (rnd.Next(2) == 0)
            {
                maxHp -= 10;
                if (hp > maxHp) hp = maxHp;
                Console.WriteLine("***************************************************");
                Console.WriteLine("Вас обругала бабка. Максимальное здоровье уменьшено");
                Console.WriteLine("***************************************************");
            }
            Console.WriteLine("******************");
            Console.WriteLine("Получено 15 рублев");
            Console.WriteLine("******************");
        }

        static void VisitMerchant()
        {
            Console.WriteLine("***************************");
            Console.WriteLine("Тетя зина продавец:");
            Console.WriteLine("");
            Console.WriteLine("1 — Балтика 0 (10 робуксов)");
            Console.WriteLine("2 — 3 камешка (5 робуксов)");
            Console.WriteLine("***************************");

            string choice = Console.ReadLine();

            if (choice == "1" && gold >= 10)
            {
                gold -= 10;
                potions++;
            }
            else if (choice == "2" && gold >= 5)
            {
                gold -= 5;
                arrows += 3;
            }
        }

        static void VisitAltar()
        {
            if (gold < 10) return;

            gold -= 10;
            swordDamageMin += 5;
            swordDamageMax += 5;
            hp = Math.Min(maxHp, hp + 20);
            Console.WriteLine("************************************************************");
            Console.WriteLine("Витька получил вдохновение. Некоторые показатели увеличились");
            Console.WriteLine("************************************************************");
        }

        static void MeetDarkMage()
        {
            if (hp < 10) return;

            hp -= 10;
            potions += 2;
            arrows += 5;
            Console.WriteLine("********************************************************************************************************************");
            Console.WriteLine("Сделка с темным шаурмистом завершена. Вы отравились шаурмой, но в реанимации из вас достали 5 камней и две балтики 0");
            Console.WriteLine("********************************************************************************************************************");
        }

        static void MysteryEvent()
        {
            Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            Console.WriteLine("Гопники спросили с тебя: сколько будет 2 + 2?");
            Console.WriteLine("!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!");
            if (Console.ReadLine() == "4")
            {
                gold += 10;
                Console.WriteLine("*******************************************");
                Console.WriteLine("Маленький молодец. Отгопстопленно 10 рублев");
                Console.WriteLine("*******************************************");
            }
            else
            {
                hp -= 5;
                Console.WriteLine("**********************************************************");
                Console.WriteLine("Ты неумеха. Нож в печень никто не вечен - 5  жизненных сил");
                Console.WriteLine("**********************************************************");
            }
        }

        static void UsePotion()
        {
            if (potions > 0)
            {
                potions--;
                hp = Math.Min(maxHp, hp + 30);
                Console.WriteLine("*************************");
                Console.WriteLine("Вдохновение восстановлено");
                Console.WriteLine("*************************");
            }
        }

        static void ShowStats()
        {
            Console.WriteLine($"Статы: Жизненные силы: {hp}/{maxHp}  Мелочь: {gold}(рублев)  Балтика 0: {potions}(банок)  Камешки: {arrows}(кусочков) Урон заточкой: {swordDamageMin} ~ {swordDamageMax}" );
        }

        static void FightBoss()
        {
            int bossHP = 50;
            int turn = 0;
            Console.WriteLine("*!*!*!*!*!*!*!*!*!*!*!*!");
            Console.WriteLine("Валерий Боссович Босов");
            Console.WriteLine("*!*!*!*!*!*!*!*!*!*!*!*!");

            while (bossHP > 0 && hp > 0)
            {
                turn++;

                int dmg = rnd.Next(swordDamageMin, swordDamageMax + 1);
                bossHP -= dmg;

                if (turn % 3 == 0 && rnd.Next(3) == 0)
                {
                    bossHP += 5;
                    Console.WriteLine("*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!");
                    Console.WriteLine("Валера бахнул балтики 0, и восстановил 5 жизненных сил");
                    Console.WriteLine("*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!");
                }

                int bossDmg = rnd.Next(8, 15);
                if (rnd.Next(6) == 0)
                    bossDmg *= 2;

                hp -= bossDmg;
                Console.WriteLine("*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*");
                Console.WriteLine($"Вы замахнулись на {dmg} урона, Валера пнул в ответ {bossDmg} урона");
                Console.WriteLine("*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*!*1*!*!*!*!*");
            }

            EndGame(hp > 0);
        }

        static void EndGame(bool isWin)
        {
            Console.WriteLine(isWin ? "Витек выжил на районе, и исполнил свою мечту став лучшим репером в мире" : "Витек помер на районе, так и не исполнив свою мечту, писать реп");
        }
    }
}

