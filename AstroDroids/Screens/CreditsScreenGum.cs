using AstroDroids.Components.Elements;
using AstroDroids.Interfaces;
using Microsoft.Xna.Framework;
using System.Collections.Generic;

namespace AstroDroids.Screens
{
    partial class CreditsScreenGum : IMenuPage
    {
        IPageHost scene;
        public bool UpdateWhenTransitioning => false;

        public void Initialize(IPageHost scene, HintedScreenGum hinted)
        {
            this.scene = scene;

            GamepadNavigationMode = Gum.Forms.Controls.GamepadNavigationMode.Spatial;
        }

        public void Update(GameTime gameTime)
        {
            
        }

        private void AnimationController_OnCompleted()
        {
            Visual.AnimationController.OnCompleted -= AnimationController_OnCompleted;

            scene.SetPage(new MainMenuScreenGum(), false);
        }

        public void Uninitialize()
        {

        }

        public void TransitionIn()
        {
            Visual.PlayAnimation(CreditsScrollAnim);
            Visual.AnimationController.OnCompleted += AnimationController_OnCompleted;
        }

        public void TransitionOut()
        {
            Visual.PlayAnimation(Leave);
        }

        public bool TransitionFinished()
        {
            return true;
        }

        partial void CustomInitialize()
        {

        }

        public void BackPressed()
        {
            Visual.AnimationController.OnCompleted -= AnimationController_OnCompleted;
            scene.SetPage(new MainMenuScreenGum(), false);
        }
    }
}
