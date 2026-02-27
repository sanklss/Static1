namespace Static1
{
    public class Application
    {
        private View _view;
        private string _createProductACommand;
        private string _createProductBCommand;
        private string _createProductCCommand;
        private string _showTotalCountCommand;

        public Application()
        {
            _view = new View();
            _createProductACommand = _view.CreateProductA;
            _createProductBCommand = _view.CreateProductB;
            _createProductCCommand = _view.CreateProductC;
            _showTotalCountCommand = _view.ShowAllCreatedProcuctsTotlaCount;
        }

        public void Run()
        {
            while (true)
            {
                _view.ShowMenu();
                string userCommandInput = _view.GetUserInput();

                if (userCommandInput == _createProductACommand)
                {
                    ProductA productA = new ProductA();
                    _view.ShowProductACount();
                }
                else if (userCommandInput == _createProductBCommand)
                {
                    ProductB productB = new ProductB();
                    _view.ShowProductBCount();
                }
                else if (userCommandInput == _createProductCCommand)
                {
                    ProductC productC = new ProductC();
                    _view.ShowProductCCount();
                }
                else if (userCommandInput == _showTotalCountCommand)
                {
                    _view.ShowProductTotalCount();
                }
                else
                {
                    _view.ShowInvalidCommandMessage();
                }
            }
        }
    }
}
