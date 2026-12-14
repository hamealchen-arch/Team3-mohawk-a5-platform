using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Jumpscare
    {
        Texture2D FREDDY;
        public void Setup()
        {
            FREDDY = Graphics.LoadTexture("Assets/FREDDY2.png");
        }

        public void Update()
        {
            Graphics.Draw(FREDDY, 0, 0);
        }


    }
}
