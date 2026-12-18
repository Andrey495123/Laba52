using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;

namespace Program
{
    namespace ConsoleApp
    {
        public class ConsoleView : IView
        {
            public event EventHandler AddCatRequested;
            public event EventHandler ShowCatsRequested;
            public event EventHandler DeleteCatRequested;
            public event EventHandler UpdateCatRequested;
            public event EventHandler AverageAgeRequested;
            public event EventHandler OpenGroupsRequested;

            public string CatName { get; private set; }
            public string CatColor { get; private set; }
            public string CatAge { get; private set; }
            public int SelectedCatId { get; private set; }

            public void Run()
            {
                bool running = true;

                while (running)
                {
                    Console.Clear();

                    Console.WriteLine("=== ПИТОМНИК КОТОВ ===");
                    Console.WriteLine("1. Добавить кота");
                    Console.WriteLine("2. Показать всех");
                    Console.WriteLine("3. Удалить кота");
                    Console.WriteLine("4. Изменить кота");
                    Console.WriteLine("5. Средний возраст");
                    Console.WriteLine("6. Группировка по окрасу");
                    Console.WriteLine("0. Выход");

                    Console.Write("Выберите действие: ");
                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            ReadCatData();
                            AddCatRequested?.Invoke(this, EventArgs.Empty);
                            break;

                        case "2":
                            ShowCatsRequested?.Invoke(this, EventArgs.Empty);
                            break;

                        case "3":
                            ReadCatId();
                            DeleteCatRequested?.Invoke(this, EventArgs.Empty);
                            break;

                        case "4":
                            ReadUpdateData();
                            UpdateCatRequested?.Invoke(this, EventArgs.Empty);
                            break;

                        case "5":
                            AverageAgeRequested?.Invoke(this, EventArgs.Empty);
                            break;

                        case "6":
                            OpenGroupsRequested?.Invoke(this, EventArgs.Empty);
                            break;

                        case "0":
                            running = false;
                            break;

                        default:
                            ShowMessage("Неверный выбор!");
                            break;
                    }

                    if (running)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Нажмите Enter для продолжения...");
                        Console.ReadLine();
                    }
                }
            }

            private void ReadCatData()
            {
                Console.Write("Новое имя: ");
                CatName = Console.ReadLine();

                Console.Write("Новый окрас: ");
                CatColor = Console.ReadLine();

                Console.Write("Возраст: ");
                CatAge = Console.ReadLine();
            }

            private void ReadCatId()
            {
                Console.Write("Введите Id кота: ");

                int.TryParse(Console.ReadLine(), out int id);

                SelectedCatId = id;
            }

            private void ReadUpdateData()
            {
                ReadCatId();

                Console.Write("Новое имя (Enter — оставить прежнее): ");
                CatName = Console.ReadLine();

                Console.Write("Новый окрас (Enter — оставить прежний): ");
                CatColor = Console.ReadLine();

                Console.Write("Новый возраст (Enter — оставить прежний): ");
                CatAge = Console.ReadLine();
            }

            public void DisplayCats(List<CatDto> cats)
            {
                Console.WriteLine();
                Console.WriteLine("=== СПИСОК КОТОВ ===");

                if (cats == null || cats.Count == 0)
                {
                    Console.WriteLine("Котов пока нет.");
                    return;
                }

                foreach(CatDto cat in cats)
            {
                    Console.WriteLine(
                        $"{cat.Id} | {cat.Name} | {cat.Color} | {cat.Age} лет");
                }
            }

            public void ShowMessage(string message)
            {
                Console.WriteLine(message);
            }

            public void ShowAverageAge(double age)
            {
                Console.WriteLine($"Средний возраст котов: {age:F1} лет");
            }

            public void ShowGroupsWindow(
                Dictionary<string, List<CatDto>> groups)
            {
                Console.WriteLine();
                Console.WriteLine("=== ГРУППИРОВКА ПО ОКРАСУ ===");

                foreach (var group in groups)
                {
                    Console.WriteLine($"=== {group.Key} ===");

                    foreach (CatDto cat in group.Value)
                    {
                        Console.WriteLine(
                            $"{cat.Id} | {cat.Name} | {cat.Age} лет");
                    }
                }
            }

            public void ClearInputs()
            {
                CatName = "";
                CatColor = "";
                CatAge = "";
                SelectedCatId = 0;
            }
        }
    }
}
