using System;
using System.Collections.Generic;
using System.Text;

namespace MohawkGame2D
{
    public class Sounds
    {
        public Sound jumpscares;
        public Music background;
        public Sound win;


        public void Setup()
        {
            jumpscares = Audio.LoadSound ("Assets/07.Jumpscare (Fredbear).mp3");
            background = Audio.LoadMusic("Assets/Erie Ambience largesca.mp3");
            win = Audio.LoadSound("Assets/3-22.Item.mp3");
        }


        public void Update()
        {
            Audio.Play(jumpscares);


        }

        public void Playbg()
        {
            Audio.Play(background);
        }

        public void Playwin()
        {
            Audio.Play(win);
        }

    }
}
