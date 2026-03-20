using System.Windows.Forms;

public abstract class Handler
{
    protected Handler next;

    public void SetNext(Handler nextHandler)
    {
        next = nextHandler;
    }

    public abstract void Handle(Document doc, ListBox log);
}