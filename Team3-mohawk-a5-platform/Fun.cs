// Include the namespaces (code libraries) you need below.
using System;
using System.Numerics;
using System.Security.Cryptography.X509Certificates;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Fun
    {

        public void Setup()
        {
        }

        public void update()
        {
            Draw.SetFillColor(106, 50, 159, 90);
            Draw.Circle(960, 720, 20);
            Draw.Rectangle(965, 690, 10, 20);
            Draw.Circle(950,685, 8);
            Draw.Rectangle(925, 680, 20, 10);
            Draw.Rectangle(945, 690, 10, 20);
            Draw.Circle(970, 685, 8);
            Draw.Rectangle(965, 665, 10, 20);
            Draw.SetFillColor(Color.Green);
            Draw.Circle(968, 718, 5);
            Draw.Circle(953, 718, 5);


            Text.Color = Color.Magenta;
            Text.Size = 40;
            Text.Draw("HAVE FUN", 530, 710);
        }

    }
}