using System.Drawing.Imaging;

namespace task16
{
    public partial class Form1 : Form
    {
        Bitmap bmp;
        Graphics g;
        Point p; 
        Pen pen = new Pen(Color.Black, 5); 
        Pen eraserPen = new Pen(Color.White, 20);
        string currentTool = "Pen";
        public Form1()
        {
            InitializeComponent();
            bmp = new Bitmap(pictureBox1.Width, pictureBox1.Height);
            g = Graphics.FromImage(bmp);
            g.Clear(Color.White);
            pictureBox1.Image = bmp;

            
            comboBox1.Items.AddRange(new string[] { "Black", "Red", "Green", "Blue" });
            comboBox1.SelectedIndex = 0;
            comboBox1.SelectedIndexChanged += (s, e) =>
            {
                switch (comboBox1.SelectedIndex)
                {
                    case 0: pen.Color = Color.Black; break;
                    case 1: pen.Color = Color.Red; break;
                    case 2: pen.Color = Color.Green; break;
                    case 3: pen.Color = Color.Blue; break;
                }
            };

            
            comboBox2.Items.AddRange(new string[] { "Pen", "Rectangle", "Ellipse", "Eraser" });
            comboBox2.SelectedIndex = 0;
            comboBox2.SelectedIndexChanged += (s, e) =>
            {
                currentTool = comboBox2.SelectedItem.ToString();
            };

            
            trackBar1.Scroll += (s, e) =>
            {
                pen.Width = trackBar1.Value;
                label1.Text = "Bold: " + trackBar1.Value.ToString();
            };

            
            pictureBox1.MouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    p = e.Location;
                }
            };

            
            pictureBox1.MouseMove += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                    if (currentTool == "Pen")
                    {
                        g.DrawLine(pen, p, e.Location);
                        p = e.Location;
                        pictureBox1.Refresh();
                    }
                    else if (currentTool == "Eraser")
                    {
                        g.DrawLine(eraserPen, p, e.Location);
                        p = e.Location;
                        pictureBox1.Refresh();
                    }
                }
            };

            
            pictureBox1.MouseUp += (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                {
                   
                    int x = Math.Min(p.X, e.X);
                    int y = Math.Min(p.Y, e.Y);
                    int width = Math.Abs(p.X - e.X);
                    int height = Math.Abs(p.Y - e.Y);

                    if (currentTool == "Rectangle")
                    {
                        g.DrawRectangle(pen, x, y, width, height);
                        pictureBox1.Refresh();
                    }
                    else if (currentTool == "Ellipse")
                    {
                        g.DrawEllipse(pen, x, y, width, height);
                        pictureBox1.Refresh();
                    }
                }
            };
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sv = new SaveFileDialog();
            sv.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
            if (sv.ShowDialog() == DialogResult.OK)
            {
                ImageFormat format = ImageFormat.Png;
                if (sv.FilterIndex == 2)
                {
                    format = ImageFormat.Jpeg;
                }
                bmp.Save(sv.FileName, format);
                MessageBox.Show("Image saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
