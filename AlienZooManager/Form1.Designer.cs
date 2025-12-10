namespace AlienZooManager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            buttonAnimals = new Button();
            buttonFood = new Button();
            buttonExit = new Button();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.DarkCyan;
            panel1.Location = new Point(358, 52);
            panel1.Name = "panel1";
            panel1.Size = new Size(430, 336);
            panel1.TabIndex = 0;
            // 
            // buttonAnimals
            // 
            buttonAnimals.Location = new Point(50, 80);
            buttonAnimals.Name = "buttonAnimals";
            buttonAnimals.Size = new Size(159, 58);
            buttonAnimals.TabIndex = 1;
            buttonAnimals.Text = "Állatok";
            buttonAnimals.UseVisualStyleBackColor = true;
            buttonAnimals.Click += buttonAnimals_Click;
            // 
            // buttonFood
            // 
            buttonFood.Location = new Point(50, 154);
            buttonFood.Name = "buttonFood";
            buttonFood.Size = new Size(159, 58);
            buttonFood.TabIndex = 2;
            buttonFood.Text = "Készlet";
            buttonFood.UseVisualStyleBackColor = true;
            buttonFood.Click += buttonFood_Click;
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(50, 228);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(159, 58);
            buttonExit.TabIndex = 3;
            buttonExit.Text = "Kilépés";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(buttonExit);
            Controls.Add(buttonFood);
            Controls.Add(buttonAnimals);
            Controls.Add(panel1);
            Name = "Form1";
            Text = "Form1";
            FormClosing += Form1_FormClosing;
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button buttonAnimals;
        private Button buttonFood;
        private Button buttonExit;
    }
}
