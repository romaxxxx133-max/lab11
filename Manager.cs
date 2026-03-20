using System.Windows.Forms;

namespace lab11
{
    public class Manager : Handler
    {
        public override void Handle(Document doc, ListBox log)
        {
            if (doc.Name.Length < 3)
            {
                log.Items.Add("Керівник відхилив документ: " + doc.Name);
                return;
            }

            log.Items.Add("Керівник погодив документ: " + doc.Name);

            if (next != null)
                next.Handle(doc, log);
        }
    }
}