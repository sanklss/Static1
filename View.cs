namespace Static1
{
    public class View
    {
        public string CreateProductA { get; } = "1";
        public string CreateProductB { get; } = "2";
        public string CreateProductC { get; } = "3";
        public string ShowAllCreatedProcuctsTotlaCount { get; } = "4";

        private Dictionary<string, string> _commands;

        public View()
        {
            _commands = new Dictionary<string, string>()
            {
                {CreateProductA, "Создать товар А"},
                {CreateProductB, "Создать товар Б"},
                {CreateProductC, "Создать товар С"},
                {ShowAllCreatedProcuctsTotlaCount, "Показать общее количество созданных товаров"}
            };
        }

        public void ShowMenu()
        {
            foreach (KeyValuePair<string, string> command in _commands)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"{command.Value} - {command.Key}");
                Console.ResetColor();
            }
        }
        public void ShowInvalidCommandMessage()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Неверная команда!");
            Console.ResetColor();
        }

        public string GetUserInput()
        {
            return Console.ReadLine();
        }

        public void ShowProductACount()
        {
            Console.WriteLine($"Количество товара А - {ProductA.GetCount()}");
        }

        public void ShowProductBCount()
        {
            Console.WriteLine($"Количество товара B - {ProductB.GetCount()}");
        }

        public void ShowProductCCount()
        {
            Console.WriteLine($"Количество товара C - {ProductC.GetCount()}");
        }

        public void ShowProductTotalCount()
        {
            int totalCount = ProductA.GetCount() + ProductB.GetCount() + ProductC.GetCount();
            Console.WriteLine($"Общее количество товара - {totalCount}");
        }
    }
}
