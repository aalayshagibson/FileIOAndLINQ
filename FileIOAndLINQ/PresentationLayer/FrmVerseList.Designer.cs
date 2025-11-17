namespace FileIOAndLINQ.PresentationLayer
{
    partial class FrmVerseList
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvVerseDisplay;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TrackBar trbNumberToShow;
        private System.Windows.Forms.Label lblTotalVerses;

        private System.Windows.Forms.RadioButton rdoShowAll;
        private System.Windows.Forms.RadioButton rdoShowLeastValuable;
        private System.Windows.Forms.RadioButton rdoShowMostValuable;

        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem tsmFile;
        private System.Windows.Forms.ToolStripMenuItem tsmSave;
        private System.Windows.Forms.ToolStripMenuItem tsmLoad;
        private System.Windows.Forms.ToolStripMenuItem tsmExit;

        private System.Windows.Forms.ComboBox cmbVerseBook;
        private System.Windows.Forms.TextBox txtVerseChapter;
        private System.Windows.Forms.TextBox txtVerseVerse;
        private System.Windows.Forms.TextBox txtVerseText;
        private System.Windows.Forms.TextBox txtVerseMeaning;
        private System.Windows.Forms.NumericUpDown nudVerseImportance;
        private System.Windows.Forms.Button btnAddVerse;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }


        private void InitializeComponent()
        {
            this.dgvVerseDisplay = new System.Windows.Forms.DataGridView();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.trbNumberToShow = new System.Windows.Forms.TrackBar();
            this.lblTotalVerses = new System.Windows.Forms.Label();

            this.rdoShowAll = new System.Windows.Forms.RadioButton();
            this.rdoShowLeastValuable = new System.Windows.Forms.RadioButton();
            this.rdoShowMostValuable = new System.Windows.Forms.RadioButton();

            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.tsmFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmSave = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmLoad = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmExit = new System.Windows.Forms.ToolStripMenuItem();

            this.cmbVerseBook = new System.Windows.Forms.ComboBox();
            this.txtVerseChapter = new System.Windows.Forms.TextBox();
            this.txtVerseVerse = new System.Windows.Forms.TextBox();
            this.txtVerseText = new System.Windows.Forms.TextBox();
            this.txtVerseMeaning = new System.Windows.Forms.TextBox();
            this.nudVerseImportance = new System.Windows.Forms.NumericUpDown();
            this.btnAddVerse = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvVerseDisplay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trbNumberToShow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVerseImportance)).BeginInit();
            this.menuStrip.SuspendLayout();
            this.SuspendLayout();

            // =======================
            // DataGridView
            // =======================
            this.dgvVerseDisplay.Location = new System.Drawing.Point(12, 200);
            this.dgvVerseDisplay.Size = new System.Drawing.Size(760, 300);
            this.dgvVerseDisplay.ReadOnly = true;
            this.dgvVerseDisplay.AllowUserToAddRows = false;
            this.dgvVerseDisplay.AllowUserToDeleteRows = false;
            this.dgvVerseDisplay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            this.dgvVerseDisplay.MultiSelect = false;
            this.dgvVerseDisplay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // =======================
            // Search
            // =======================
            this.lblSearch.Text = "Search:";
            this.lblSearch.Location = new System.Drawing.Point(12, 40);

            this.txtSearch.Location = new System.Drawing.Point(70, 37);
            this.txtSearch.Width = 200;
            this.txtSearch.TextChanged += new System.EventHandler(this.TxtSearchTextChangedEH);

            // =======================
            // TrackBar
            // =======================
            this.trbNumberToShow.Location = new System.Drawing.Point(300, 37);
            this.trbNumberToShow.Width = 200;
            this.trbNumberToShow.Scroll += new System.EventHandler(this.TrbNumberToShowScrollEH);

            // =======================
            // Total Verses Label
            // =======================
            this.lblTotalVerses.Text = "Total Verses: 0";
            this.lblTotalVerses.Location = new System.Drawing.Point(520, 42);

            // =======================
            // Radio Buttons
            // =======================
            this.rdoShowAll.Text = "Show All";
            this.rdoShowAll.Location = new System.Drawing.Point(12, 170);
            this.rdoShowAll.CheckedChanged += new System.EventHandler(this.RdoShowAllCheckedChangedEH);

            this.rdoShowLeastValuable.Text = "Least Important";
            this.rdoShowLeastValuable.Location = new System.Drawing.Point(100, 170);
            this.rdoShowLeastValuable.CheckedChanged += new System.EventHandler(this.RdoShowLeastValuableCheckedChangedEH);

            this.rdoShowMostValuable.Text = "Most Important";
            this.rdoShowMostValuable.Location = new System.Drawing.Point(230, 170);
            this.rdoShowMostValuable.CheckedChanged += new System.EventHandler(this.RdoShowMostValuableCheckedChangedEH);

            // =======================
            // MenuStrip
            // =======================
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
             this.tsmFile });

            this.tsmFile.Text = "File";
            this.tsmFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tsmSave, this.tsmLoad, this.tsmExit });

            this.tsmSave.Text = "Save";
            this.tsmSave.Click += new System.EventHandler(this.TsmSaveClickEH);

            this.tsmLoad.Text = "Load";
            this.tsmLoad.Click += new System.EventHandler(this.TsmLoadClickEH);

            this.tsmExit.Text = "Exit";
            this.tsmExit.Click += new System.EventHandler(this.TsmExitClickEH);

            // =======================
            // Input Controls
            // =======================
            this.cmbVerseBook.Location = new System.Drawing.Point(12, 80);
            this.cmbVerseBook.Width = 140;

            this.txtVerseChapter.Location = new System.Drawing.Point(160, 80);
            this.txtVerseChapter.Width = 50;

            this.txtVerseVerse.Location = new System.Drawing.Point(220, 80);
            this.txtVerseVerse.Width = 50;

            this.txtVerseText.Location = new System.Drawing.Point(12, 110);
            this.txtVerseText.Width = 300;

            this.txtVerseMeaning.Location = new System.Drawing.Point(320, 110);
            this.txtVerseMeaning.Width = 300;

            this.nudVerseImportance.Location = new System.Drawing.Point(630, 110);
            this.nudVerseImportance.Minimum = 1;
            this.nudVerseImportance.Maximum = 10;
            this.nudVerseImportance.Value = 1;

            this.btnAddVerse.Text = "Add Verse";
            this.btnAddVerse.Location = new System.Drawing.Point(630, 150);
            this.btnAddVerse.Click += new System.EventHandler(this.BtnAddVerseClickEH);

            // =======================
            // Form
            // =======================
            this.ClientSize = new System.Drawing.Size(800, 520);
            this.Controls.Add(this.dgvVerseDisplay);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.trbNumberToShow);
            this.Controls.Add(this.lblTotalVerses);
            this.Controls.Add(this.rdoShowAll);
            this.Controls.Add(this.rdoShowLeastValuable);
            this.Controls.Add(this.rdoShowMostValuable);
            this.Controls.Add(this.cmbVerseBook);
            this.Controls.Add(this.txtVerseChapter);
            this.Controls.Add(this.txtVerseVerse);
            this.Controls.Add(this.txtVerseText);
            this.Controls.Add(this.txtVerseMeaning);
            this.Controls.Add(this.nudVerseImportance);
            this.Controls.Add(this.btnAddVerse);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Load += new System.EventHandler(this.FrmVerseListLoadEH);
            this.Text = "Verse List";

            ((System.ComponentModel.ISupportInitialize)(this.dgvVerseDisplay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trbNumberToShow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudVerseImportance)).EndInit();
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

