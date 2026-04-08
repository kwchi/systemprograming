using System.Collections;
using System.Drawing;
using System.Reflection;

namespace Lab5
{
    public class Movie
    {
        //4 властивості різних типів
        public string Title { get; set; }
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public List<string> Actors { get; set; }

        //Конструктор 1: Без параметрів
        public Movie()
        {
            Title = "Невідомий фільм";
            ReleaseYear = 2000;
            Rating = 0.0;
            Actors = new List<string>();
        }

        //Конструктор 2: З параметрами
        public Movie(string title, int releaseYear, double rating, List<string> actors)
        {
            Title = title;
            ReleaseYear = releaseYear;
            Rating = rating;
            Actors = actors;
        }

        // 3 методи
        public void Play() 
        { 
            MessageBox.Show($"Фільм \"{Title}\" запущено."); 
        }
        
        public void Stop() 
        { 
            MessageBox.Show($"Фільм \"{Title}\" зупинено."); 
        }
        
        public void AddActor(string actorName) 
        { 
            Actors.Add(actorName); 
        }
    }

    public partial class Form1 : Form
    {
        private Button buttonShow = null!;
        private TreeView treeView1 = null!;

        public Form1()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "ЛР 5: Динамічна ідентифікація типів (Кінофільм)";
            this.Size = new Size(450, 400);

            buttonShow = new Button() 
            { 
                Text = "Показати властивості", 
                Location = new Point(20, 20), 
                Size = new Size(250, 30) 
            };
            buttonShow.Click += ButtonShow_Click;

            treeView1 = new TreeView() 
            { 
                Location = new Point(20, 60), 
                Size = new Size(390, 280) 
            };

            this.Controls.Add(buttonShow);
            this.Controls.Add(treeView1);
        }

        // Завдання 4
        private void ButtonShow_Click(object? sender, EventArgs e)
        {
            treeView1.Nodes.Clear();

            Movie myMovie = new Movie("Диявол носить Prada", 2006, 6.9, new List<string> { "Меріл Стріп", "Енн Гетевей", "Емілі Блант", "Стенлі Туччі" });
            Type myType = myMovie.GetType();

            TreeNode rootNode = new TreeNode($"Клас: {myType.Name}");
            treeView1.Nodes.Add(rootNode);

            PropertyInfo[] properties = myType.GetProperties();

            foreach (PropertyInfo prop in properties)
            {
                string propName = prop.Name;
                string propType = prop.PropertyType.Name;
                object? propValue = prop.GetValue(myMovie);

                TreeNode propNode = new TreeNode($"Властивість: {propName} (Тип: {propType})");

                if (propValue is IEnumerable collection && !(propValue is string))
                {
                    TreeNode collectionNode = new TreeNode("Значення (Елементи колекції):");
                    foreach (var item in collection)
                    {
                        collectionNode.Nodes.Add(item.ToString());
                    }
                    propNode.Nodes.Add(collectionNode);
                }
                else
                {
                    propNode.Nodes.Add($"Значення: {propValue}");
                }

                rootNode.Nodes.Add(propNode);
            }

            treeView1.ExpandAll();
        }
    }
}