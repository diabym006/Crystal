using System;

namespace CrystalSiege.Managers
{
    /// <summary>
    /// Manages overall game state.
    /// </summary>
    public class GameStateManager
    {
        public GameState CurrentState { get; private set; }
        public bool IsGameOver { get; private set; }
        public bool IsGameWon { get; private set; }
        public int Score { get; private set; }

        public event Action<GameState>? OnStateChanged;
        public event Action? OnGameOver;
        public event Action? OnGameWon;

        public GameStateManager()
        {
            CurrentState = GameState.MainMenu;
            IsGameOver = false;
            IsGameWon = false;
            Score = 0;
        }

        public void ChangeState(GameState newState)
        {
            if (CurrentState != newState)
            {
                CurrentState = newState;
                OnStateChanged?.Invoke(newState);
            }
        }

        public void GameOver(string reason = "Crystal destroyed!")
        {
            IsGameOver = true;
            CurrentState = GameState.GameOver;
            OnGameOver?.Invoke();
        }

        public void WinGame(int finalScore)
        {
            IsGameWon = true;
            Score = finalScore;
            CurrentState = GameState.Victory;
            OnGameWon?.Invoke();
        }

        public void AddScore(int points)
        {
            Score += points;
        }

        public void Reset()
        {
            IsGameOver = false;
            IsGameWon = false;
            Score = 0;
            CurrentState = GameState.Playing;
        }
    }

    public enum GameState
    {
        MainMenu,
        Playing,
        Paused,
        GameOver,
        Victory,
        Settings
    }
}
