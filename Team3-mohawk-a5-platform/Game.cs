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
    public class Game
    {
        Background background = new Background();
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        int locX = 50; //MEANS THE LOCATION ON THE X-AXIS
        int locY = 50; //MEANS THE LOCATION ON THE Y-AXIS



        public void Setup()
        {
            Window.SetTitle("One Maze at Fredrooms 🐻");

            Window.SetSize(1200, 800);

            background.Setup();
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(222, 199, 99); //yellow backrooms background because yes 🤑🚢🎅🏾(we can change this later)(keep)

            background.Update();

            Moist_Carpet();
            The_Player(locX, locY);
            Collision_Detection();

            if (Input.IsKeyboardKeyDown(KeyboardKey.W)) locY -= 7;
            if (Input.IsKeyboardKeyDown(KeyboardKey.A)) locX -= 7;
            if (Input.IsKeyboardKeyDown(KeyboardKey.S)) locY += 7;
            if (Input.IsKeyboardKeyDown(KeyboardKey.D)) locX += 7;

            


        }


        public void Moist_Carpet() //this is a function that builds carpets, based on concept
        {
            Draw.SetFillColor(172, 149, 49); //brown moist carpet
            Draw.SetLineSize(0); //removes outline

            


            Draw.Rectangle(0, 0, 150, 150); //starting top-left square ⭐
            Draw.Rectangle(50, 150, 200, 75); //path attached to bottom of that square
            Draw.Rectangle(250, 0, 75, 225); //build build build
            Draw.Rectangle(325, 0, 125, 50);
            Draw.Rectangle(450, 0, 60, 400); //big long path going down
            Draw.Rectangle(390, 300, 60, 150); //connecting part slightly longer than it needs to be to give the player more leeway near the beginning
            Draw.Rectangle(100, 400, 290, 50); //the player follows left, this point onwards the path is <=50px
            Draw.Rectangle(50, 400, 50, 150);
            Draw.Rectangle(100, 500, 50, 200);

            Draw.Rectangle(100, 700, 250, 50); //bottom-left-most part ⭐⭐
            Draw.Rectangle(300, 650, 100, 50); //this and the part below are sandwiched🥪 between two larger parts to make it look like a staircase👠
            Draw.Rectangle(350, 600, 100, 50); //this and the part above are sandwiched🥪 between two larger parts to make it look like a staircase👠
            Draw.Rectangle(400, 550, 250, 50);
            Draw.Rectangle(600, 50, 50, 550); //REALLY big long path going up
            Draw.Rectangle(650, 50, 400, 50);

            Draw.Rectangle(1050, 50, 50, 200); //top-right-most part ⭐⭐⭐
            Draw.Rectangle(750, 200, 300, 50);
            Draw.Rectangle(700, 200, 50, 300);
            Draw.Rectangle(700, 500, 150, 40); //starts being 40 px tall
            Draw.Rectangle(850, 380, 40, 160); //this one is 40 px wide
            Draw.Rectangle(850, 340, 160, 40);
            Draw.Rectangle(1010, 340, 40, 160);
            Draw.Rectangle(1010, 500, 80, 40);
            Draw.Rectangle(1060, 540, 30, 120); //player tries to squeeze between 30 px

            Draw.Rectangle(1040, 660, 160, 140); //ending part ⭐⭐⭐⭐




            Draw.SetFillColor(111, 11, 11);
            Draw.Rectangle(500, 500, 500, 500);

        }





        public void The_Player(int locX, int locY)
        //this is the function that creates the player, for now I'll just use 
        //a dark-blue square since it stands out from the yellow background
        {
            Draw.SetFillColor(6, 7, 67); //dark-blue

            Draw.Rectangle(locX, locY, 26, 26); //26px because that my fav number 🤑


        }



        public void Collision_Detection()
        {
            
            if ((locX < 150 && locY < 150) == false)
            {
                //locX = 26;
                //locY = 26;
            }



            if ((locX > 475 && locY > 475 && locX < 1000 && locY < 1000) == true)
            {
                locX = 26;
                locY = 26;
            }
        }

    }

}
