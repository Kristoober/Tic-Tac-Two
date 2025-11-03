namespace MenuSystem;

//private collection<womenTelephoneNumbers> = woman.getTelephoneNumber(pickupLine);

public class Menu
{
    private string MenuHeader { get; set; }
    private static string _menuDivider = "=================";
    public List<MenuItem> MenuItems { get; set; }

    private MenuItem _menuItemExit = new MenuItem
    {
        Shortcut = "E",
        Title = "Exit"
    };

    private MenuItem _menuItemReturn = new MenuItem
    {
        Shortcut = "R",
        Title = "Return"
    };

    private MenuItem _menuItemReturnMain = new MenuItem
    {
        Shortcut = "M",
        Title = "Return Main Menu"
    };

    private EMenuLevel MenuLevel { get; set; }

    private bool _isCustomMenu { get; set; }

    public Menu(EMenuLevel menuLvl, string menuHeader, List<MenuItem> menuItems, bool isCustomMenu = false)
    {
        if (string.IsNullOrWhiteSpace(menuHeader))
        {
            throw new ApplicationException("Menu header cannot be null or empty.");
        }

        MenuHeader = menuHeader;

        if (menuItems == null || menuItems.Count == 0)
        {
            throw new ApplicationException("Menu items cannot be null or empty.");
        }

        MenuItems = menuItems;
        _isCustomMenu = isCustomMenu;
        MenuLevel = menuLvl;


        if (MenuLevel != EMenuLevel.Main)
        {
            MenuItems.Add(_menuItemReturn);
        }

        if (MenuLevel != EMenuLevel.Main && MenuLevel != EMenuLevel.Secondary)
        {
            MenuItems.Add(_menuItemReturnMain);
        }

        MenuItems.Add(_menuItemExit);

        //TODO: valdiate menu items for shortcut conflict
    }

    public string Run()
    {

        do
        {
            var menuItem = DisplayMenuGetUserChoice();
            var menuReturnValue = "";

            if (menuItem.MenuItemAction != null)
            {
                menuReturnValue = menuItem.MenuItemAction();
                if (_isCustomMenu)
                {
                    return menuReturnValue;
                }
            }

            if (menuItem.Shortcut == _menuItemReturn.Shortcut)
            {
                return menuItem.Shortcut;
            }

            if (menuItem.Shortcut == _menuItemExit.Shortcut || menuReturnValue == _menuItemExit.Shortcut)
            {
                return _menuItemExit.Shortcut;
            }

            if ((menuItem.Shortcut == _menuItemReturnMain.Shortcut ||
                 menuReturnValue == _menuItemReturnMain.Shortcut) && MenuLevel != EMenuLevel.Main)
            {
                return _menuItemReturnMain.Shortcut;
            }
        } while (true);
    }

    private MenuItem DisplayMenuGetUserChoice()
    {
        var userinput = "";

        do
        {
            DisplayMenu();

            userinput = Console.ReadLine();

            if (string.IsNullOrEmpty(userinput))
            {
                Console.WriteLine("Please enter a valid input.");
                Console.WriteLine();
            }
            else
            {
                userinput = userinput.ToUpper();
                foreach (var menuItem in MenuItems)
                {
                    if (menuItem.Shortcut.ToUpper() == userinput)
                    {
                        return menuItem;
                    }
                }

                Console.WriteLine("Please enter something from the selection.");
                Console.WriteLine();
            }
        } while (true);
    }

    private void DisplayMenu()
    {
        Console.WriteLine(MenuHeader);
        Console.WriteLine(_menuDivider);
        foreach (var t in MenuItems)
        {
            Console.WriteLine(t);
        }

        Console.WriteLine();

        Console.Write(">");
    }
}