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
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        int locX = 50; //MEANS THE LOCATION ON THE X-AXIS
        int locY = 50; //MEANS THE LOCATION ON THE Y-AXIS
        int player_size = 20; //set the player size in px
        int warning = 100;
        int console_ticker = 1; //Tickers up
        int console_cooldown = 15; //This is how many frames must run before the console writes, inorder to not spam the console
        bool sprinting = false;
        

        public void Setup()
        {
            Window.SetTitle("One Maze at Fredrooms 🐻");

            Window.SetSize(1200, 800);
        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(222, 199, 99); //yellow backrooms background because yes 🤑🚢🎅🏾(we can change this later)

            Moist_Carpet();
            The_Player(locX, locY);
            Collision_Detection();



            if (Input.IsKeyboardKeyPressed(KeyboardKey.LeftShift) && sprinting == false) 
            {
                Console.WriteLine("run rabbit"); //oh, forgive me afton, oh, a minor's dead. you put me in this maze, i had to claw right out.
                sprinting = true;
            } 
            else if (Input.IsKeyboardKeyPressed(KeyboardKey.LeftShift) && sprinting == true)
            {
                Console.WriteLine("trudge tortoise");
                sprinting = false;
            }
            

            if (sprinting == true)
            {
                Text.Size = 50;
                Text.Draw("Toggle Sprint: ON", 520, 650);
                if (Input.IsKeyboardKeyDown(KeyboardKey.W)) locY -= 6;
                if (Input.IsKeyboardKeyDown(KeyboardKey.A)) locX -= 6;
                if (Input.IsKeyboardKeyDown(KeyboardKey.S)) locY += 6;
                if (Input.IsKeyboardKeyDown(KeyboardKey.D)) locX += 6;
            }
            else if (sprinting == false)
            {
                Text.Size = 40;
                Text.Draw("Toggle Sprint: OFF", 570, 650);
                if (Input.IsKeyboardKeyDown(KeyboardKey.W)) locY -= 2;
                if (Input.IsKeyboardKeyDown(KeyboardKey.A)) locX -= 2;
                if (Input.IsKeyboardKeyDown(KeyboardKey.S)) locY += 2;
                if (Input.IsKeyboardKeyDown(KeyboardKey.D)) locX += 2;
            }



        }


        public void Moist_Carpet() //this is a function that builds carpets, based on concept
        {
            Draw.SetFillColor(172, 149, 49); //brown moist carpet
            Draw.SetLineSize(1); //removes outline
            

            
            //location_XY, size_XY

            Draw.Rectangle(0, 0, 150, 150); //starting top-left square ⭐
            Draw.Rectangle(50, 150, 200, 75); //path attached to bottom of that square
            Draw.Rectangle(250, 0, 75, 225); //build build build
            Draw.Rectangle(325, 0, 125, 50);
            Draw.Rectangle(450, 0, 60, 400); //big long path going down
            Draw.Rectangle(390, 300, 60, 150); //connecting part slightly longer than it needs to be to give the player more leeway near the beginning
            

            Draw.SetFillColor(131, 13, 131); //RECTANGLES BEYOND THIS POINT DO NOT HAVE COLLISION DETECTION PROPERLY SET UP YET
            //Purple Guy peed on the carpets chat 🗣🔥🔥🔥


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




            Draw.SetFillColor(111 - warning, 111 + warning, 11, 127);
            Draw.Rectangle(500, 500, 500, 500);

        }





        public void The_Player(int locX, int locY)
        //this is the function that creates the player, for now I'll just use 
        //a dark-blue square since it stands out from the yellow background
        {
            Draw.SetFillColor(6, 7, 67); //dark-blue

            Draw.Rectangle(locX, locY, player_size, player_size);


        }



        public void Collision_Detection()
        { //name misleading, more like "collision *UN*detection"

            if //Welcome to hell. Essentially this spaghetti code checks if the player is NOT only touching the funny moist carpets
                ( 
                (locX >= -13 && locY >= -13 && locX <= 150-player_size && locY <= 150-player_size) == false //if player NOT in starting cubby
                &&
                (locX >= 50 && locY >= 150-player_size && locX <= 150-player_size && locY <= 150) == false //if player NOT between 1/2
                &&
                (locX >= 50 && locY >= 150 && locX <= 250-player_size && locY <= 225-player_size) == false //if player NOT in 2nd rectangle
                &&
                (locX >= 250-player_size && locY >= 150 && locX <= 250 && locY <= 225-player_size) == false //if player NOT between 2/3
                &&
                (locX >= 250 && locY >= 0 && locX <= 325-player_size && locY <= 225-player_size) == false //if player NOT in 3rd rectangle
                &&
                (locX >= 325-player_size && locY >= 0 && locX <= 456 && locY <= 50-player_size) == false //if player NOT between 3/4/5
                &&
                (locX >= 325 && locY >= 0 && locX <= 510-player_size && locY <= 50-player_size) == false //NOT 4th rectangle & a bit of the 5th
                &&
                (locX >= 450 && locY >= 0 && locX <= 510-player_size && locY <= 400-player_size) == false //NOT 5th rectangle, the big long (very long!) hallway
                &&
                (locX >= 450-player_size && locY >= 300 && locX <= 450 && locY <= 400-player_size) == false //NOT between 5/6
                &&
                (locX >= 390 && locY >= 300 && locX <= 450-player_size && locY <= 450-player_size) == false //NOT 6th rectangle
                )


            {
                Console.Out.WriteLine("not on carpet!! D:< " + locX.ToString() + ", " + locY.ToString());
                warning = -100;
                //locX = 26;
                //locY = 26;
            }

            else
            {
                if (console_ticker > console_cooldown)
                {
                    
                    Console.WriteLine("safe :DDD Current-Coords: " + locX.ToString() + ", " + locY.ToString());
                    console_ticker = 1;
                }
                warning = 100;
                console_ticker++;
            }









            //the below code is just regarding the red square
            if ((locX > 500-player_size && locY > 500-player_size && locX < 1000 && locY < 1000) == true)
            {
                locX = 26;
                locY = 26;
            }
        }

    }

}
