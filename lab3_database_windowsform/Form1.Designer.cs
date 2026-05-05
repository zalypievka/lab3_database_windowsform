namespace lab3_database_windowsform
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
            menuStrip1 = new MenuStrip();
            таблиціToolStripMenuItem = new ToolStripMenuItem();
            добриваToolStripMenuItem = new ToolStripMenuItem();
            замовленняToolStripMenuItem = new ToolStripMenuItem();
            господарстваToolStripMenuItem = new ToolStripMenuItem();
            пільгиToolStripMenuItem = new ToolStripMenuItem();
            деталіЗамовленняToolStripMenuItem = new ToolStripMenuItem();
            dataGridView1 = new DataGridView();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            txtNazva = new TextBox();
            txtVirobnik = new TextBox();
            txtNorma = new TextBox();
            txtVartist = new TextBox();
            txtTermin = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            cmbZamovnik = new ComboBox();
            cmbPilga = new ComboBox();
            btnCalculate = new Button();
            menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { таблиціToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(881, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // таблиціToolStripMenuItem
            // 
            таблиціToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { добриваToolStripMenuItem, замовленняToolStripMenuItem, господарстваToolStripMenuItem, пільгиToolStripMenuItem, деталіЗамовленняToolStripMenuItem });
            таблиціToolStripMenuItem.Name = "таблиціToolStripMenuItem";
            таблиціToolStripMenuItem.Size = new Size(63, 20);
            таблиціToolStripMenuItem.Text = "Таблиці";
            // 
            // добриваToolStripMenuItem
            // 
            добриваToolStripMenuItem.Name = "добриваToolStripMenuItem";
            добриваToolStripMenuItem.Size = new Size(178, 22);
            добриваToolStripMenuItem.Text = "Добрива";
            добриваToolStripMenuItem.Click += добриваToolStripMenuItem_Click;
            // 
            // замовленняToolStripMenuItem
            // 
            замовленняToolStripMenuItem.Name = "замовленняToolStripMenuItem";
            замовленняToolStripMenuItem.Size = new Size(178, 22);
            замовленняToolStripMenuItem.Text = "Замовлення";
            замовленняToolStripMenuItem.Click += замовленняToolStripMenuItem_Click;
            // 
            // господарстваToolStripMenuItem
            // 
            господарстваToolStripMenuItem.Name = "господарстваToolStripMenuItem";
            господарстваToolStripMenuItem.Size = new Size(178, 22);
            господарстваToolStripMenuItem.Text = "Господарства";
            господарстваToolStripMenuItem.Click += господарстваToolStripMenuItem_Click;
            // 
            // пільгиToolStripMenuItem
            // 
            пільгиToolStripMenuItem.Name = "пільгиToolStripMenuItem";
            пільгиToolStripMenuItem.Size = new Size(178, 22);
            пільгиToolStripMenuItem.Text = "Пільги";
            пільгиToolStripMenuItem.Click += пільгиToolStripMenuItem_Click;
            // 
            // деталіЗамовленняToolStripMenuItem
            // 
            деталіЗамовленняToolStripMenuItem.Name = "деталіЗамовленняToolStripMenuItem";
            деталіЗамовленняToolStripMenuItem.Size = new Size(178, 22);
            деталіЗамовленняToolStripMenuItem.Text = "Деталі замовлення";
            деталіЗамовленняToolStripMenuItem.Click += деталіЗамовленняToolStripMenuItem_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 170);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(776, 217);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 454);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(84, 32);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Додати";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(116, 454);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(82, 32);
            btnUpdate.TabIndex = 3;
            btnUpdate.Text = "Оновити";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(222, 454);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 32);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtNazva
            // 
            txtNazva.Location = new Point(10, 416);
            txtNazva.Name = "txtNazva";
            txtNazva.Size = new Size(100, 23);
            txtNazva.TabIndex = 5;
            // 
            // txtVirobnik
            // 
            txtVirobnik.Location = new Point(116, 416);
            txtVirobnik.Name = "txtVirobnik";
            txtVirobnik.Size = new Size(100, 23);
            txtVirobnik.TabIndex = 6;
            // 
            // txtNorma
            // 
            txtNorma.Location = new Point(222, 416);
            txtNorma.Name = "txtNorma";
            txtNorma.Size = new Size(100, 23);
            txtNorma.TabIndex = 7;
            // 
            // txtVartist
            // 
            txtVartist.Location = new Point(328, 416);
            txtVartist.Name = "txtVartist";
            txtVartist.Size = new Size(100, 23);
            txtVartist.TabIndex = 8;
            // 
            // txtTermin
            // 
            txtTermin.Location = new Point(434, 416);
            txtTermin.Name = "txtTermin";
            txtTermin.Size = new Size(100, 23);
            txtTermin.TabIndex = 9;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 398);
            label1.Name = "label1";
            label1.Size = new Size(39, 15);
            label1.TabIndex = 10;
            label1.Text = "Назва";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(116, 398);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 11;
            label2.Text = "Виробник";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(222, 398);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 12;
            label3.Text = "Норма на га";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(328, 398);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 13;
            label4.Text = "Вартість";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(434, 398);
            label5.Name = "label5";
            label5.Size = new Size(108, 15);
            label5.TabIndex = 14;
            label5.Text = "Термін зберігання";
            // 
            // cmbZamovnik
            // 
            cmbZamovnik.FormattingEnabled = true;
            cmbZamovnik.Location = new Point(116, 416);
            cmbZamovnik.Name = "cmbZamovnik";
            cmbZamovnik.Size = new Size(100, 23);
            cmbZamovnik.TabIndex = 15;
            cmbZamovnik.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // cmbPilga
            // 
            cmbPilga.FormattingEnabled = true;
            cmbPilga.Location = new Point(222, 416);
            cmbPilga.Name = "cmbPilga";
            cmbPilga.Size = new Size(100, 23);
            cmbPilga.TabIndex = 16;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(328, 454);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(147, 32);
            btnCalculate.TabIndex = 17;
            btnCalculate.Text = "Розрахувати вартість";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(881, 494);
            Controls.Add(btnCalculate);
            Controls.Add(cmbPilga);
            Controls.Add(cmbZamovnik);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtTermin);
            Controls.Add(txtVartist);
            Controls.Add(txtNorma);
            Controls.Add(txtVirobnik);
            Controls.Add(txtNazva);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnAdd);
            Controls.Add(dataGridView1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "firm_dobriva";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem таблиціToolStripMenuItem;
        private ToolStripMenuItem добриваToolStripMenuItem;
        private ToolStripMenuItem замовленняToolStripMenuItem;
        private ToolStripMenuItem господарстваToolStripMenuItem;
        private ToolStripMenuItem пільгиToolStripMenuItem;
        private ToolStripMenuItem деталіЗамовленняToolStripMenuItem;
        private DataGridView dataGridView1;
        private Button btnAdd;
        private Button btnUpdate;
        private Button btnDelete;
        private TextBox txtNazva;
        private TextBox txtVirobnik;
        private TextBox txtNorma;
        private TextBox txtVartist;
        private TextBox txtTermin;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ComboBox cmbZamovnik;
        private ComboBox cmbPilga;
        private Button btnCalculate;
    }
}
