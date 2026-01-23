using System;
using System.Collections.Generic;
using System.Text;
using WpfApp1.DTOs;

namespace WpfApp1.Models
{
    internal class GameResultStore
    {
        private GameResultData? _currentGameResult;
        public GameResultData? CurrentGameResult
        {
            get => _currentGameResult;
            private set
            {
                _currentGameResult = value;
                OnCurrentResultChanged?.Invoke();
            }
        }
        public event Action? OnCurrentResultChanged;
    }
}
