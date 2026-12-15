using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RogueDungeon0125
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;
            int playerHealth = 100, maxHealth = 100, gold = 0,
                posX = 0, posY = 0;
            // "Предмет;Еда;5;6
            string[] inventory = new string[10];
            //для карты
            int mapWidth = 10, mapHeight = 10, playerInputPosition = 15,
                hudCursorPosition = 13, inventoryOffsetLeft = 25;
            // интерактивные объекты
            int goldX, goldY, trapX, trapY;
            // бд предметов
            string[] itemsDatabase =
            {
                "Лук;Еда;5",
                "Ракушка;Ресурс;2",
                "Хлеб;Еда;10",
                "Листочек;Ресурс;1"
            };

            Random itemsRandomizer = new Random();
            string[] items = new string[itemsRandomizer.Next(3, 6)];
            for (int i = 0; i < items.Length; i++)
            {
                // получаем предмет из БД
                string item = itemsDatabase[itemsRandomizer.Next(0, itemsDatabase.Length)];
                // генерим случайное значение кол-ва
                int amount = itemsRandomizer.Next(2, 9);
                // добавляем в items
                items[i] = item + ";" + amount;
            }

            for (int i = 0; i < items.Length; i++)
            {
                // проверку на такой же предм в инвентаре
                var itemData = items[i].Split(';');
                bool itemFound = false;
                for (int j = 0; j < inventory.Length; j++)
                {
                    if (string.IsNullOrWhiteSpace(inventory[j]))
                        continue;
                    var slotData = inventory[j].Split(';');
                    // нашли такой же предмет, увеличиваем кол-во
                    if (slotData[0].ToLower() == itemData[0].ToLower())
                    {
                        int newAmount = int.Parse(slotData[3]) + int.Parse(itemData[3]);
                        slotData[3] = newAmount.ToString();
                        inventory[j] = string.Join(";", slotData);
                        itemFound = true;
                        break;
                    }
                }
                if (itemFound)
                    continue;

                for (int j = 0; j < inventory.Length; j++)
                {
                    if (string.IsNullOrEmpty(inventory[j]))
                    {
                        inventory[j] = items[i];
                        break;
                    }
                }
            }

            Random rnd = new Random();

            goldX = rnd.Next(0, mapWidth);
            goldY = rnd.Next(0, mapHeight);
            trapX = rnd.Next(0, mapWidth);
            trapY = rnd.Next(0, mapHeight);

            // обработка позиций при спавне
            if (goldX == 0 && goldY == 0)
            {
                goldX += 1;
            }
            if (trapX == 0 && trapY == 0)
            {
                trapY += 1;
            }
            if (goldX == trapX && goldY == trapY)
            {
                // уберем что-либо
                trapX = trapY = -1;
            }

            // вывод игрового поля
            for (int i = 0; i < mapHeight; i++)
            {
                for (int j = 0; j < mapWidth; j++)
                {
                    //TODO: выделить цветом ловушки / золото
                    if (goldX == j && goldY == i)
                        Console.Write("$ ");
                    else if (trapX == j && trapY == i)
                        Console.Write("X ");
                    else
                        Console.Write("# ");
                }
                Console.WriteLine();
            }
            // вывод персонажа
            Console.ForegroundColor = ConsoleColor.Green;
            Console.SetCursorPosition(posX, posY);
            Console.Write("H");
            Console.ResetColor();

            // передвижение игрока
            while (true)
            {
                // вывод инвентаря
                for (int i = 0; i < inventory.Length; i++)
                {
                    Console.SetCursorPosition(inventoryOffsetLeft, i);
                    string output;
                    if (string.IsNullOrEmpty(inventory[i]))
                        output = $"{i} - []";
                    else
                        output = $"{i} - {inventory[i]}";
                    Console.Write(output.PadRight(40));
                }
                // вывод строки состояния
                Console.SetCursorPosition(0, hudCursorPosition);
                Console.WriteLine($"♥️[{playerHealth}/{maxHealth}] ${gold,-5}");
                Console.SetCursorPosition(0, playerInputPosition);
                Console.Write("Двинуться: ");
                var key = Console.ReadKey();
                int stepX = 0, stepY = 0;
                switch (key.Key)
                {
                    case ConsoleKey.D:
                        if (posX / 2 == mapWidth - 1)
                            continue;
                        stepX = 2;
                        break;
                    case ConsoleKey.A:
                        if (posX == 0)
                            continue;
                        stepX = -2;
                        break;
                    case ConsoleKey.W:
                        if (posY == 0)
                            continue;
                        stepY = -1;
                        break;
                    case ConsoleKey.S:
                        if (posY == mapHeight - 1)
                            continue;
                        stepY = 1;
                        break;
                    case ConsoleKey.Escape:
                        return;
                    default:
                        // получение слота инвентаря
                        if (char.IsDigit(key.KeyChar))
                        {
                            int index = int.Parse(key.KeyChar.ToString());
                            // по индексу проверить есть ли предмет
                            if (!string.IsNullOrWhiteSpace(inventory[index]))
                            {
                                // использовать предмет
                                // "Лук;Еда;5;3".Split(';') -> ["Лук", "Еда", "5", "3"]
                                var itemData = inventory[index].Split(';');
                                // эффектор предмета
                                if (itemData[1].ToLower() == "еда")
                                {
                                    playerHealth += int.Parse(itemData[2]);
                                }
                                else if(itemData[1].ToLower() == "ресурс")
                                {
                                    gold += int.Parse(itemData[2]);
                                }
                                int newAmount = int.Parse(itemData[3]) - 1;
                                itemData[3] = newAmount.ToString();
                                if(newAmount > 0)
                                    inventory[index] = string.Join(";", itemData);
                                else
                                    inventory[index] = "";
                            }
                        }
                        // обновить ячейку инвентаря
                        break;
                }
                Console.SetCursorPosition(posX, posY);
                Console.Write("#");
                // меняем позицию
                posX += stepX;
                posY += stepY;
                // поднятие монетки
                if (posX / 2 == goldX && posY == goldY)
                {
                    gold += 10;
                    goldX = goldY = -1;
                }
                // наступили на ловушку
                else if (posX / 2 == trapX && posY == trapY)
                {
                    playerHealth -= 10;
                    trapX = trapY = -1;
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.SetCursorPosition(posX, posY);
                Console.Write("H");
                Console.ResetColor();
            }
        }
    }
}