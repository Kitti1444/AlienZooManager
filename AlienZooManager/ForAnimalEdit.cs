using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using AlienZooManager.Models; 
using Microsoft.EntityFrameworkCore;

namespace AlienZooManager
{
    public partial class ForAnimalEdit : Form
    {

        AlienZooDbContext context = new AlienZooDbContext();
        public Animal ResultAnimal { get; set; }

        public ForAnimalEdit()
        {
            InitializeComponent();
            this.Load += ForAnimalEdit_Load;
        }

        private void ForAnimalEdit_Load(object sender, EventArgs e)
        {
            // 1. Fajok betöltése a ComboBoxba
            bindingSourceSpecies.DataSource = context.Species.ToList();
            cbSpecies.DataSource = bindingSourceSpecies;
            cbSpecies.DisplayMember = "Name";
            cbSpecies.ValueMember = "SpeciesId"; // rejtett

            // 2. Élőhelyek betöltése
            bindingSourceHabitats.DataSource = context.Habitats.ToList();
            cbHabitat.DataSource = bindingSourceHabitats;
            cbHabitat.DisplayMember = "Name";
            cbHabitat.ValueMember = "HabitatId";
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(txtName.Text))
            {
                
                errorProvider1.SetError(txtName, "A név megadása kötelező!");
                return;
            }

            
            errorProvider1.SetError(txtName, "");

            
            ResultAnimal = new Animal();
            ResultAnimal.Name = txtName.Text;

            
            ResultAnimal.SpeciesId = (int)cbSpecies.SelectedValue;
            ResultAnimal.HabitatId = (int)cbHabitat.SelectedValue;

           
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
