using MVC_Визуално.Comtrollers;

namespace MVC_Визуално
{
    public partial class Form1 : Form
    {
        AnimalControllers aniCon = new AnimalControllers();
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            int age = int.Parse(textBox2.Text);
            string result;
            if (radioButton1.Checked)
            {
                result = aniCon.AddDog(name, age);
            }
            else if (radioButton2.Checked)
            {
                result = aniCon.AddCat(name, age);
            }
            else
            {
                result = "Choose an animal";
            }
            textBox1.Clear();
            textBox2.Clear();
            listBox1.Items.Clear();
            listBox1.Items.Add(result);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var item in aniCon.PrintAllAni())
            {
                listBox1.Items.Add(item);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach(var item in aniCon.MakethemSound())
            {
                listBox1.Items.Add(item);
            }
        }
    }
}
