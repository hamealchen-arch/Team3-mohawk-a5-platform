using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class sounds
    {
        Sound jumpscare;
        Sound background;
        Sound win;


        public void Setup()
        {
            jumpscare = Audio.LoadSound ("Assets/07.Jumpscare (Fredbear).mp3");
            background = Audio.LoadSound("Assets/Erie Ambience largesca.mp3");
            win = Audio.LoadSound("Assets/3-22.Item.mp3");
        }


        public void Update()
        {
            Audio.Play(background);


        }

    }
}
