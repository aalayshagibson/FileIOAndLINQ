using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using FileIOAndLINQ.Models;
using FileIOAndLINQ.Services.BusinessLogicLayer;

namespace FileIOAndLINQ.PresentationLayer
{
    public partial class FrmVerseList : Form
    {
        private readonly VerseLogic _verseLogic;
        private readonly BindingSource _versesBindingSource;
        private readonly string _fileFilter =
            "Text Files|*.txt|JSON Files|*.json|CSV Files|*.csv|XML Files|*.xml|Excel Files|*.xlsx";

        private int _numToShow = 5;

        public FrmVerseList()
        {
            InitializeComponent(); // MUST BE FIRST

            // Prevent DataGridView crashes
            dgvVerseDisplay.ReadOnly = true;
            dgvVerseDisplay.AllowUserToAddRows = false;
            dgvVerseDisplay.AllowUserToDeleteRows = false;
            dgvVerseDisplay.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVerseDisplay.MultiSelect = false;
            dgvVerseDisplay.DataError += (s, e) => e.ThrowException = false;

            _verseLogic = new VerseLogic();
            _versesBindingSource = new BindingSource();

            InitializeBooks();
            InitializeTrackBar();
        }

        private void FrmVerseListLoadEH(object sender, EventArgs e)
        {
            dgvVerseDisplay.DataSource = _versesBindingSource;
            RefreshVersesDgv();
        }

        private void InitializeBooks()
        {
            if (cmbVerseBook == null) return;

            var bibleBooks = new List<string>
    {
        "Genesis","Exodus","Leviticus","Numbers","Deuteronomy","Joshua","Judges","Ruth",
        "1 Samuel","2 Samuel","1 Kings","2 Kings","1 Chronicles","2 Chronicles",
        "Ezra","Nehemiah","Esther","Job","Psalms","Proverbs","Ecclesiastes",
        "Song of Solomon","Isaiah","Jeremiah","Lamentations","Ezekiel","Daniel",
        "Hosea","Joel","Amos","Obadiah","Jonah","Micah","Nahum","Habakkuk",
        "Zephaniah","Haggai","Zechariah","Malachi","Matthew","Mark","Luke",
        "John","Acts","Romans","1 Corinthians","2 Corinthians",
        "Galatians","Ephesians","Philippians","Colossians",
        "1 Thessalonians","2 Thessalonians","1 Timothy","2 Timothy",
        "Titus","Philemon","Hebrews","James","1 Peter","2 Peter",
        "1 John","2 John","3 John","Jude","Revelation"
    };

            
            cmbVerseBook.DataSource = bibleBooks;

            cmbVerseBook.SelectedIndex = -1;
            cmbVerseBook.DropDownStyle = ComboBoxStyle.DropDownList;
        

        }

        private void InitializeTrackBar()
        {
            trbNumberToShow.Minimum = 1;
            trbNumberToShow.Maximum = 10;
            trbNumberToShow.Value = 5;
            _numToShow = trbNumberToShow.Value;
        }

        private bool IsValidInput()
        {
            return cmbVerseBook.SelectedIndex >= 0 &&
                   Regex.IsMatch(txtVerseChapter.Text, @"^\d+$") &&
                   Regex.IsMatch(txtVerseVerse.Text, @"^\d+(-\d+)?$") &&
                   !string.IsNullOrWhiteSpace(txtVerseText.Text) &&
                   !string.IsNullOrWhiteSpace(txtVerseMeaning.Text) &&
                   nudVerseImportance.Value >= 1;
        }

        private void BtnAddVerseClickEH(object sender, EventArgs e)
        {
            if (!IsValidInput())
            {
                MessageBox.Show("Please fix errors before adding a verse.", "Invalid Input");
                return;
            }

            var request = new VerseRequestModel(
                cmbVerseBook.Text,
                int.Parse(txtVerseChapter.Text),
                txtVerseVerse.Text,
                txtVerseText.Text,
                txtVerseMeaning.Text,
                (int)nudVerseImportance.Value
            );

            _verseLogic.AddVerse(request);
            ClearInputFields();
            RefreshVersesDgv();
        }

        private void ClearInputFields()
        {
            cmbVerseBook.SelectedIndex = -1;
            txtVerseChapter.Clear();
            txtVerseVerse.Clear();
            txtVerseText.Clear();
            txtVerseMeaning.Clear();
            nudVerseImportance.Value = 1;
        }

        private void RefreshVersesDgv()
        {
            var verses = _verseLogic.GetAllVerses();
            _versesBindingSource.DataSource = verses;

            lblTotalVerses.Text = $"Total Verses: {CalculateTotalVerseCount()}";

            trbNumberToShow.Maximum = verses.Count > 0 ? verses.Count : 1;
            if (_numToShow > verses.Count)
                _numToShow = verses.Count;

            dgvVerseDisplay.Refresh();
        }

        private int CalculateTotalVerseCount()
        {
            int total = 0;
            foreach (var verse in _verseLogic.GetAllVerses())
            {
                if (verse.Verse.Contains("-"))
                {
                    var parts = verse.Verse.Split('-');
                    int start = int.Parse(parts[0]);
                    int end = int.Parse(parts[1]);
                    total += (end - start + 1);
                }
                else
                {
                    total++;
                }
            }
            return total;
        }

        private void TxtSearchTextChangedEH(object sender, EventArgs e)
        {
            string query = txtSearch.Text.ToLower();
            var filtered = _verseLogic.SearchVerses(query);
            _versesBindingSource.DataSource = filtered;
            dgvVerseDisplay.Refresh();
        }

        private void TrbNumberToShowScrollEH(object sender, EventArgs e)
        {
            _numToShow = trbNumberToShow.Value;

            if (rdoShowAll.Checked)
                RefreshVersesDgv();
            else if (rdoShowLeastValuable.Checked)
                RdoShowLeastValuableCheckedChangedEH(sender, e);
            else if (rdoShowMostValuable.Checked)
                RdoShowMostValuableCheckedChangedEH(sender, e);
        }

        private void RdoShowAllCheckedChangedEH(object sender, EventArgs e)
        {
            if (rdoShowAll.Checked)
                RefreshVersesDgv();
        }

        private void RdoShowLeastValuableCheckedChangedEH(object sender, EventArgs e)
        {
            if (rdoShowLeastValuable.Checked)
            {
                var verses = _verseLogic.GetLeastImportantVerses(_numToShow);
                _versesBindingSource.DataSource = verses;
                dgvVerseDisplay.Refresh();
            }
        }

        private void RdoShowMostValuableCheckedChangedEH(object sender, EventArgs e)
        {
            if (rdoShowMostValuable.Checked)
            {
                var verses = _verseLogic.GetMostImportantVerses(_numToShow);
                _versesBindingSource.DataSource = verses;
                dgvVerseDisplay.Refresh();
            }
        }

        private void TsmSaveClickEH(object sender, EventArgs e)
        {
            using var dialog = new SaveFileDialog { Filter = _fileFilter };
            if (dialog.ShowDialog() == DialogResult.OK)
                MessageBox.Show(_verseLogic.WriteVersesToFile(dialog.FileName));
        }

        private void TsmLoadClickEH(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog { Filter = _fileFilter };
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show(_verseLogic.ReadVersesFromFile(dialog.FileName));
                RefreshVersesDgv();
            }
        }

        private void TsmExitClickEH(object sender, EventArgs e) => Close();
    }
}
