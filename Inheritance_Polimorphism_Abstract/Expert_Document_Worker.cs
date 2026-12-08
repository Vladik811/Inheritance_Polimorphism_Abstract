using System;
using System.Collections.Generic;
using System.Text;

namespace Inheritance_Polimorphism_Abstract
{
    public class ExpertDocumentWorker : ProDocumentWorker
    {
        public override void SaveDocument()
        {
            Console.WriteLine("Документ збережено у новому форматі");
        }
    }

}
