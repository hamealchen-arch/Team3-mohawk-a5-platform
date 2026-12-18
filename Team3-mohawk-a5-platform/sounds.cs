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
            jumpscares = Audio.LoadSound("Assets/Fredbear.wav");
            background = Audio.LoadMusic("Assets/Backgroundaudio.wav");
            win = Audio.LoadSound("Assets/win.wav");
            Console.WriteLine("loaded? prob not but pls");
        }


        public void Update()
        {
            //ts should be empty
        }

        public void Playbg()
        {
            Audio.Play(background);
            Console.WriteLine("bg");
        }

        public void Playwin()
        {
            Audio.Play(win);
            Console.WriteLine("win");
        }

        public void Playjumpscare()
        {
            Audio.Play(jumpscares);
            Console.WriteLine("BOO");
        }

    }
}
