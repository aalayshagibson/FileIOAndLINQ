using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileIOAndLINQ.Models;
using ServiceStack.Text;

namespace FileIOAndLINQ.Services.DataAccessLayer
{
    public class VerseDAO
    {
        private readonly List<VerseDataModel> _verses;

        public VerseDAO()
        {
            _verses = new List<VerseDataModel>();
        }

        /// <summary>
        /// Add a verse to the DAO and return its new Id.
        /// </summary>
        public int AddVerse(VerseRequestModel request)
        {
            int newId = _verses.Count + 1;
            var verse = new VerseDataModel(newId, request.Book, request.Chapter,
                request.Verse, request.Text, request.Meaning, request.Importance);
            _verses.Add(verse);
            return newId;
        }

        /// <summary>
        /// Get all verses in storage.
        /// </summary>
        public List<VerseDataModel> GetAllVerses()
        {
            return _verses.ToList();
        }

        /// <summary>
        /// Get least important verses using LINQ query syntax.
        /// </summary>
        public List<VerseDataModel> GetLeastImportantVerses(int numToFind)
        {
            var query = (from verse in _verses
                         orderby verse.Importance
                         select verse)
                        .Take(numToFind);

            return query.ToList();
        }

        /// <summary>
        /// Get most important verses using LINQ method syntax.
        /// </summary>
        public List<VerseDataModel> GetMostImportantVerses(int numToFind)
        {
            return _verses
                .OrderByDescending(v => v.Importance)
                .Take(numToFind)
                .ToList();
        }

        /// <summary>
        /// Write verses to .txt, .json, or .csv using ServiceStack.Text.
        /// </summary>
        public string WriteVersesToFile(string fileName)
        {
            string serialized = string.Empty;

            try
            {
                switch (Path.GetExtension(fileName).ToLower())
                {
                    case ".txt":
                        serialized = string.Join(Environment.NewLine, _verses.Select(v => v.ToString()));
                        break;

                    case ".json":
                        serialized = JsonSerializer.SerializeToString(_verses);
                        break;

                    case ".csv":
                        serialized = CsvSerializer.SerializeToCsv(_verses);
                        break;

                    default:
                        return "File type not recognized.";
                }

                File.WriteAllText(fileName, serialized);
                return "File saved successfully!";
            }
            catch (Exception ex)
            {
                return $"Error saving file: {ex.Message}";
            }
        }

        /// <summary>
        /// Read verses from .txt, .json, or .csv file and add to DAO list.
        /// </summary>
        public string ReadVersesFromFile(string fileName)
        {
            try
            {
                string data = File.ReadAllText(fileName);
                List<VerseDataModel> dataVerses = new List<VerseDataModel>();

                switch (Path.GetExtension(fileName).ToLower())
                {
                    case ".txt":
                        var lines = data.Split(Environment.NewLine);
                        foreach (var line in lines)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                dataVerses.Add(ConvertTxtToVerseDataModel(line));
                            }
                        }
                        break;

                    case ".json":
                        dataVerses = JsonSerializer.DeserializeFromString<List<VerseDataModel>>(data);
                        break;

                    case ".csv":
                        dataVerses = CsvSerializer.DeserializeFromString<List<VerseDataModel>>(data);
                        break;

                    default:
                        return "File type not recognized.";
                }

                foreach (var verse in dataVerses)
                {
                    verse.Id = _verses.Count + 1;
                    _verses.Add(verse);
                }

                return "File loaded successfully!";
            }
            catch (Exception ex)
            {
                return $"Error loading file: {ex.Message}";
            }
        }

        /// <summary>
        /// Convert a single .txt line into a VerseDataModel.
        /// </summary>
        private VerseDataModel ConvertTxtToVerseDataModel(string line)
        {
            // Book * Chapter * Verse * Text * Meaning * Importance
            var values = line.Split('*');
            string book = values[0].Trim();
            int chapter = int.Parse(values[1].Trim());
            string verseRef = values[2].Trim();
            string text = values[3].Trim();
            string meaning = values[4].Trim();
            int importance = int.Parse(values[5].Trim());

            return new VerseDataModel(0, book, chapter, verseRef, text, meaning, importance);
        }
    }
}


