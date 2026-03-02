/*
 * Moses Muamba-Nzambi
 * CST - 250
 * 03/01/2026
 * Whack-A-Mole
 */

using System;
using System.Collections.Generic;
using WhackAMole.Models;
using WhackAMole.DataLayer;

namespace WhackAMole.BusinessLayer
{
    public class GameManager
    {
        private int score = 0;
        private int level = 1;
        private ScoreDAO scoreDAO = new ScoreDAO();

        public int Score => score;
        public int Level => level;

        public void AddScore(int points)
        {
            score += points;
            UpdateLevel();
        }

        public void SubtractScore(int points)
        {
            score = Math.Max(0, score - points);
        }

        public bool GameOver()
        {
            return score >= 100;
        }

        private void UpdateLevel()
        {
            level = (score / 30) + 1;
        }

        public void Reset()
        {
            score = 0;
            level = 1;
        }

        public void SaveScore(string playerName, TimeSpan time)
        {
            GameScoreModel model = new GameScoreModel(playerName, score, DateTime.Now, level, time);
            scoreDAO.SaveScore(model);
        }

        public List<GameScoreModel> GetHighScores()
        {
            return scoreDAO.GetTopScores(10);
        }
    }
}

