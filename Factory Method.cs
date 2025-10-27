using System;
interface IButton
{
    void Render();
}

class WindowsButton : IButton
{
    public void Render() => Console.WriteLine("Render Windows Button");
}
class MacButton : IButton
{
    public void Render() => Console.WriteLine("Render Mac Button");
}


abstract class Dialog
{
    public void Show()                       
    {
        var btn = CreateButton();            
        btn.Render();                        
    }

    protected abstract IButton CreateButton(); 
}


class WindowsDialog : Dialog
{
    protected override IButton CreateButton() => new WindowsButton();
}
class MacDialog : Dialog
{
    protected override IButton CreateButton() => new MacButton();
}





