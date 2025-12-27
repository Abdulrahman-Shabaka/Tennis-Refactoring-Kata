namespace Tennis
{
    public class TennisGame1(string player1Name, string player2Name) : ITennisGame
    {
        private int _player1Score;
        private int _player2Score;

        public void WonPoint(string playerName)
        {
            IncrementScore(playerName);
        }

        private void IncrementScore(string playerName)
        {
            if (playerName == "player1")
                _player1Score += 1;
            else
                _player2Score += 1;
        }

        public string GetScore()
        {
            var score = "";
            if (_player1Score == _player2Score)
            {
                score = SetScoreWhenDraw();
            }
            else if (_player1Score >= 4 || _player2Score >= 4)
            {
                score = SetScoreForScoreMoreThan3();
            }
            else
            {
                score = SesScoreForScoreEqual3OrLess(score);
            }
            return score;
        }

        private string SesScoreForScoreEqual3OrLess(string score)
        {
            for (var i = 1; i < 3; i++)
            {
                int tempScore;
                if (i == 1) tempScore = _player1Score;
                else { score += "-"; tempScore = _player2Score; }
                switch (tempScore)
                {
                    case 0:
                        score += "Love";
                        break;
                    case 1:
                        score += "Fifteen";
                        break;
                    case 2:
                        score += "Thirty";
                        break;
                    case 3:
                        score += "Forty";
                        break;
                }
            }

            return score;
        }

        private string SetScoreForScoreMoreThan3()
        {
            var minusResult = _player1Score - _player2Score;
            var score = minusResult switch
            {
                1 => "Advantage player1",
                -1 => "Advantage player2",
                >= 2 => "Win for player1",
                _ => "Win for player2"
            };
            return score;
        }

        private string SetScoreWhenDraw()
        {
            var score = _player1Score switch
            {
                0 => "Love-All",
                1 => "Fifteen-All",
                2 => "Thirty-All",
                _ => "Deuce"
            };
            return score;
        }
    }
}

