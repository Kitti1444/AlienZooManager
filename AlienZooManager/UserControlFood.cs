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
    public partial class UserControlFood : UserControl
    {

        AlienZooDbContext context = new AlienZooDbContext();
        public UserControlFood()
        {
            InitializeComponent();
            this.Load += UserControlFood_Load;
        }


        private void UserControlFood_Load(object sender, EventArgs e)
        {
            

            var foodList = context.FoodStocks
                                  .Include(f => f.Habitat)
                                  .ToList();

            dgvFood.DataSource = foodList;
        }
    }
}
