using System;
using System.Windows.Forms;
using AutoPKLogin.Forms;

namespace AutoPKLogin
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}
