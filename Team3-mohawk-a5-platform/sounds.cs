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
            jumpscares = Audio.LoadSound("Fredbear.wav");
            background = Audio.LoadMusic("Assets/Backgroundaudio.wav"); //("Backgroundaudio.wav");
            win = Audio.LoadSound("win.wav");
        }


        public void Update()
        {
            //ts should be empty
        }

        public void Playbg()
        {
            Audio.Play(background);
        }

        public void Playwin()
        {
            Audio.Play(win);
        }

        public void Playjumpscare()
        {
            Audio.Play(jumpscares);
        }

    }
}
