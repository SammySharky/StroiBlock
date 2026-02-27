using System;
using System.Windows.Forms;
using OfficeOpenXml; 

namespace StroiBlock2
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            ExcelPackage.License.SetNonCommercialPersonal("Приложение СтройБлок");

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FolderMain.Formlog());
        }
    }
}
