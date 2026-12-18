using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    public partial class Form2 : Form
    {
        private readonly Dictionary<int, CatDto> _catsById;

        public Form2(Dictionary<string, List<CatDto>> groups)
        {
            InitializeComponent();

            _catsById = groups.Values
                .SelectMany(cats => cats)
                .ToDictionary(cat => cat.Id);

            LoadGroups(groups);
        }

        private void LoadGroups(Dictionary<string, List<CatDto>> groups)
        {
            listBoxGroups.Items.Clear();

            foreach (var group in groups)
            {
                listBoxGroups.Items.Add($"===== {group.Key} =====");

                foreach (CatDto cat in group.Value)
                {
                    listBoxGroups.Items.Add($"{cat.Id} | {cat.Name} | {cat.Age} лет");
                }
            }
        }

        private void listBoxGroups_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxGroups.SelectedIndex == -1)
                return;

            string selected = listBoxGroups.SelectedItem.ToString();

            if (selected.StartsWith("==="))
                return;

            string[] parts = selected.Split('|');

            if (parts.Length < 2)
                return;

            if (!int.TryParse(parts[0].Trim(), out int id))
                return;

            if (_catsById.TryGetValue(id, out CatDto cat))
            {
                ShowPictureByColor(cat.Color);
            }
        }

        private void ShowPictureByColor(string color)
        {
            string fileName = "";

            switch ((color ?? "").Trim().ToLowerInvariant())
            {
                case "белый":
                    fileName = "whitecat.jpg";
                    break;

                case "рыжий":
                    fileName = "redcat.jpg";
                    break;

                case "черный":
                case "чёрный":
                    fileName = "blackcat.jpg";
                    break;

                default:
                    pictureBoxCat.Image = null;
                    return;
            }

            string path = Path.Combine(
                Application.StartupPath, "Images", fileName);

            if (File.Exists(path))
            {
                using (Image source = Image.FromFile(path))
                {
                    pictureBoxCat.Image = new Bitmap(source);
                }
            }
            else
            {
                pictureBoxCat.Image = null;
                MessageBox.Show($"Картинка не найдена: {path}");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

      
    }
}
