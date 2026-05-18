using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        int count = 0;

        public Form1()
        {
            InitializeComponent();

            this.MouseDown += Form1_MouseDown;
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            count++;

            if (count % 2 == 1)
            {
                TextBox tb = new TextBox();

                tb.Size = new Size(120, 30);

                tb.Location = new Point(
                    e.X - tb.Width,
                    e.Y - tb.Height
                );

                tb.Text = "TextBox " + count;

                this.Controls.Add(tb);
            }
            else
            {
                Button btn = new Button();

                btn.Size = new Size(120, 40);

                btn.Location = new Point(e.X, e.Y);

                btn.Text = "Button " + count;

                this.Controls.Add(btn);
            }
        }
    }
}