using ObjCRuntime;
using UIKit;

namespace DistanciaApp;

public class Program
{
    // Ponto de entrada do aplicativo no Mac.
    static void Main(string[] args)
    {
        UIApplication.Main(args, null, typeof(AppDelegate));
    }
}
