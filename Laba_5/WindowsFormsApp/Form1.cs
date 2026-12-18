using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ninject;
using System.Threading;
using Shared;

namespace WindowsFormsApp
{
    public partial class Form1 : Form, IView
    {
        public event EventHandler AddCatRequested;
        public event EventHandler ShowCatsRequested;
        public event EventHandler DeleteCatRequested;
        public event EventHandler UpdateCatRequested;
        public event EventHandler AverageAgeRequested;
        public event EventHandler OpenGroupsRequested;

        public string CatName
        {
            get { return txtName.Text; }
        }

        public string CatColor
        {
            get { return txtColor.Text; }
        }

        public string CatAge
        {
            get { return txtAge.Text; }
        }

        public int SelectedCatId
        {
            get
            {
                if (dataGridViewCats.SelectedRows.Count == 0)
                    return -1;

                return Convert.ToInt32(dataGridViewCats.SelectedRows[0].Cells["Id"].Value);
            }
        }

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            AddCatRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            ShowCatsRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DeleteCatRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            UpdateCatRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnAvg_Click(object sender, EventArgs e)
        {
            AverageAgeRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnGroup_Click(object sender, EventArgs e)
        {
            OpenGroupsRequested?.Invoke(this, EventArgs.Empty);
        }

        public void DisplayCats(List<CatDto> cats)
        {
            dataGridViewCats.Rows.Clear();
            dataGridViewCats.Columns.Clear();

            dataGridViewCats.Columns.Add("Id", "ID");
            dataGridViewCats.Columns.Add("Name", "Имя");
            dataGridViewCats.Columns.Add("Color", "Окрас");
            dataGridViewCats.Columns.Add("Age", "Возраст");

            foreach (CatDto cat in cats)
            {
                dataGridViewCats.Rows.Add(cat.Id, cat.Name, cat.Color, cat.Age);
            }
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }

        public void ShowAverageAge(double age)
        {
            MessageBox.Show($"Средний возраст котов: {age:F1} лет");
        }


        public void ShowGroupsWindow(Dictionary<string, List<CatDto>> groups)
        {
            using (Form2 form = new Form2(groups))
            {
                form.ShowDialog(this);
            }
        }

        public void ClearInputs()
        {
            txtName.Clear();
            txtColor.Clear();
            txtAge.Clear();
        }
    }
}
