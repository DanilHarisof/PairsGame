using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media.Imaging;
using Avalonia.Threading;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Timers;
using System.Xml.Linq;

namespace Pairs
{
    public partial class MainWindow : Window
    {
        static Random rnd = new Random();
        DispatcherTimer timer = new DispatcherTimer();
        TimeSpan time = new TimeSpan();
        string[,] elements;
        List<String> pictures = new List<String>();

        int count = 0;
        (int, int) Size = (0, 0);
        (int, int) Cord1 = (0, 0);
        object? link1 = null;
        object? link2 = null;
        string pressed = "";
        public MainWindow()
        {
            InitializeComponent();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
        }


        private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            Field.Children.Clear();
            Output.Content = "";
            pictures = new List<string>() { "Ball", "Book", "Car", "Chair", "Comp", "Cutters", "Table", "Tree" };
            if (Input.Text == "4x4")
            {
                Size = (4, 4);
            }
            else if (Input.Text == "3x2")
            {
                Size = (3, 2);
            }
            else
            {
                Output.Content = "Введите размер поля!";
            }

            elements = new string[Size.Item2, Size.Item1];

            UniformGrid grid = new UniformGrid();
            
            grid.Columns = Size.Item1;
            for (int i = 0; i < Size.Item1 * Size.Item2; i++)
            {
                Image kletka = new Image()
                {
                    Source = new Bitmap(@"..\..\..\images\black.png"),
                    Name = "" + i % Size.Item1 + i / Size.Item1,
                    Width = 50,
                    Height = 50
                };
                kletka.Tapped += Kletka_Tapped; ;
                grid.Children.Add(kletka);
            }
            Field.Children.Add(grid);
            grid.Width = Size.Item1 * 50;
            grid.Height = Size.Item2 * 52;

            NewGame();

            time = new TimeSpan();
            timer.Start();
        }

        void NewGame()
        {
            for (int i = 0; i < Size.Item1 * Size.Item2 / 2; i++)
            {
                int stroka = rnd.Next(0, Size.Item2);
                int stolb = rnd.Next(0, Size.Item1);
                string pair = "";
                while (elements[stroka, stolb] != null)
                {
                    stroka = rnd.Next(0, Size.Item2);
                    stolb = rnd.Next(0, Size.Item1);
                }

                elements[stroka, stolb] = pictures[rnd.Next(0, 8 - i)];
                pair = elements[stroka, stolb];
                while (elements[stroka, stolb] != null)
                {
                    stroka = rnd.Next(0, Size.Item2);
                    stolb = rnd.Next(0, Size.Item1);
                }
                elements[stroka, stolb] = pair;
                pictures.Remove(pair);
            }
        }

        private void Kletka_Tapped(object? sender, Avalonia.Input.TappedEventArgs e)
        {
            int y = int.Parse((sender as Image).Name[1].ToString());
            int x = int.Parse((sender as Image).Name[0].ToString());

            if (elements[y, x] != null && pressed == "")
            {
                (sender as Image).Source = new Bitmap(@$"..\..\..\images\{elements[y, x]}.png");
                if (link1 != null) (link1 as Image).Source = new Bitmap(@"..\..\..\images\black.png");
                if (link2 != null) (link2 as Image).Source = new Bitmap(@"..\..\..\images\black.png");
                pressed = elements[y, x];
                link1 = sender;
                Cord1 = (y, x);
            }
            else if (elements[y, x] != null && pressed == elements[y, x])
            {
                count++;
                (sender as Image).Source = new Bitmap(@$"..\..\..\images\{elements[y, x]}.png");
                elements[y, x] = null;
                elements[Cord1.Item1, Cord1.Item2] = null;
                pressed = "";

                link1 = null;
                link2 = null;

                if (count == Size.Item1 * Size.Item2 / 2)
                {
                    Output.Content = "Вы победили!";
                    timer.Stop();
                }
            }
            else if (elements[y, x] != null && pressed != elements[y, x])
            {
                (sender as Image).Source = new Bitmap(@$"..\..\..\images\{elements[y, x]}.png");
                link2 = sender;

                pressed = "";
            }
        }

        private void Timer_Tick(object? sender, EventArgs e)
        {
            time += TimeSpan.FromSeconds(1);
            Timer.Content = "Прошло: " + time.ToString(@"mm\:ss");
        }
    }
}