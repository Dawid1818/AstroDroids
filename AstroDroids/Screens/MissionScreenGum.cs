using AstroDroids.Components.Custom;
using AstroDroids.Components.Elements;
using AstroDroids.Gameplay;
using AstroDroids.Interfaces;
using AstroDroids.Managers;
using AstroDroids.Scenes;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using System.Collections.Generic;

namespace AstroDroids.Screens
{
    partial class MissionScreenGum : IMenuPage
    {
        IPageHost scene;

        List<LevelCard> cards = new List<LevelCard>();

        int selectedLevel = 0;

        public bool UpdateWhenTransitioning => false;

        int maxLevel = 0;

        public void BackPressed()
        {
            Return();
        }

        public void Initialize(IPageHost scene, HintedScreenGum hinted)
        {
            this.scene = scene;

            ReturnBtn.Click += ReturnBtn_Click;
            PlayBtn.Click += PlayBtn_Click;
            PrevLevelBtn.Click += PrevLevelBtn_Click;
            NextLevelBtn.Click += NextLevelBtn_Click;

            hinted.AddHint("T_Navigate", Icon2.IconCategory.ArrowKeys, Icon2.IconCategory.ControllerLeftJoystick, Icon2.IconCategory.MouseNMB);
            hinted.AddHint("T_Select", Icon2.IconCategory.ZKey, Icon2.IconCategory.ControllerA, Icon2.IconCategory.MouseLMB);
            hinted.AddHint("T_Return", Icon2.IconCategory.XKey, Icon2.IconCategory.ControllerB, Icon2.IconCategory.MouseRMB);

            ReturnBtn.SpatialNavigationUp = PrevLevelBtn;
            PlayBtn.SpatialNavigationUp = NextLevelBtn;
            PrevLevelBtn.SpatialNavigationRight = NextLevelBtn;
            PrevLevelBtn.SpatialNavigationDown = ReturnBtn;
            NextLevelBtn.SpatialNavigationLeft = PrevLevelBtn;
            NextLevelBtn.SpatialNavigationDown = PlayBtn;

            GamepadNavigationMode = Gum.Forms.Controls.GamepadNavigationMode.Spatial;

            Level1Card.NameLabel.Text = "T_Level1";
            Level1Card.Preview.Texture = TextureManager.Get("Level Previews/Level1");
            Level2Card.NameLabel.Text = "T_Level2";
            Level2Card.Preview.Texture = TextureManager.Get("Level Previews/Level2");
            Level3Card.NameLabel.Text = "T_Level3";
            Level3Card.Preview.Texture = TextureManager.Get("Level Previews/Level3");
            Level4Card.NameLabel.Text = "T_Level4";
            Level4Card.Preview.Texture = TextureManager.Get("Level Previews/Level4");
            Level5Card.NameLabel.Text = "T_Level5";
            Level5Card.Preview.Texture = TextureManager.Get("Level Previews/Level5");

            cards.Add(Level1Card);
            cards.Add(Level2Card);
            cards.Add(Level3Card);
            cards.Add(Level4Card);
            cards.Add(Level5Card);

            maxLevel = SaveManager.curSave.ReachedLevel;

            for (int i = maxLevel + 1; i < cards.Count; i++)
            {
                cards[i].LockLayer.Visible = true;
                cards[i].PanelBG.Color = Color.Gray;
            }
        }

        private void AnimationController_OnCompleted()
        {
            ReturnBtn.IsFocused = true;
            Visual.AnimationController.OnCompleted -= AnimationController_OnCompleted;
        }

        private void NextLevelBtn_Click(object sender, System.EventArgs e)
        {
            selectedLevel++;

            if (selectedLevel > 4)
                selectedLevel = 4;

            if (selectedLevel > maxLevel)
                selectedLevel = maxLevel;
        }

        private void PrevLevelBtn_Click(object sender, System.EventArgs e)
        {
            selectedLevel--;

            if (selectedLevel < 0)
                selectedLevel = 0;
        }

        public void Update(GameTime gameTime)
        {
            float lerpSpeed = 10f;

            for (int i = 0; i < cards.Count; i++)
            {
                LevelCard card = cards[i];

                int targetX = 290 * (i - selectedLevel);

                card.X = MathHelper.Lerp(card.X, targetX, lerpSpeed * gameTime.GetElapsedSeconds());
            }
        }

        private void PlayBtn_Click(object sender, System.EventArgs e)
        {
            GameStateManager.NewState(GameDatabase.GetMission(MissionType.Story), selectedLevel);
            scene.TransitionToScene(new GameScene());
        }

        private void ReturnBtn_Click(object sender, System.EventArgs e)
        {
            Return();
        }

        public bool TransitionFinished()
        {
            return Visual.AnimationController.IsStopped;
        }

        public void TransitionIn()
        {
            Visual.PlayAnimation(Enter);
            Visual.AnimationController.OnCompleted += AnimationController_OnCompleted;
        }

        public void TransitionOut()
        {
            Visual.PlayAnimation(Leave);
        }

        public void Uninitialize()
        {

        }

        partial void CustomInitialize()
        {

        }

        void Return()
        {
            scene.SetPage(new GamemodeScreenGum(), true);
        }
    }
}
