// See https://aka.ms/new-console-template for more information
using FF7_Temporary;

class Program
{
    public static void Main()
    {
        GameManager.GetInstance().InitGame();
        GameManager.GetInstance().GameLoop();
    }
}