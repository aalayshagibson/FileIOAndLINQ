using System;
using System.Windows.Forms;
using FileIOAndLINQ.PresentationLayer;

namespace FileIOAndLINQ
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmVerseList());
        }
    }
}

