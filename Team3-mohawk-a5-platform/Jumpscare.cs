using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Jumpscare
    {
        Texture2D FREDDY;
        int shaking = 0; //makes freddy shake instead of being still so it's more scarier that way
        
        public void Setup()
        {
            FREDDY = Graphics.LoadTexture("Assets/FREDDY2.png");
        }

        public void Update(bool stopshaking, bool intense)
        {
            Graphics.Draw(FREDDY, shaking, 0);

            if (stopshaking == false && intense == false)
            {
                shaking = shaking + 15;
                if (shaking > 30) shaking = -45;
            }
            else if (stopshaking == false && intense == true)
            {
                shaking = shaking + 15 * 3;
                if (shaking > 30 * 3) shaking = -45 * 3;
            }



        }


    }
}
