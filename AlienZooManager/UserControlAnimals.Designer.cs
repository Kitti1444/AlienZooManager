namespace AlienZooManager
{
    partial class UserControlAnimals
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            listBoxHabitats = new ListBox();
            dgvAnimals = new DataGridView();
            txtSearch = new TextBox();
            btnAdd = new Button();
            label2 = new Label();
            btnDelete = new Button();
            buttonExcel = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvAnimals).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 18);
            label1.Name = "label1";
            label1.Size = new Size(77, 15);
            label1.TabIndex = 0;
            label1.Text = "Állatok listája";
            label1.Click += label1_Click;
            // 
            // listBoxHabitats
            // 
            listBoxHabitats.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxHabitats.FormattingEnabled = true;
            listBoxHabitats.ItemHeight = 15;
            listBoxHabitats.Location = new Point(17, 72);
            listBoxHabitats.Name = "listBoxHabitats";
            listBoxHabitats.Size = new Size(412, 394);
            listBoxHabitats.TabIndex = 1;
            listBoxHabitats.SelectedIndexChanged += listBoxHabitats_SelectedIndexChanged;
            // 
            // dgvAnimals
            // 
            dgvAnimals.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvAnimals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAnimals.Location = new Point(435, 72);
            dgvAnimals.Name = "dgvAnimals";
            dgvAnimals.Size = new Size(594, 394);
            dgvAnimals.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(457, 43);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(263, 23);
            txtSearch.TabIndex = 3;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(726, 41);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(105, 24);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Új hozzáadása";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(461, 22);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 5;
            label2.Text = "Név:";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(837, 41);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(93, 22);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Törlés";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // buttonExcel
            // 
            buttonExcel.Location = new Point(948, 18);
            buttonExcel.Name = "buttonExcel";
            buttonExcel.Size = new Size(81, 48);
            buttonExcel.TabIndex = 7;
            buttonExcel.Text = "Excel Export";
            buttonExcel.UseVisualStyleBackColor = true;
            buttonExcel.Click += buttonExcel_Click;
            // 
            // UserControlAnimals
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightGreen;
            Controls.Add(buttonExcel);
            Controls.Add(btnDelete);
            Controls.Add(label2);
            Controls.Add(btnAdd);
            Controls.Add(txtSearch);
            Controls.Add(dgvAnimals);
            Controls.Add(listBoxHabitats);
            Controls.Add(label1);
            Name = "UserControlAnimals";
            Size = new Size(1045, 489);
            ((System.ComponentModel.ISupportInitialize)dgvAnimals).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListBox listBoxHabitats;
        private DataGridView dgvAnimals;
        private TextBox txtSearch;
        private Button btnAdd;
        private Label label2;
        private Button btnDelete;
        private Button buttonExcel;
    }
}
