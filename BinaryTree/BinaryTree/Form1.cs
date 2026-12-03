using System;
using System.Drawing;
using System.Windows.Forms;

namespace BinaryTree
{
    public partial class Form1 : Form
    {
        BST tree = new BST();

        public Form1()
        {
            InitializeComponent();
            panel1.AutoScroll = true;
            panel1.AutoScrollMinSize = new Size(1200, 800);
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int val))
            {
                tree.Insert(val);
                textBox1.Clear();
                panel1.Invalidate();
            }
            else
            {
                MessageBox.Show("Wpisz poprawną liczbę!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (int.TryParse(textBox1.Text, out int val))
            {
                tree.Delete(val);
                textBox1.Clear();
                panel1.Invalidate();
            }
            else
            {
                MessageBox.Show("Wpisz liczbę do usunięcia!");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
            if (tree.Root != null)
            {
                Point scrollPos = panel1.AutoScrollPosition;
                WypiszDrzewo(e.Graphics, tree.Root, 600 + scrollPos.X, 20 + scrollPos.Y, 120);
            }
        }

        private int WypiszDrzewo(Graphics g, Node node, int x, int y, int offset)
        {
            if (node == null) return y;

            g.DrawString("Wartość: " + node.Value, this.Font, Brushes.Black, x, y);
            y += 22;

            y = WypiszDrzewo(g, node.Left, x - offset, y, Math.Max(30, offset / 2));
            y = WypiszDrzewo(g, node.Right, x + offset, y, Math.Max(30, offset / 2));

            return y;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}