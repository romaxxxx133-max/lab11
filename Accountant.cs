using System.Windows.Forms;

public class Accountant : Handler
{
    public override void Handle(Document doc, ListBox log)
    {
        log.Items.Add("Бухгалтерія перевірила документ: " + doc.Name);

        if (next != null)
            next.Handle(doc, log);
    }
}