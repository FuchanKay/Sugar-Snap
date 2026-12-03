using GUMProject.Setups;
using Scripts.Game;
using System;

namespace GUMProject.Screens
{
    partial class GameSceneUI : IUpdateScreen, ILevelScreen
    {
        private int Clock = 0;
        private InventorySetup InventorySetup;
        private PuzzleLevel PuzzleLevel;
        partial void CustomInitialize()
        {
            InventorySetup = new();
            Clock = 0;
        }
        public void FetchLevel(PuzzleLevel puzzleLevel)
        {
            PuzzleLevel = puzzleLevel;
        }
        private void SetSlotFromLevel()
        {
            LevelState levelStateHistory = PuzzleLevel.CurrentLevelState;
            InventoryManager currentInventoryData = levelStateHistory.InventoryManager;

            for(int i = 0; i < 3; i++)
            {
                string item = InventoryManager.ObjectIdToString(currentInventoryData.PlayerItems[i].Id);
                GameSceneHUDInstance.InventoryMenuInstance.Slot(i).SetSlotToItem(item, InventorySetup.GetItemDef(item));
            }
            
        }
        public void Update(int dtMs)
        {
            SetSlotFromLevel();
            GameSceneHUDInstance.LevelTitleMenuInstance.LevelTitleText = $"{PuzzleLevel.Context.LevelName}";
            GameSceneHUDInstance.InventoryMenuInstance.HandleKeyboardInput();
            Clock += dtMs;
            TimeSpan formattedClock = TimeSpan.FromMilliseconds(Clock);
            GameSceneHUDInstance.TimeMenuInstance.TimeText = $"{formattedClock:hh\\:mm\\:ss}";
            GameSceneHUDInstance.EnemyCounterMenuInstance.EnemyCounterText = $"{PuzzleLevel.CurrentLevelState.GridPointer.GetEnemyPointers().Count}";
        }
    }
}
