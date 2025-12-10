namespace AlienZooManager
{
    partial class ForAnimalEdit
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            btnOK = new Button();
            btnCancel = new Button();
            txtName = new TextBox();
            cbSpecies = new ComboBox();
            cbHabitat = new ComboBox();
            errorProvider1 = new ErrorProvider(components);
            bindingSourceSpecies = new BindingSource(components);
            bindingSourceHabitats = new BindingSource(components);
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSourceSpecies).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bindingSourceHabitats).BeginInit();
            SuspendLayout();
            // 
            // btnOK
            // 
            btnOK.Location = new Point(226, 391);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(114, 47);
            btnOK.TabIndex = 0;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(402, 391);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(114, 47);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Mégse";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(40, 28);
            txtName.Name = "txtName";
            txtName.Size = new Size(108, 23);
            txtName.TabIndex = 2;
            // 
            // cbSpecies
            // 
            cbSpecies.DropDownStyle = ComboBoxStyle.DropDownList;
            cbSpecies.FormattingEnabled = true;
            cbSpecies.Location = new Point(174, 28);
            cbSpecies.Name = "cbSpecies";
            cbSpecies.Size = new Size(275, 23);
            cbSpecies.TabIndex = 3;
            // 
            // cbHabitat
            // 
            cbHabitat.DropDownStyle = ComboBoxStyle.DropDownList;
            cbHabitat.FormattingEnabled = true;
            cbHabitat.Location = new Point(485, 28);
            cbHabitat.Name = "cbHabitat";
            cbHabitat.Size = new Size(271, 23);
            cbHabitat.TabIndex = 4;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(42, 9);
            label1.Name = "label1";
            label1.Size = new Size(28, 15);
            label1.TabIndex = 5;
            label1.Text = "Név";
            // 
            // ForAnimalEdit
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(cbHabitat);
            Controls.Add(cbSpecies);
            Controls.Add(txtName);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Name = "ForAnimalEdit";
            Text = "ForAnimalEdit";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSourceSpecies).EndInit();
            ((System.ComponentModel.ISupportInitialize)bindingSourceHabitats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnOK;
        private Button btnCancel;
        private TextBox txtName;
        private ComboBox cbSpecies;
        private ComboBox cbHabitat;
        private ErrorProvider errorProvider1;
        private BindingSource bindingSourceSpecies;
        private BindingSource bindingSourceHabitats;
        private Label label1;
    }
}