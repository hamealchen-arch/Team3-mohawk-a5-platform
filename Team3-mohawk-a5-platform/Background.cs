using Raylib_cs;
using System;
using System.ComponentModel.Design;
using System.Data;
using System.IO;
using System.Numerics;

// The namespace your code is in.
namespace MohawkGame2D
{
    /// <summary>
    ///     Your game code goes inside this class!
    /// </summary>
    public class Background
    {
        Texture2D Paperpals;
        Texture2D Blood;
        Texture2D Clock;
        Texture2D Moreblood;
        Texture2D wall;
        Texture2D Shading;
        public void Setup()
        {
            Window.SetSize(1200, 800);
            Window.ClearBackground(222, 199, 99);

            Paperpals = Graphics.LoadTexture("Assets/paper pals.png");

            Blood = Graphics.LoadTexture("Assets/blood.png");

            Shading = Graphics.LoadTexture("Assets/shading.png");

            Clock = Graphics.LoadTexture("assets/clocks.png");

            Moreblood = Graphics.LoadTexture("assets/more blood.png");

            wall = Graphics.LoadTexture("assets/wall.png");

        }

        /// <summary>
        ///     Update runs every frame.
        /// </summary>
        public void Update()
        {


            Draw.SetLineSize(0);

            //backrooms lines
            Draw.SetFillColor(255, 220, 99);
            Draw.Rectangle(0, 0, 10, 600);
            Draw.Rectangle(100, 0, 20, 600);
            Draw.Rectangle(200, 0, 20, 600);
            Draw.Rectangle(300, 0, 20, 600);
            Draw.Rectangle(400, 0, 20, 600);
            Draw.Rectangle(500, 0, 20, 600);
            Draw.Rectangle(600, 0, 20, 600);
            Draw.Rectangle(700, 0, 20, 600);
            Draw.Rectangle(790, 0, 20, 600);
            Draw.Rectangle(890, 0, 20, 600);
            Draw.Rectangle(990, 0, 20, 600);
            Draw.Rectangle(1090, 0, 20, 600);
            Draw.Rectangle(1190, 0, 10, 600);

            //row 1
            //wall arrows top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 10, 20, 50, 80, 50);
            Draw.Triangle(260, 10, 230, 50, 290, 50);
            Draw.Triangle(460, 10, 430, 50, 490, 50);
            Draw.Triangle(660, 10, 630, 50, 690, 50);
            Draw.Triangle(860, 10, 830, 50, 890, 50);
            Draw.Triangle(1060, 10, 1030, 50, 1090, 50);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(50, 25, 35, 50, 65, 50);
            Draw.Triangle(260, 25, 245, 50, 275, 50);
            Draw.Triangle(460, 25, 445, 50, 475, 50);
            Draw.Triangle(660, 25, 645, 50, 675, 50);
            Draw.Triangle(860, 25, 845, 50, 875, 50);
            Draw.Triangle(1060, 25, 1045, 50, 1075, 50);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 35, 45, 50, 55, 50);
            Draw.Triangle(260, 35, 255, 50, 265, 50);
            Draw.Triangle(460, 35, 455, 50, 465, 50);
            Draw.Triangle(660, 35, 655, 50, 665, 50);
            Draw.Triangle(860, 35, 855, 50, 865, 50);
            Draw.Triangle(1060, 35, 1055, 50, 1065, 50);

            //row 2
            //wall arrows top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(150, 110, 120, 150, 180, 150);
            Draw.Triangle(360, 110, 330, 150, 390, 150);
            Draw.Triangle(560, 110, 530, 150, 590, 150);
            Draw.Triangle(760, 110, 730, 150, 790, 150);
            Draw.Triangle(960, 110, 930, 150, 990, 150);
            Draw.Triangle(1160, 110, 1130, 150, 1190, 150);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(150, 125, 135, 150, 165, 150);
            Draw.Triangle(360, 125, 345, 150, 375, 150);
            Draw.Triangle(560, 125, 545, 150, 575, 150);
            Draw.Triangle(760, 125, 745, 150, 775, 150);
            Draw.Triangle(960, 125, 945, 150, 975, 150);
            Draw.Triangle(1160, 125, 1145, 150, 1175, 150);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(150, 135, 145, 150, 155, 150);
            Draw.Triangle(360, 135, 355, 150, 365, 150);
            Draw.Triangle(560, 135, 555, 150, 565, 150);
            Draw.Triangle(760, 135, 755, 150, 765, 150);
            Draw.Triangle(960, 135, 955, 150, 965, 150);
            Draw.Triangle(1160, 135, 1155, 150, 1165, 150);


            //row3
            //wall arrows top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 210, 20, 250, 80, 250);
            Draw.Triangle(260, 210, 230, 250, 290, 250);
            Draw.Triangle(460, 210, 430, 250, 490, 250);
            Draw.Triangle(660, 210, 630, 250, 690, 250);
            Draw.Triangle(860, 210, 830, 250, 890, 250);
            Draw.Triangle(1060, 210, 1030, 250, 1090, 250);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(50, 225, 35, 250, 65, 250);
            Draw.Triangle(260, 225, 245, 250, 275, 250);
            Draw.Triangle(460, 225, 445, 250, 475, 250);
            Draw.Triangle(660, 225, 645, 250, 675, 250);
            Draw.Triangle(860, 225, 845, 250, 875, 250);
            Draw.Triangle(1060, 225, 1045, 250, 1075, 250);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 235, 45, 250, 55, 250);
            Draw.Triangle(260, 235, 255, 250, 265, 250);
            Draw.Triangle(460, 235, 455, 250, 465, 250);
            Draw.Triangle(660, 235, 655, 250, 665, 250);
            Draw.Triangle(860, 235, 855, 250, 865, 250);
            Draw.Triangle(1060, 235, 1055, 250, 1065, 250);

            //row 4
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(150, 310, 120, 350, 180, 350);
            Draw.Triangle(360, 310, 330, 350, 390, 350);
            Draw.Triangle(560, 310, 530, 350, 590, 350);
            Draw.Triangle(760, 310, 730, 350, 790, 350);
            Draw.Triangle(960, 310, 930, 350, 990, 350);
            Draw.Triangle(1160, 310, 1130, 350, 1190, 350);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(150, 325, 135, 350, 165, 350);
            Draw.Triangle(360, 325, 345, 350, 375, 350);
            Draw.Triangle(560, 325, 545, 350, 575, 350);
            Draw.Triangle(760, 325, 745, 350, 775, 350);
            Draw.Triangle(960, 325, 945, 350, 975, 350);
            Draw.Triangle(1160, 325, 1145, 350, 1175, 350);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(150, 335, 145, 350, 155, 350);
            Draw.Triangle(360, 335, 355, 350, 365, 350);
            Draw.Triangle(560, 335, 555, 350, 565, 350);
            Draw.Triangle(760, 335, 755, 350, 765, 350);
            Draw.Triangle(960, 335, 955, 350, 965, 350);
            Draw.Triangle(1160, 335, 1155, 350, 1165, 350);

            //row 5
            Draw.Triangle(50, 410, 20, 450, 80, 450);
            Draw.Triangle(260, 410, 230, 450, 290, 450);
            Draw.Triangle(460, 410, 430, 450, 490, 450);
            Draw.Triangle(660, 410, 630, 450, 690, 450);
            Draw.Triangle(860, 410, 830, 450, 890, 450);
            Draw.Triangle(1060, 410, 1030, 450, 1090, 450);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(50, 425, 35, 450, 65, 450);
            Draw.Triangle(260, 425, 245, 450, 275, 450);
            Draw.Triangle(460, 425, 445, 450, 475, 450);
            Draw.Triangle(660, 425, 645, 450, 675, 450);
            Draw.Triangle(860, 425, 845, 450, 875, 450);
            Draw.Triangle(1060, 425, 1045, 450, 1075, 450);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 435, 45, 450, 55, 450);
            Draw.Triangle(260, 435, 255, 450, 265, 450);
            Draw.Triangle(460, 435, 455, 450, 465, 450);
            Draw.Triangle(660, 435, 655, 450, 665, 450);
            Draw.Triangle(860, 435, 855, 450, 865, 450);
            Draw.Triangle(1060, 435, 1055, 450, 1065, 450);



            // gray underneath
            Draw.SetFillColor(150, 150, 150);
            Draw.Rectangle(0, 500, 1200, 800);

            //red lines
            Draw.SetFillColor(255, 75, 75);
            Draw.Rectangle(0, 500, 1200, 60);


            //draw black square top
            Draw.SetFillColor(50, 50, 50);
            Draw.Rectangle(0, 510, 1200, 40);



            //draw white square top
            Draw.SetFillColor(200, 200, 200);
            Draw.Square(20, 510, 20);
            Draw.Square(60, 510, 20);
            Draw.Square(100, 510, 20);
            Draw.Square(140, 510, 20);
            Draw.Square(180, 510, 20);
            Draw.Square(220, 510, 20);
            Draw.Square(260, 510, 20);
            Draw.Square(300, 510, 20);
            Draw.Square(340, 510, 20);
            Draw.Square(380, 510, 20);
            Draw.Square(420, 510, 20);
            Draw.Square(460, 510, 20);
            Draw.Square(500, 510, 20);
            Draw.Square(540, 510, 20);
            Draw.Square(580, 510, 20);
            Draw.Square(620, 510, 20);
            Draw.Square(660, 510, 20);
            Draw.Square(700, 510, 20);
            Draw.Square(740, 510, 20);
            Draw.Square(780, 510, 20);
            Draw.Square(820, 510, 20);
            Draw.Square(860, 510, 20);
            Draw.Square(900, 510, 20);
            Draw.Square(940, 510, 20);
            Draw.Square(980, 510, 20);
            Draw.Square(1020, 510, 20);
            Draw.Square(1060, 510, 20);
            Draw.Square(1100, 510, 20);
            Draw.Square(1140, 510, 20);
            Draw.Square(1180, 510, 20);


            //draw white square bottom
            Draw.SetFillColor(200, 200, 200);
            Draw.Square(0, 530, 20);
            Draw.Square(40, 530, 20);
            Draw.Square(80, 530, 20);
            Draw.Square(120, 530, 20);
            Draw.Square(160, 530, 20);
            Draw.Square(200, 530, 20);
            Draw.Square(240, 530, 20);
            Draw.Square(280, 530, 20);
            Draw.Square(320, 530, 20);
            Draw.Square(360, 530, 20);
            Draw.Square(400, 530, 20);
            Draw.Square(440, 530, 20);
            Draw.Square(480, 530, 20);
            Draw.Square(520, 530, 20);
            Draw.Square(560, 530, 20);
            Draw.Square(600, 530, 20);
            Draw.Square(640, 530, 20);
            Draw.Square(680, 530, 20);
            Draw.Square(720, 530, 20);
            Draw.Square(760, 530, 20);
            Draw.Square(800, 530, 20);
            Draw.Square(840, 530, 20);
            Draw.Square(880, 530, 20);
            Draw.Square(920, 530, 20);
            Draw.Square(960, 530, 20);
            Draw.Square(1000, 530, 20);
            Draw.Square(1040, 530, 20);
            Draw.Square(1080, 530, 20);
            Draw.Square(1120, 530, 20);
            Draw.Square(1160, 530, 20);
            Draw.Square(1200, 530, 20);


            //wall creaks
            Draw.SetLineSize(2);
            Draw.SetLineColor(50,50,50);
            Draw.Line(20, 600, 30, 530);
            Draw.SetLineSize(5);
            Draw.Line(80, 480, 30, 530);
            Draw.Line(30, 530, 50, 550);
            Draw.SetLineSize(7);
            Draw.Line(50, 550, 100, 500);
            Draw.Line(50, 550, 80, 590);
            Draw.SetLineSize(4);
            Draw.Line(600, 500, 450, 520);
            Draw.Line(400, 550, 450, 520);
            Draw.Line(400, 550, 500, 600);
            Draw.Line(400, 550, 350, 500);
            Draw.SetLineSize(5);
            Draw.Line(790, 490, 640, 540);
            Draw.Line(640, 540, 520, 550);
            Draw.Line(500, 600, 520, 550);


            Draw.SetLineColor(225, 190, 69);
            Draw.Line(200, 40, 340, 60);
            Draw.Line(260, 20, 200, 40);
            Draw.Line(340, 60, 450, 50);
            Draw.Line(450, 50, 500, 120);
            Draw.Line(260, 20, 300, 10);
            Draw.Line(200, 40, 170, 60);
            Draw.Line(170, 60, 150, 100);
            Draw.Line(150, 100, 200, 120);
            Draw.Line(340, 60, 300, 70);
            Draw.Line(300, 70, 250, 100);
            Draw.Line(250, 100, 400, 150);
            Draw.Line(400, 150, 500, 120);
            Draw.Line(200, 40, 100, 100);
            Draw.Line(100, 100, 80, 150);

            //draw textures


            Graphics.Draw(Paperpals, 400, 50);

            Graphics.Draw(Blood, 0, 250);

            Graphics.Draw(Clock, 0, 0);

            Graphics.Draw(wall, 0, 0);

            Graphics.Draw(Moreblood, 0, 0);

            //breaks background to trun black
            //Graphics.Draw(Shading, 0, 0);

            Draw.SetLineSize(0);
            Draw.SetFillColor(0, 0, 0, 95);
            Draw.Rectangle(0, 0, 1200, 800);

        }
    }

}