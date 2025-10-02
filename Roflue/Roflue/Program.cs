// See https://aka.ms/new-console-template for more information
using Roflue;
using System.Drawing.Printing;

class Program
{
    public static void Main()
    {
        GameManager.Instance.InitGame();
        GameManager.Instance.GameLoop();
    }
}