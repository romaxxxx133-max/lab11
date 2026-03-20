using System.Windows.Forms;

public class Director : Handler
{
    public override void Handle(Document doc, ListBox log)
    {
        log.Items.Add("Директор затвердив документ: " + doc.Name);
    }
}