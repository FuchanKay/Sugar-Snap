using GUMProject.Setups;
using Scripts.Game;
using System;

namespace GUMProject.Screens
{
    partial class GameSceneUI : IUpdateScreen, ILevelScreen, IClockScreen
    {
        private InventorySetup InventorySetup;
        private PuzzleLevel PuzzleLevel;
        private GameClock GameClock;
        partial void CustomInitialize()
        {
            InventorySetup = new();
        }
        public void FetchLevel(PuzzleLevel puzzleLevel)
        {
            PuzzleLevel = puzzleLevel;
        }
        public void FetchClock(GameClock gameClock)
        {
            GameClock = gameClock;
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

            GameSceneHUDInstance.TimeMenuInstance.TimeText = GameClock.FormattedClock;
            GameSceneHUDInstance.EnemyCounterMenuInstance.EnemyCounterText = $"{PuzzleLevel.CurrentLevelState.GridPointer.EnemyReferences.Count}";

        }


    }
}
