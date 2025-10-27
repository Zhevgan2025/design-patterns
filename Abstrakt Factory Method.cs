using System;
interface IUIFactory
{
    IButton CreateButton();
    ICheckbox CreateCheckbox();
}

interface ICheckbox
{
    void Render();
}


class WinButton : IButton
{
    public void Render() => Console.WriteLine("Win Button");
}
class WinCheckbox : ICheckbox
{
    public void Render() => Console.WriteLine("Win Checkbox");
}


class MacBtn : IButton
{
    public void Render() => Console.WriteLine("Mac Button");
}
class MacCheckbox : ICheckbox
{
    public void Render() => Console.WriteLine("Mac Checkbox");
}


class WinFactory : IUIFactory
{
    public IButton CreateButton() => new WinButton();
    public ICheckbox CreateCheckbox() => new WinCheckbox();
}
class MacFactory : IUIFactory
{
    public IButton CreateButton() => new MacBtn();
    public ICheckbox CreateCheckbox() => new MacCheckbox();
}


class Application
{
    private readonly IButton _button;
    private readonly ICheckbox _checkbox;

    public Application(IUIFactory factory)   
    {
        _button = factory.CreateButton();    
        _checkbox = factory.CreateCheckbox();
    }

    public void Render()
    {
        _button.Render();
        _checkbox.Render();
    }
}











