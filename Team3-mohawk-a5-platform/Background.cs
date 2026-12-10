using Raylib_cs;
using System;
using System.ComponentModel.Design;
using System.Data;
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
        Texture2D Shading;
        public void Setup()
        {
            Window.SetSize(1200, 800);
            Window.ClearBackground(222, 199, 99);

            Paperpals = Graphics.LoadTexture("Assets/paper pals.png");

            Blood = Graphics.LoadTexture("Assets/blood.png");

            Shading = Graphics.LoadTexture("Assets/shading.png");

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
            Draw.Rectangle(790, 0, 10, 600);

            //row 1
            //wall arrows top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 10, 20, 50, 80, 50);
            Draw.Triangle(260, 10, 230, 50, 290, 50);
            Draw.Triangle(460, 10, 430, 50, 490, 50);
            Draw.Triangle(660, 10, 630, 50, 690, 50);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(50, 25, 35, 50, 65, 50);
            Draw.Triangle(260, 25, 245, 50, 275, 50);
            Draw.Triangle(460, 25, 445, 50, 475, 50);
            Draw.Triangle(660, 25, 645, 50, 675, 50);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 35, 45, 50, 55, 50);
            Draw.Triangle(260, 35, 255, 50, 265, 50);
            Draw.Triangle(460, 35, 455, 50, 465, 50);
            Draw.Triangle(660, 35, 655, 50, 665, 50);

            //row 2
            //wall arrows top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(150, 110, 120, 150, 180, 150);
            Draw.Triangle(360, 110, 330, 150, 390, 150);
            Draw.Triangle(560, 110, 530, 150, 590, 150);
            Draw.Triangle(760, 110, 730, 150, 790, 150);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(150, 125, 135, 150, 165, 150);
            Draw.Triangle(360, 125, 345, 150, 375, 150);
            Draw.Triangle(560, 125, 545, 150, 575, 150);
            Draw.Triangle(760, 125, 745, 150, 775, 150);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(150, 135, 145, 150, 155, 150);
            Draw.Triangle(360, 135, 355, 150, 365, 150);
            Draw.Triangle(560, 135, 555, 150, 565, 150);
            Draw.Triangle(760, 135, 755, 150, 765, 150);


            //row3
            //wall arrows top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 210, 20, 250, 80, 250);
            Draw.Triangle(260, 210, 230, 250, 290, 250);
            Draw.Triangle(460, 210, 430, 250, 490, 250);
            Draw.Triangle(660, 210, 630, 250, 690, 250);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(50, 225, 35, 250, 65, 250);
            Draw.Triangle(260, 225, 245, 250, 275, 250);
            Draw.Triangle(460, 225, 445, 250, 475, 250);
            Draw.Triangle(660, 225, 645, 250, 675, 250);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(50, 235, 45, 250, 55, 250);
            Draw.Triangle(260, 235, 255, 250, 265, 250);
            Draw.Triangle(460, 235, 455, 250, 465, 250);
            Draw.Triangle(660, 235, 655, 250, 665, 250);

            //row 4
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(150, 310, 120, 350, 180, 350);
            Draw.Triangle(360, 310, 330, 350, 390, 350);
            Draw.Triangle(560, 310, 530, 350, 590, 350);
            Draw.Triangle(760, 310, 730, 350, 790, 350);
            // arrow gaps top row
            Draw.SetFillColor(222, 199, 90);
            Draw.Triangle(150, 325, 135, 350, 165, 350);
            Draw.Triangle(360, 325, 345, 350, 375, 350);
            Draw.Triangle(560, 325, 545, 350, 575, 350);
            Draw.Triangle(760, 325, 745, 350, 775, 350);
            //wall arrow bottom top row
            Draw.SetFillColor(255, 220, 99);
            Draw.Triangle(150, 335, 145, 350, 155, 350);
            Draw.Triangle(360, 335, 355, 350, 365, 350);
            Draw.Triangle(560, 335, 555, 350, 565, 350);
            Draw.Triangle(760, 335, 755, 350, 765, 350);



            // gray underneath
            Draw.SetFillColor(150, 150, 150);
            Draw.Rectangle(0, 400, 800, 600);

            //red lines
            Draw.SetFillColor(255, 75, 75);
            Draw.Rectangle(0, 400, 800, 60);


            //draw black square top
            Draw.SetFillColor(50, 50, 50);
            Draw.Rectangle(0, 410, 800, 40);



            //draw white square top
            Draw.SetFillColor(200, 200, 200);
            Draw.Square(20, 410, 20);
            Draw.Square(60, 410, 20);
            Draw.Square(100, 410, 20);
            Draw.Square(140, 410, 20);
            Draw.Square(180, 410, 20);
            Draw.Square(220, 410, 20);
            Draw.Square(260, 410, 20);
            Draw.Square(300, 410, 20);
            Draw.Square(340, 410, 20);
            Draw.Square(380, 410, 20);
            Draw.Square(420, 410, 20);
            Draw.Square(460, 410, 20);
            Draw.Square(500, 410, 20);
            Draw.Square(540, 410, 20);
            Draw.Square(580, 410, 20);
            Draw.Square(620, 410, 20);
            Draw.Square(660, 410, 20);
            Draw.Square(700, 410, 20);
            Draw.Square(740, 410, 20);
            Draw.Square(780, 410, 20);


            //draw white square bottom
            Draw.SetFillColor(200, 200, 200);
            Draw.Square(0, 430, 20);
            Draw.Square(40, 430, 20);
            Draw.Square(80, 430, 20);
            Draw.Square(120, 430, 20);
            Draw.Square(160, 430, 20);
            Draw.Square(200, 430, 20);
            Draw.Square(240, 430, 20);
            Draw.Square(280, 430, 20);
            Draw.Square(320, 430, 20);
            Draw.Square(360, 430, 20);
            Draw.Square(400, 430, 20);
            Draw.Square(440, 430, 20);
            Draw.Square(480, 430, 20);
            Draw.Square(520, 430, 20);
            Draw.Square(560, 430, 20);
            Draw.Square(600, 430, 20);
            Draw.Square(640, 430, 20);
            Draw.Square(680, 430, 20);
            Draw.Square(720, 430, 20);
            Draw.Square(760, 430, 20);
            Draw.Square(800, 430, 20);


            //wall creaks
            Draw.SetLineSize(2);
            Draw.SetLineColor(100, 100, 100);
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


            Graphics.Draw(Paperpals, 0, 0);

            Graphics.Draw(Blood, 0, 0);

            //breaks background to trun black
            //Graphics.Draw(Shading, 0, 0);

        }
    }

}