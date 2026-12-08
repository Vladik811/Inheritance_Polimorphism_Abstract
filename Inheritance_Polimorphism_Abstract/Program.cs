using Inheritance_Polimorphism_Abstract;

Console.WriteLine("Вкажіть ключ доступу (pro/exp): ");
string key = Console.ReadLine();

DocumentWorker worker = null;

if (key == "pro")
{
    worker = new ProDocumentWorker();
}
else if (key == "exp")
{
    worker = new ExpertDocumentWorker();
}
else
{
    worker = new DocumentWorker();
}

worker.OpenDocument();
worker.EditDocument();
worker.SaveDocument();