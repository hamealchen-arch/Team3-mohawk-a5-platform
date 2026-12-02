using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Jumpscare
    {
        Texture2D FREDDY;
        public void Setuop()
        {
            FREDDY = Graphics.LoadTexture("Assets/FREDDY.png");
        }

        public void Update()
        {
            Graphics.Draw(FREDDY, 0, 0);
        }


    }
}
