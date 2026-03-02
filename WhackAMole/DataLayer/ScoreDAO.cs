/*
 * Moses Muamba-Nzambi
 * CST - 250
 * 03/01/2026
 * Whack-A-Mole
 */

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using WhackAMole.Models;

namespace WhackAMole.DataLayer
{
    public class ScoreDAO
    {
        private string filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "WhackAMole_Scores.txt");

        public void SaveScore(GameScoreModel score)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(filePath, append: true))
                {
                    writer.WriteLine(score.ToString());
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error saving score: " + ex.Message);
            }
        }

        public List<GameScoreModel> LoadAllScores()
        {
            List<GameScoreModel> scores = new List<GameScoreModel>();

            if (!File.Exists(filePath))
                return scores;

            try
            {
                using (StreamReader? reader = new StreamReader(filePath))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        var score = ParseLine(line);
                        if (score != null)
                            scores.Add(score);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading scores: " + ex.Message);
            }

            return scores;
        }

        public List<GameScoreModel> GetTopScores(int count = 10)
        {
            return LoadAllScores()
                .OrderByDescending(s => s.Score)
                .Take(count)
                .ToList();
        }

        private GameScoreModel? ParseLine(string line)
        {
            try
            {
                string[] parts = line.Split('|');
                if (parts.Length == 5)
                {
                    return new GameScoreModel(
                        parts[0],
                        int.Parse(parts[1]),
                        DateTime.Parse(parts[2]),
                        int.Parse(parts[3]),
                        TimeSpan.Parse(parts[4]));
                }
            }
            catch { }

            return null;
        }
    }
}
