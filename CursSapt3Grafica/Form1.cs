namespace CursSapt3Grafica
{
    public partial class Form1 : Form
    {
        Graphics graphics;
        Bitmap bitmap;
        Poligon test;
        Poligon testDerivat;


        public void Recursiv(Poligon x)
        {
         
            if (x.Area() > 1)
            {
                x.Draw(Pens.Black, graphics);
                x= x.DerivatVarignon(1,7);
                Recursiv(x);
            }
        }

        public Form1()
        {
            InitializeComponent();
            bitmap = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            graphics = Graphics.FromImage(bitmap);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            test = new Poligon(@"../../../DateIn.txt");
            test.Draw(Pens.Red, graphics);
            //testDerivat = test.DerivatVarignon();
            //testDerivat.Draw(Pens.Blue, graphics);
            Recursiv(test);
            pictureBox1.Image = bitmap;
            //textBox1.Text = test.Area().ToString();
            //textBox2.Text = testDerivat.Area().ToString();
        }
    }
}
