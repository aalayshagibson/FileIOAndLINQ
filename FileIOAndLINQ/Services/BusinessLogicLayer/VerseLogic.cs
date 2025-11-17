using System.Collections.Generic;
using FileIOAndLINQ.Models;
using FileIOAndLINQ.Services.DataAccessLayer;

namespace FileIOAndLINQ.Services.BusinessLogicLayer
{
    public class VerseLogic
    {
        private readonly VerseDAO _dao;

        public VerseLogic() => _dao = new VerseDAO();

        public int AddVerse(VerseRequestModel request) => _dao.AddVerse(request);

        public List<VerseDataModel> GetAllVerses() => _dao.GetAllVerses();

        public List<VerseDataModel> GetLeastImportantVerses(int count) =>
            _dao.GetLeastImportantVerses(count);

        public List<VerseDataModel> GetMostImportantVerses(int count) =>
            _dao.GetMostImportantVerses(count);

        public string WriteVersesToFile(string fileName) => _dao.WriteVersesToFile(fileName);

        public string ReadVersesFromFile(string fileName) => _dao.ReadVersesFromFile(fileName);

        /// <summary>
        /// Searches all verses by Book, Verse, Text, or Meaning.
        /// </summary>
        /// <param name="searchTerm">The value to search for.</param>
        /// <returns>A filtered list of VerseDataModel.</returns>
        public List<VerseDataModel> SearchVerses(string searchTerm)
        {
            searchTerm = searchTerm.ToLower();
            var allVerses = _dao.GetAllVerses();
            return allVerses.FindAll(v =>
                v.Book.ToLower().Contains(searchTerm) ||
                v.Verse.ToLower().Contains(searchTerm) ||
                v.Text.ToLower().Contains(searchTerm) ||
                v.Meaning.ToLower().Contains(searchTerm));
        }
    }
}

