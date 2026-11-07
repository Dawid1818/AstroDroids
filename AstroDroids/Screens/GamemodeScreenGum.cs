using AstroDroids.Components.Elements;
using AstroDroids.Gameplay;
using AstroDroids.Interfaces;
using AstroDroids.Managers;
using AstroDroids.Scenes;
using Microsoft.Xna.Framework;
using System;

namespace AstroDroids.Screens
{
    partial class GamemodeScreenGum : IMenuPage
    {
        IPageHost scene;
        public bool UpdateWhenTransitioning => false;
        public void Initialize(IPageHost scene, HintedScreenGum hinted)
        {
            this.scene = scene;

            ReturnBtn.Click += ReturnBtn_Click;
            BossRushBtn.Click += BossRushBtn_Click;
            StoryBtn.Click += StoryBtn_Click;
            TutorialBtn.Click += TutorialBtn_Click;

            hinted.AddHint("T_Navigate", Icon2.IconCategory.ArrowKeys, Icon2.IconCategory.ControllerLeftJoystick, Icon2.IconCategory.MouseNMB);
            hinted.AddHint("T_Select", Icon2.IconCategory.ZKey, Icon2.IconCategory.ControllerA, Icon2.IconCategory.MouseLMB);
            hinted.AddHint("T_Return", Icon2.IconCategory.XKey, Icon2.IconCategory.ControllerB, Icon2.IconCategory.MouseRMB);

            GamepadNavigationMode = Gum.Forms.Controls.GamepadNavigationMode.Spatial;

            TutorialBtn.SpatialNavigationDown = ReturnBtn;
            BossRushBtn.SpatialNavigationDown = ReturnBtn;
        }


        public void Update(GameTime gameTime)
        {

        }

        private void TutorialBtn_Click(object sender, EventArgs e)
        {
            GameStateManager.NewState(GameDatabase.GetMission(MissionType.Tutorial));

            scene.TransitionToScene(new GameScene());
        }

        private void StoryBtn_Click(object sender, EventArgs e)
        {
            if(SaveManager.curSave.MissionProgress != null)
            {
                scene.SetPage(new ContinueScreenGum(), true);
            }
            else
            {
                scene.SetPage(new MissionScreenGum(), true);
            }
        }

        private void BossRushBtn_Click(object sender, EventArgs e)
        {
            GameStateManager.NewState(GameDatabase.GetMission(MissionType.BossRush));

            scene.TransitionToScene(new GameScene());
        }

        private void AnimationController_OnCompleted()
        {
            ReturnBtn.IsFocused = true;
            Visual.AnimationController.OnCompleted -= AnimationController_OnCompleted;
        }

        public void Uninitialize()
        {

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

        public bool TransitionFinished()
        {
            return Visual.AnimationController.IsStopped;
        }

        private void ReturnBtn_Click(object sender, System.EventArgs e)
        {
            scene.SetPage(new MainMenuScreenGum(), false);
        }

        partial void CustomInitialize()
        {

        }

        public void BackPressed()
        {
            scene.SetPage(new MainMenuScreenGum(), false);
        }
    }
}
