using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLHienvatnet.Helpers
{
    public static class UiHelper
    {
        public static Label CreateLabel(
            string text, int x, int y, int width, int height,
            float fontSize = 10F, bool bold = false)
        {
            Label label = new Label();

            label.Text = text;
            label.Location = new Point(x, y);
            label.Size = new Size(width, height);
            label.Font = bold
                ? Theme.FontMedium(fontSize)
                : Theme.FontRegular(fontSize);
            label.ForeColor = Theme.Text;
            label.TextAlign = ContentAlignment.MiddleLeft;

            return label;
        }

        public static TextBox CreateTextBox(
            int x, int y, int width, int height = 36)
        {
            TextBox textBox = new TextBox();

            textBox.Location = new Point(x, y);
            textBox.Size = new Size(width, height);
            textBox.Font = Theme.FontRegular(10F);
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = Color.White;
            textBox.ForeColor = Theme.Text;

            return textBox;
        }

        public static Button CreateButton(
            string text, int x, int y, int width, int height,
            Color backColor)
        {
            Button button = new Button();

            button.Text = text;
            button.Location = new Point(x, y);
            button.Size = new Size(width, height);

            Theme.StyleButton(button, backColor, Color.White);

            return button;
        }

        public static Panel CreatePanel(
            int x, int y, int width, int height, Color backColor)
        {
            Panel panel = new Panel();

            panel.Location = new Point(x, y);
            panel.Size = new Size(width, height);
            panel.BackColor = backColor;

            return panel;
        }
    }
}
