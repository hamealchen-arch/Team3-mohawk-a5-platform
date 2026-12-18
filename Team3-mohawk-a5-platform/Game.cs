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

        Fun fun = new Fun();
        /// <summary>
        ///     Setup runs once before the game loop begins.
        /// </summary>
        int locX = 40; //MEANS THE LOCATION ON THE X-AXIS
        int locY = 40; //MEANS THE LOCATION ON THE Y-AXIS
        int player_size = 26; //set the player size in px (16 - 26px recommended)
        int console_ticker = 1; //Tickers up
        int console_cooldown = 15; //This is how many frames must run before the console writes, inorder to not spam the console
        bool sprinting = false; //makes player run twice faster if set to true (aka pressing left-shift)
        bool invincibility = false; //SET THIS TO TRUE IF YOU WANT INVINCIBILITY
        bool visible_box = false; //SET THIS TO TRUE IF YOU WANT TO GET NOTFIED WHEN YOU GO OUT OF BOUNDS
        int jumpscare_timer = 0; //freddy will jump at you for 5 seconds
        bool being_jumped = false; //handles code that involves freddy jumping at you
        int warning = 100; //turns the box red when player out of bounds (for debugging)
        bool WINNER = false; //sets to true if the player WINS!!!! 🧈
        int win_timer = 0; //how long the player is on the win screen. does "nothing" ;)
        bool intense = false; //hmm... this seems unnecessary


        Jumpscare jumpscare = new Jumpscare();
        Sounds sounds = new Sounds();

        Texture2D Butter;
        public void Setup()
        {
            Window.SetTitle("One Maze at Fredrooms 🐻");

            Window.SetSize(1200, 800);

            background.Setup();
            jumpscare.Setup();
            sounds.Setup();
            fun.Setup(); //play on max volume! Or these would be too quiet.
            Audio.SetVolume(sounds.background, 0.025f);
            Audio.SetVolume(sounds.win, 0.1f);
            Audio.SetVolume(sounds.jumpscares, 0.013f);

        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {
            Window.ClearBackground(222, 199, 99); //yellow backrooms background because yes 🤑🚢🎅🏾(we can change this later)(keep)

            if (Audio.IsPlaying(sounds.background) == false)
            {
                sounds.Playbg();
                Console.WriteLine("background music started");

            }

            if (being_jumped == false)
            {

                background.Update();

                Moist_Carpet();
                The_Player(locX, locY);
                Collision_Detection();
            }

            if (being_jumped == true)
            {
                if (jumpscare_timer != -9999) jumpscare_timer++;
                Audio.SetVolume(sounds.background, 0); //temporary mutes bg audio while freddy is jumping you
                if (jumpscare_timer == 3)
                {
                    sounds.Playjumpscare(); //PLAYS JUMPSCARE SOUND ONCE ON FRAME3
                }
                if (jumpscare_timer >= 0 && jumpscare_timer <= 200) jumpscare.Update(false, intense); //Shaking image, when stop shaking is "false"
                if (jumpscare_timer >= 201 && jumpscare_timer <= 300) jumpscare.Update(true, intense); //Still-Freddy image, when stop shaking is "true"
                else if (jumpscare_timer > 300)
                {
                    if (WINNER == false)
                    {
                        being_jumped = false;
                        jumpscare_timer = 0;
                    }
                    else jumpscare_timer = -9999; 
                    Audio.SetVolume(sounds.background, 0.025f);
                }
            }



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


            if (being_jumped == false && WINNER == false) //CODE RELATING TO MOVEMENT IF UR NOT BEING JUMPED BY FREDDY (or won)
            {
                
                if (sprinting == true)
                {
                    Text.Color = Color.Green;
                    Text.Size = 50;
                    Text.Draw("Toggle Sprint: ON", 520, 750);
                    if (Input.IsKeyboardKeyDown(KeyboardKey.W)) locY -= 4;
                    if (Input.IsKeyboardKeyDown(KeyboardKey.A)) locX -= 4;
                    if (Input.IsKeyboardKeyDown(KeyboardKey.S)) locY += 4;
                    if (Input.IsKeyboardKeyDown(KeyboardKey.D)) locX += 4;
                }
                else if (sprinting == false)
                {
                    Text.Color = Color.Red;
                    Text.Size = 40;
                    Text.Draw("Toggle Sprint: OFF", 570, 750);
                    if (Input.IsKeyboardKeyDown(KeyboardKey.W)) locY -= 2;
                    if (Input.IsKeyboardKeyDown(KeyboardKey.A)) locX -= 2;
                    if (Input.IsKeyboardKeyDown(KeyboardKey.S)) locY += 2;
                    if (Input.IsKeyboardKeyDown(KeyboardKey.D)) locX += 2;
                }

            }

            Win();







        } //end update


        public void Moist_Carpet() //this is a function that builds carpets, based on concept
        {
            //comupter screen
            Draw.SetLineColor(25, 25, 25);
            Draw.SetFillColor(25, 25, 25);
            Draw.Rectangle(530, 605, 510, 500);
            Draw.Rectangle(525, 604, 510, 500);
            Draw.Rectangle(520, 603, 510, 500);
            Draw.Rectangle(515, 602, 510, 500);
            Draw.Rectangle(510, 601, 510, 500);
            Draw.SetLineColor(50, 50, 50);
            Draw.SetFillColor(0, 0, 0);
            Draw.Rectangle(495, 600, 510, 500);

            Draw.SetFillColor(182, 159, 49); //brown moist carpet
            Draw.SetLineSize(0); //removes outline


            //location_XY, size_XY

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
            Draw.Rectangle(400, 550, 250, 50); //13th rectangle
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
            Draw.Rectangle(500, 610, 500, 500);


            //control instructions
            Text.Color = Color.White;
            Text.Size = 30;
            Text.Draw("MOVE: w,a,s,d", 530, 640);
            Text.Draw("SPRINT: left-shift", 530, 670);
            Text.Size = 20;
            Text.Color = Color.Red;
            Text.Draw("*WARNING GAME CONTAINS LOUD SOUNDS!", 570, 615);

            fun.update();

        } //end moist carpet





        public void The_Player(int locX, int locY)
        //this is the function that creates the player, for now I'll just use 
        //a dark-blue square since it stands out from the yellow background
        {
            Draw.SetFillColor(6, 7, 67); //dark-blue

            Draw.Rectangle(locX, locY, player_size, player_size);


        } //end the player



        public void Collision_Detection()
        { //name misleading, more like "collision *UN*detection"

            if //Welcome to hell. Essentially this code checks if the player is NOT only touching the funny moist carpets
                ( 
                (locX >= -25 && locY >= -25 && locX <= 150-player_size && locY <= 150-player_size) == false //if player NOT in starting cubby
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
                &&
                (locX >= 50 && locY >= 400 && locX <= 450-player_size && locY <= 450-player_size) == false //NOT 7th rectangle & a bit of the 6/8th
                &&
                (locX >= 50 && locY >= 400 && locX <= 100-player_size && locY <= 550-player_size) == false //NOT 8th rectangle
                &&
                (locX >= 50 && locY >= 500 && locX <= 150-player_size && locY <= 550-player_size) == false //NOT between 8/9
                &&
                (locX >= 100 && locY >= 500 && locX <= 150-player_size && locY <= 750-player_size) == false //NOT 9th rectangle & a bit of the 10th
                &&
                (locX >= 100 && locY >= 700 && locX <= 350-player_size && locY <= 750-player_size) == false //NOT 10th rectangle
                &&
                (locX >= 300 && locY >= 650 && locX <= 350-player_size && locY <= 750-player_size) == false //NOT between 10/11
                &&
                (locX >= 300 && locY >= 650 && locX <= 400-player_size && locY <= 700-player_size) == false //NOT 11th rectangle
                &&
                (locX >= 350 && locY >= 600 && locX <= 400-player_size && locY <= 700-player_size) == false //NOT between 11/12
                &&
                (locX >= 350 && locY >= 600 && locX <= 450-player_size && locY <= 650-player_size) == false //NOT 12th rectangle
                &&
                (locX >= 400 && locY >= 550 && locX <= 450-player_size && locY <= 650-player_size) == false //NOT between 12/13
                &&
                (locX >= 400 && locY >= 550 && locX <= 650-player_size && locY <= 600-player_size) == false //NOT 13th rectangle & a bit of the 14th
                &&
                (locX >= 600 && locY >= 50 && locX <= 650-player_size && locY <= 600-player_size) == false //NOT 14th rectangle, the longest one in the middle of the map
                &&
                (locX >= 600 && locY >= 50 && locX <= 1100-player_size && locY <= 100-player_size) == false //NOT 15th rectangle, and the places between 14/15/16
                &&
                (locX >= 1050 && locY >= 50 && locX <= 1100-player_size && locY <= 250-player_size) == false //NOT 16th rectangle
                &&
                (locX >= 700 && locY >= 200 && locX <= 1100-player_size && locY <= 250-player_size) == false //NOT 17th rectangle, and the place between 16/17/18
                &&
                (locX >= 700 && locY >= 200 && locX <= 750-player_size && locY <= 540-player_size) == false //NOT 18th rectangle & a bit of the 19th
                &&
                (locX >= 700 && locY >= 500 && locX <= 890-player_size && locY <= 540-player_size) == false //NOT 19th rectangle & a bit of the 20th
                &&
                (locX >= 850 && locY >= 340 && locX <= 890-player_size && locY <= 540-player_size) == false //not 20th rectangle i think? connects 19/20/21
                &&
                (locX >= 850 && locY >= 340 && locX <= 1050-player_size && locY <= 380-player_size) == false //NOT 21th rectangle & a bit of the 22nd
                &&
                (locX >= 1010 && locY >= 340 && locX <= 1050-player_size && locY <= 540-player_size) == false //NOT 22th rectangle & a bit of the 23rd
                &&
                (locX >= 1010 && locY >= 500 && locX <= 1090-player_size && locY <= 540-player_size) == false //NOT 24th rectangle, and maybe something else idk
                &&
                (locX >= 1060 && locY >= 500 && locX <= 1090-player_size && locY <= 800-player_size) == false //NOT 25th rectangle, and maybe something else idk
                &&
                (locX >= 1040 && locY >= 660) == false //IF PLAYER NOT AT THE END!!!
                )





            {
                Console.Out.WriteLine("not on carpet!! D:< " + locX.ToString() + ", " + locY.ToString());
                warning = -100;
                if (invincibility == false)
                {
                    locX = 26;
                    locY = 26;

                    
                    being_jumped = true;
                }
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
        } //end collision detection

        public void Win()
        {
            if (locX >= 1040 && locY >= 707 && win_timer <= 666 && win_timer != -9999)
            {
                Draw.SetFillColor(222, 199, 99);
                Draw.Rectangle(0, 0, 1200, 800);
                Butter = Graphics.LoadTexture("Assets/Butter.png");
                Graphics.Draw(Butter, 0, 0);
                Text.Size = 100;
                Text.Color = Color.White;
                Text.Draw("YOU WIN!", 400, 400);
                if (WINNER == false)
                {
                    Audio.SetVolume(sounds.background, 0);
                    sounds.Playwin();
                    WINNER = true;
                    
                }
                win_timer++;
            }
            else if (locX >= 1040 && locY >= 707 && win_timer > 666) //just some code that does nothing, don't worry
            {
                Console.WriteLine("JUST KIDDING!!!");
                Audio.SetVolume(sounds.jumpscares, 0.666f);
                intense = true;
                being_jumped = true;
                win_timer = -9999;
            }
            
        }

    }

}
