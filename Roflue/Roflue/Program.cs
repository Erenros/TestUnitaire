// See https://aka.ms/new-console-template for more information
using FF7_Temporary;
using Roflue;
using System.Drawing.Printing;

class Program
{
    public static void Main()
    {


        GameManager.GetInstance().InitGame();
        GameManager.GetInstance().GameLoop();
    }
}