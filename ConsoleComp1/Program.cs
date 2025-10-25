using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleComp1.View;

namespace ConsoleComp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var tela = new Olhar();
            tela.ExibirMenu();
        }
    }
}
