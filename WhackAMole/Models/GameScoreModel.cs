/*
 * Moses Muamba-Nzambi
 * CST - 250
 * 03/01/2026
 * Whack-A-Mole
 */

using System;

namespace WhackAMole.Models
{
    public class GameScoreModel
    {
        public string PlayerName { get; set; }
        public int Score { get; set; }
        public DateTime DatePlayed { get; set; }
        public int Level { get; set; }
        public TimeSpan TimeElapsed { get; set; }

        public GameScoreModel(string playerName, int score, DateTime datePlayed, int level, TimeSpan timeElapsed)
        {
            PlayerName = playerName;
            Score = score;
            DatePlayed = datePlayed;
            Level = level;
            TimeElapsed = timeElapsed;
        }

        public override string ToString()
        {
            return $"{PlayerName}|{Score}|{DatePlayed:yyyy-MM-dd HH:mm:ss}|{Level}|{TimeElapsed:hh\\:mm\\:ss}";
        }
    }
}
