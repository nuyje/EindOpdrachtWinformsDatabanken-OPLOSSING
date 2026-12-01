
namespace EindOpdrachtWinformsDatabanken
{
    partial class Form1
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
            dataGrid = new DataGridView();
            btnInloggen = new Button();
            txtWW = new TextBox();
            txtNaam = new TextBox();
            cmbStatus = new ComboBox();
            cmbRijk = new ComboBox();
            cmbStam = new ComboBox();
            cmbKlasse = new ComboBox();
            cmbOrde = new ComboBox();
            cmbFamilie = new ComboBox();
            cmbGeslacht = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            btnInvoegen = new Button();
            txtOmschrijving = new TextBox();
            Omschrijving = new Label();
            cmbGenus = new ComboBox();
            label9 = new Label();
            btnFilter = new Button();
            cmbFilter = new ComboBox();
            btnSearch = new Button();
            txtSearch = new TextBox();
            btnDelete = new Button();
            btnReset = new Button();
            btnResetFilter = new Button();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGrid).BeginInit();
            SuspendLayout();
            // 
            // dataGrid
            // 
            dataGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGrid.Location = new Point(10, 37);
            dataGrid.Margin = new Padding(2);
            dataGrid.Name = "dataGrid";
            dataGrid.RowHeadersWidth = 51;
            dataGrid.Size = new Size(1451, 372);
            dataGrid.TabIndex = 0;
            // 
            // btnInloggen
            // 
            btnInloggen.Location = new Point(103, 7);
            btnInloggen.Margin = new Padding(2);
            btnInloggen.Name = "btnInloggen";
            btnInloggen.Size = new Size(65, 25);
            btnInloggen.TabIndex = 1;
            btnInloggen.Text = "Inloggen";
            btnInloggen.UseVisualStyleBackColor = true;
            btnInloggen.Click += btnInloggen_Click;
            // 
            // txtWW
            // 
            txtWW.Location = new Point(10, 7);
            txtWW.Margin = new Padding(2);
            txtWW.Multiline = true;
            txtWW.Name = "txtWW";
            txtWW.PasswordChar = '*';
            txtWW.Size = new Size(88, 25);
            txtWW.TabIndex = 2;
            // 
            // txtNaam
            // 
            txtNaam.Location = new Point(20, 480);
            txtNaam.Margin = new Padding(2);
            txtNaam.Name = "txtNaam";
            txtNaam.Size = new Size(107, 23);
            txtNaam.TabIndex = 3;
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(140, 480);
            cmbStatus.Margin = new Padding(2);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(107, 23);
            cmbStatus.TabIndex = 4;
            cmbStatus.SelectedIndexChanged += cmbStatus_SelectedIndexChanged;
            cmbStatus.Click += cmbStatus_Click;
            // 
            // cmbRijk
            // 
            cmbRijk.FormattingEnabled = true;
            cmbRijk.Location = new Point(271, 480);
            cmbRijk.Margin = new Padding(2);
            cmbRijk.Name = "cmbRijk";
            cmbRijk.Size = new Size(107, 23);
            cmbRijk.TabIndex = 5;
            // 
            // cmbStam
            // 
            cmbStam.FormattingEnabled = true;
            cmbStam.Location = new Point(401, 480);
            cmbStam.Margin = new Padding(2);
            cmbStam.Name = "cmbStam";
            cmbStam.Size = new Size(107, 23);
            cmbStam.TabIndex = 6;
            // 
            // cmbKlasse
            // 
            cmbKlasse.FormattingEnabled = true;
            cmbKlasse.Location = new Point(20, 540);
            cmbKlasse.Margin = new Padding(2);
            cmbKlasse.Name = "cmbKlasse";
            cmbKlasse.Size = new Size(107, 23);
            cmbKlasse.TabIndex = 7;
            // 
            // cmbOrde
            // 
            cmbOrde.FormattingEnabled = true;
            cmbOrde.Location = new Point(140, 540);
            cmbOrde.Margin = new Padding(2);
            cmbOrde.Name = "cmbOrde";
            cmbOrde.Size = new Size(107, 23);
            cmbOrde.TabIndex = 8;
            // 
            // cmbFamilie
            // 
            cmbFamilie.FormattingEnabled = true;
            cmbFamilie.Location = new Point(271, 540);
            cmbFamilie.Margin = new Padding(2);
            cmbFamilie.Name = "cmbFamilie";
            cmbFamilie.Size = new Size(107, 23);
            cmbFamilie.TabIndex = 9;
            // 
            // cmbGeslacht
            // 
            cmbGeslacht.FormattingEnabled = true;
            cmbGeslacht.Location = new Point(401, 540);
            cmbGeslacht.Margin = new Padding(2);
            cmbGeslacht.Name = "cmbGeslacht";
            cmbGeslacht.Size = new Size(107, 23);
            cmbGeslacht.TabIndex = 10;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 457);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(42, 15);
            label1.TabIndex = 11;
            label1.Text = "Naam:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(138, 457);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(42, 15);
            label2.TabIndex = 12;
            label2.Text = "Status:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(271, 457);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(29, 15);
            label3.TabIndex = 13;
            label3.Text = "Rijk:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(401, 457);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(37, 15);
            label4.TabIndex = 14;
            label4.Text = "Stam:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 513);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(42, 15);
            label5.TabIndex = 15;
            label5.Text = "Klasse:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(140, 513);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(36, 15);
            label6.TabIndex = 16;
            label6.Text = "Orde:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(271, 513);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(48, 15);
            label7.TabIndex = 17;
            label7.Text = "Familie:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(401, 513);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(55, 15);
            label8.TabIndex = 18;
            label8.Text = "Geslacht:";
            // 
            // btnInvoegen
            // 
            btnInvoegen.Location = new Point(20, 583);
            btnInvoegen.Margin = new Padding(2);
            btnInvoegen.Name = "btnInvoegen";
            btnInvoegen.Size = new Size(106, 25);
            btnInvoegen.TabIndex = 19;
            btnInvoegen.Text = "Invoegen";
            btnInvoegen.UseVisualStyleBackColor = true;
            btnInvoegen.Click += btnInvoegen_Click;
            // 
            // txtOmschrijving
            // 
            txtOmschrijving.Location = new Point(527, 480);
            txtOmschrijving.Margin = new Padding(2);
            txtOmschrijving.Multiline = true;
            txtOmschrijving.Name = "txtOmschrijving";
            txtOmschrijving.Size = new Size(149, 31);
            txtOmschrijving.TabIndex = 20;
            // 
            // Omschrijving
            // 
            Omschrijving.AutoSize = true;
            Omschrijving.Location = new Point(527, 457);
            Omschrijving.Margin = new Padding(2, 0, 2, 0);
            Omschrijving.Name = "Omschrijving";
            Omschrijving.Size = new Size(81, 15);
            Omschrijving.TabIndex = 21;
            Omschrijving.Text = "Omschrijving:";
            // 
            // cmbGenus
            // 
            cmbGenus.FormattingEnabled = true;
            cmbGenus.Location = new Point(527, 540);
            cmbGenus.Margin = new Padding(2);
            cmbGenus.Name = "cmbGenus";
            cmbGenus.Size = new Size(107, 23);
            cmbGenus.TabIndex = 22;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(527, 513);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(40, 15);
            label9.TabIndex = 23;
            label9.Text = "Genus";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(1120, 482);
            btnFilter.Margin = new Padding(2);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(106, 25);
            btnFilter.TabIndex = 24;
            btnFilter.Text = "Filter";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // cmbFilter
            // 
            cmbFilter.FormattingEnabled = true;
            cmbFilter.Location = new Point(1009, 483);
            cmbFilter.Margin = new Padding(2);
            cmbFilter.Name = "cmbFilter";
            cmbFilter.Size = new Size(107, 23);
            cmbFilter.TabIndex = 25;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(896, 482);
            btnSearch.Margin = new Padding(2);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(106, 25);
            btnSearch.TabIndex = 26;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(804, 483);
            txtSearch.Margin = new Padding(2);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(88, 23);
            txtSearch.TabIndex = 27;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1278, 414);
            btnDelete.Margin = new Padding(4, 3, 4, 3);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(184, 27);
            btnDelete.TabIndex = 28;
            btnDelete.Text = "Verwijder geselecteerde rij";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(896, 513);
            btnReset.Margin = new Padding(4, 3, 4, 3);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(106, 27);
            btnReset.TabIndex = 29;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnResetFilter
            // 
            btnResetFilter.Location = new Point(1120, 513);
            btnResetFilter.Margin = new Padding(4, 3, 4, 3);
            btnResetFilter.Name = "btnResetFilter";
            btnResetFilter.Size = new Size(106, 27);
            btnResetFilter.TabIndex = 30;
            btnResetFilter.Text = "Reset";
            btnResetFilter.UseVisualStyleBackColor = true;
            btnResetFilter.Click += btnReset_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold | FontStyle.Underline);
            label10.Location = new Point(21, 429);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(94, 13);
            label10.TabIndex = 31;
            label10.Text = "Dier toevoegen";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Microsoft Sans Serif", 8.25F, FontStyle.Bold | FontStyle.Underline);
            label11.Location = new Point(800, 429);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(111, 13);
            label11.TabIndex = 32;
            label11.Text = "Zoeken en filteren";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(800, 457);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(42, 15);
            label12.TabIndex = 33;
            label12.Text = "Naam:";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(1006, 457);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(42, 15);
            label13.TabIndex = 34;
            label13.Text = "Status:";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1488, 718);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(btnResetFilter);
            Controls.Add(btnReset);
            Controls.Add(btnDelete);
            Controls.Add(txtSearch);
            Controls.Add(btnSearch);
            Controls.Add(cmbFilter);
            Controls.Add(btnFilter);
            Controls.Add(label9);
            Controls.Add(cmbGenus);
            Controls.Add(Omschrijving);
            Controls.Add(txtOmschrijving);
            Controls.Add(btnInvoegen);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbGeslacht);
            Controls.Add(cmbFamilie);
            Controls.Add(cmbOrde);
            Controls.Add(cmbKlasse);
            Controls.Add(cmbStam);
            Controls.Add(cmbRijk);
            Controls.Add(cmbStatus);
            Controls.Add(txtNaam);
            Controls.Add(txtWW);
            Controls.Add(btnInloggen);
            Controls.Add(dataGrid);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dataGrid).EndInit();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGrid;
        private System.Windows.Forms.Button btnInloggen;
        private System.Windows.Forms.TextBox txtWW;
        private System.Windows.Forms.TextBox txtNaam;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.ComboBox cmbRijk;
        private System.Windows.Forms.ComboBox cmbStam;
        private System.Windows.Forms.ComboBox cmbKlasse;
        private System.Windows.Forms.ComboBox cmbOrde;
        private System.Windows.Forms.ComboBox cmbFamilie;
        private System.Windows.Forms.ComboBox cmbGeslacht;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnInvoegen;
        private System.Windows.Forms.TextBox txtOmschrijving;
        private System.Windows.Forms.Label Omschrijving;
        private System.Windows.Forms.ComboBox cmbGenus;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.ComboBox cmbFilter;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.Button btnResetFilter;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
    }
}

