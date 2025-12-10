namespace AlienZooManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }


        private void ShowUserControl(UserControl uc)
        {

            panel1.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panel1.Controls.Add(uc);
        }

        private void buttonAnimals_Click(object sender, EventArgs e)
        {
            UserControlAnimals uc = new UserControlAnimals();
            ShowUserControl(uc);
        }

        private void buttonFood_Click(object sender, EventArgs e)
        {
            UserControlFood uc = new UserControlFood();
            ShowUserControl(uc);
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            
            if (MessageBox.Show("Biztosan kilépsz?", "Kilépés", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                
                e.Cancel = true; 
            }
        }
    }
}
