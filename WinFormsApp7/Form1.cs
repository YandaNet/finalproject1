namespace WinFormsApp7
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();

        }
        private void UpdateGrid()
        {
            dgvDictionary.Rows.Clear();
            for (int i = 0; i < Program.words.Count; i++)
                dgvDictionary.Rows.Add(Program.words[i], Program.meanings[i]);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            if (f.ShowDialog() == DialogResult.OK)
            {
                Program.words.Add(f.txtWord.Text.Trim());
                Program.meanings.Add(f.txtMeaning.Text.Trim());
                UpdateGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDictionary.CurrentRow != null)
            {
                int i = dgvDictionary.CurrentRow.Index;
                Program.words.RemoveAt(i);
                Program.meanings.RemoveAt(i);
                UpdateGrid();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim().ToLower();

            dgvDictionary.Rows.Clear();

            for (int i = 0; i < Program.words.Count; i++)
            {
                if (Program.words[i].ToLower().Contains(searchText))
                {
                    dgvDictionary.Rows.Add(Program.words[i], Program.meanings[i]);
                }
            }

            if (dgvDictionary.Rows.Count == 0)
            {
                MessageBox.Show("Слів немає'");
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDictionary.CurrentRow != null)
            {
                int i = dgvDictionary.CurrentRow.Index;
                Form2 f = new Form2();

                f.txtWord.Text = Program.words[i];
                f.txtMeaning.Text = Program.meanings[i];
                if (f.ShowDialog() == DialogResult.OK)
                {
                    Program.meanings[i] = f.txtMeaning.Text.Trim();
                    Program.words[i] = f.txtWord.Text.Trim();

                    UpdateGrid();
                }
            }
            else
            {
                MessageBox.Show("Виберіть слово для редагування!");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string[] lines = new string[Program.words.Count];
                for (int i = 0; i < Program.words.Count; i++)
                {
                    lines[i] = Program.words[i] + "|" + Program.meanings[i];
                }

                File.WriteAllLines("dictionary.txt", lines);
                MessageBox.Show("Список збережено!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка збереження: " + ex.Message);
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("dictionary.txt"))
            {
                MessageBox.Show("Файл не знайдено!");
                return;
            }

           
            Program.words.Clear();
            Program.meanings.Clear();

            string[] lines = File.ReadAllLines("dictionary.txt");
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length == 2)
                {
                    Program.words.Add(parts[0]);
                    Program.meanings.Add(parts[1]);
                }
            }

            UpdateGrid();
            MessageBox.Show("Список завантажено!");
            
            
        }
    }
}
