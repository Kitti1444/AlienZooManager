using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using AlienZooManager.Models;
using Excel = Microsoft.Office.Interop.Excel;

namespace AlienZooManager
{
    public partial class UserControlAnimals : UserControl
    {


        // 1. Kell egy kapcsolat az adatbázissal
        AlienZooDbContext context = new AlienZooDbContext();

        // 2. Kellenek BindingSource-ok az adatkötéshez (ezért jár pont!)
        BindingSource habitatBindingSource = new BindingSource();
        BindingSource animalBindingSource = new BindingSource();

        public UserControlAnimals()
        {
            InitializeComponent();
            this.Load += UserControlAnimals_Load;
        }

        private void UserControlAnimals_Load(object sender, EventArgs e)
        {

            habitatBindingSource.DataSource = context.Habitats.ToList();
            listBoxHabitats.DataSource = habitatBindingSource;
            listBoxHabitats.DisplayMember = "Name";
            listBoxHabitats.ValueMember = "HabitatId";


            var animals = context.Animals
                                 .Include(a => a.Species)
                                 .Include(a => a.Habitat)
                                 .Include(a => a.Keeper)
                                 .ToList();



            animalBindingSource.DataSource = animals;
            dgvAnimals.DataSource = animalBindingSource;


            listBoxHabitats.SelectedIndexChanged += listBoxHabitats_SelectedIndexChanged;
            txtSearch.TextChanged += txtSearch_TextChanged;
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            var searchResults = context.Animals
                                       .Include(a => a.Species)
                                       .Include(a => a.Habitat)
                                       .Where(x => x.Name.Contains(txtSearch.Text))
                                       .ToList();

            animalBindingSource.DataSource = searchResults;
        }

        private void listBoxHabitats_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxHabitats.SelectedItem == null) return;


            Habitat selectedHabitat = (Habitat)listBoxHabitats.SelectedItem;


            var filteredAnimals = context.Animals
                                         .Include(a => a.Species)
                                         .Include(a => a.Habitat)
                                         .Where(x => x.HabitatId == selectedHabitat.HabitatId)
                                         .ToList();

            animalBindingSource.DataSource = filteredAnimals;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            ForAnimalEdit form = new ForAnimalEdit();


            if (form.ShowDialog() == DialogResult.OK)
            {

                Animal newAnimal = form.ResultAnimal;


                context.Animals.Add(newAnimal);

                try
                {
                    context.SaveChanges();


                    UserControlAnimals_Load(this, EventArgs.Empty);

                    MessageBox.Show("Sikeres mentés!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba a mentéskor: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

            if (animalBindingSource.Current == null) return;


            if (MessageBox.Show("Biztosan törölni szeretnéd ezt az állatot?",
                                "Törlés megerősítése",
                                MessageBoxButtons.YesNo,
                                MessageBoxIcon.Warning) == DialogResult.Yes)
            {

                Animal animalToDelete = (Animal)animalBindingSource.Current;

                try
                {

                    context.Animals.Remove(animalToDelete);


                    context.SaveChanges();


                    UserControlAnimals_Load(this, EventArgs.Empty);

                    MessageBox.Show("Sikeres törlés!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba a törléskor: " + ex.Message);
                }
            }
        }

        private void buttonExcel_Click(object sender, EventArgs e)
        {
            try
            {
                Excel.Application xlApp = new Excel.Application();
                xlApp.Visible = true;

                Excel.Workbook wb = xlApp.Workbooks.Add();
                Excel.Worksheet ws = (Excel.Worksheet)wb.Worksheets[1];

                
                ws.Cells[1, 1] = "Név";
                ws.Cells[1, 2] = "Faj";
                ws.Cells[1, 3] = "Élőhely";
                ws.Cells[1, 4] = "Gondozó"; 

                ws.Range["A1:D1"].Font.Bold = true; 

                for (int i = 0; i < dgvAnimals.Rows.Count; i++)
                {
                    
                    Animal currentAnimal = (Animal)dgvAnimals.Rows[i].DataBoundItem;

                    if (currentAnimal != null)
                    {
                        
                        ws.Cells[i + 2, 1] = currentAnimal.Name;

                        
                        ws.Cells[i + 2, 2] = currentAnimal.Species?.Name;

                        
                        ws.Cells[i + 2, 3] = currentAnimal.Habitat?.Name;

                        
                        ws.Cells[i + 2, 4] = currentAnimal.Keeper?.Name;
                    }
                }

                ws.Columns.AutoFit();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hiba az exportáláskor: " + ex.Message);
            }
        }
    }
}
