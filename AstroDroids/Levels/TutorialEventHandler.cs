using AstroDroids.Coroutines;
using AstroDroids.Entities.Friendly;
using AstroDroids.Gameplay;
using AstroDroids.Graphics;
using AstroDroids.Input;
using AstroDroids.Managers;
using AstroDroids.Scenes;
using Gum;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using System;
using System.Collections;
using System.Linq;

namespace AstroDroids.Levels
{
    public class TutorialEventHandler : LevelEventHandler
    {
        public override void RegisterEvents()
        {
            base.RegisterEvents();

            AddEvent(10, "Tutorial1", () =>
            {
                Scene.World.StartCoroutine(TutorialCoro());
            });

            AddEvent(11, "Tutorial2", () =>
            {
                Scene.World.StartCoroutine(OutroCoro());
            });
        }

        string Translate(string key)
        {
            return GumService.Default.LocalizationService.Translate(key);
        }

        Keys GetKey(GameAction action)
        {
            return SettingsManager.curSettings.Actions[action].KeyboardKey;
        }

        Buttons GetButton(GameAction action)
        {
            return SettingsManager.curSettings.Actions[action].GamepadButton;
        }

        IEnumerator OutroCoro()
        {
            GameScene gameScene = Scene as GameScene;

            gameScene.DisplayMessageBox("T_Tutorial13Title", Translate("T_Tutorial13Content"));
            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);
        }

        IEnumerator TutorialCoro()
        {
            yield return null;
            GameScene gameScene = Scene as GameScene;

            Player player = gameScene.World.GetRandomPlayer();

            player.LockMovement = true;
            player.DisableShooting = true;
            player.DisableWeaponSwitching = true;



            //Intro

            gameScene.DisplayMessageBox("T_Tutorial1Title", Translate("T_Tutorial1Content"));

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);
            //

            //Movement tutorial
            gameScene.DisplayMessageBox("T_Tutorial2Title", string.Format(Translate("T_Tutorial2Content"), GetKey(GameAction.Up).ToString(), GetKey(GameAction.Left).ToString(), GetKey(GameAction.Down).ToString(), GetKey(GameAction.Right).ToString(), GetButton(GameAction.Up).ToString(), GetButton(GameAction.Left).ToString(), GetButton(GameAction.Down).ToString(), GetButton(GameAction.Right).ToString(), GetKey(GameAction.Focus).ToString(), GetButton(GameAction.Focus).ToString()));

            if (player != null)
            {
                RectangleF bbox = player.ToRectangleF();
                bbox.Inflate(32f, 32f);
                bbox.Offset(player.Width, player.Height);
                gameScene.AddHighlight(player.Transform.Position.X, player.Transform.Position.Y, bbox.Width, bbox.Height);
            }

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);

            gameScene.ClearHighlights();

            string locYes = Translate("T_Yes");
            string locNo = Translate("T_No");

            gameScene.SetLevelHelpText(string.Format(Translate("T_Tutorial2Help"), locNo, locNo, locNo, locNo));
            gameScene.ShowLevel3Help();


            bool movedLeft = false;
            bool movedRight = false;
            bool movedUp = false;
            bool movedDown = false;
            Vector2 savedPos = player.GetPosition();

            while (true)
            {
                Vector2 curPos = player.GetPosition();

                bool updateText = false;

                if (savedPos.X < curPos.X && !movedRight)
                {
                    movedRight = true;
                    updateText = true;
                }

                if (savedPos.X > curPos.X && !movedLeft)
                {
                    movedLeft = true;
                    updateText = true;
                }

                if (savedPos.Y < curPos.Y && !movedDown)
                {
                    movedDown = true;
                    updateText = true;
                }

                if (savedPos.Y > curPos.Y && !movedUp)
                {
                    movedUp = true;
                    updateText = true;
                }

                savedPos = curPos;

                if (updateText)
                {
                    gameScene.SetLevelHelpText(string.Format(Translate("T_Tutorial2Help"), movedUp ? locYes : locNo, movedLeft ? locYes : locNo, movedDown ? locYes : locNo, movedRight ? locYes : locNo));
                }

                if (movedLeft && movedRight && movedDown && movedUp)
                {
                    break;
                }

                player.LockMovement = false;

                yield return null;
            }

            SoundManager.PlaySound("Success");
            yield return new WaitForSeconds(1f);

            gameScene.HideLevel3Help();
            yield return new WaitForSeconds(0.5f);
            //

            //Shooting (Pulse Cannon) tutorial
            gameScene.DisplayMessageBox("T_Tutorial3Title", string.Format(Translate("T_Tutorial3Content"), GetKey(GameAction.Fire).ToString(), GetButton(GameAction.Fire).ToString()));

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);

            gameScene.World.ProgressOneWave = true;
            yield return new WaitUntil(() => gameScene.World.GetCurrentWave() == 1 && gameScene.World.Neutrals.OfType<TutorialTarget>().Count() > 0);

            int targetsLeft = gameScene.World.Neutrals.OfType<TutorialTarget>().Count();

            gameScene.SetLevelHelpText(string.Format(Translate("T_Tutorial3Help"), targetsLeft.ToString()));
            gameScene.ShowLevel3Help();

            player.DisableShooting = false;

            while (true)
            {
                targetsLeft = gameScene.World.Neutrals.OfType<TutorialTarget>().Count();
                //targetsLeft = 2;

                gameScene.SetLevelHelpText(string.Format(Translate("T_Tutorial3Help"), targetsLeft.ToString()));

                if (targetsLeft <= 0)
                    break;
                else
                    yield return null;
            }

            SoundManager.PlaySound("Success");
            yield return new WaitForSeconds(1f);

            gameScene.HideLevel3Help();
            yield return new WaitForSeconds(0.5f);
            //

            //Pulse Cannon explanation
            gameScene.DisplayMessageBox("T_Tutorial4Title", Translate("T_Tutorial4Content"));

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);
            //

            //Laser Cannon tutorial
            gameScene.DisplayMessageBox("T_Tutorial5Title", string.Format(Translate("T_Tutorial5Content"), GetKey(GameAction.NextWeapon).ToString(), GetButton(GameAction.NextWeapon).ToString()));

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);

            player.DisableShooting = true;

            gameScene.World.ProgressOneWave = true;

            yield return new WaitUntil(() => gameScene.World.GetCurrentWave() == 2 && gameScene.World.Neutrals.OfType<TutorialTarget>().Count() > 0);

            targetsLeft = gameScene.World.Neutrals.OfType<TutorialTarget>().Count();

            gameScene.SetLevelHelpText(string.Format(Translate("T_Tutorial5Help"), locNo, targetsLeft.ToString()));
            gameScene.ShowLevel3Help();

            player.DisableWeaponSwitching = false;

            yield return new WaitUntil(() => GameStateManager.CurrentWeapon == 1);

            player.DisableWeaponSwitching = true;
            player.DisableShooting = false;

            while (true)
            {
                targetsLeft = gameScene.World.Neutrals.OfType<TutorialTarget>().Count();
                //targetsLeft = 2;

                gameScene.SetLevelHelpText(string.Format(Translate("T_Tutorial5Help"), locYes, targetsLeft.ToString()));

                if (targetsLeft <= 0)
                    break;
                else
                    yield return null;
            }

            SoundManager.PlaySound("Success");
            yield return new WaitForSeconds(1f);

            gameScene.HideLevel3Help();
            yield return new WaitForSeconds(0.5f);
            //


            //Plasma Mortar tutorial
            gameScene.DisplayMessageBox("T_Tutorial6Title", Translate("T_Tutorial6Content"));

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);

            player.DisableShooting = true;

            gameScene.World.ProgressOneWave = true;

            yield return new WaitUntil(() => gameScene.World.GetCurrentWave() == 3 && gameScene.World.Neutrals.OfType<TutorialTarget>().Count() > 0);

            targetsLeft = gameScene.World.Neutrals.OfType<TutorialTarget>().Count();

            gameScene.SetLevelHelpText(string.Format(Translate("T_Tutorial6Help"), locNo, targetsLeft.ToString()));
            gameScene.ShowLevel3Help();

            player.DisableWeaponSwitching = false;

            yield return new WaitUntil(() => GameStateManager.CurrentWeapon == 2);

            player.DisableWeaponSwitching = true;
            player.DisableShooting = false;

            while (true)
            {
                targetsLeft = gameScene.World.Neutrals.OfType<TutorialTarget>().Count();
                //targetsLeft = 2;

                gameScene.SetLevelHelpText(string.Format(Translate("T_Tutorial6Help"), locYes, targetsLeft.ToString()));

                if (targetsLeft <= 0)
                    break;
                else
                    yield return null;
            }

            SoundManager.PlaySound("Success");
            yield return new WaitForSeconds(1f);

            gameScene.HideLevel3Help();
            yield return new WaitForSeconds(0.5f);
            //


            //Interface tutorial
            player.DisableShooting = true;
            gameScene.DisplayMessageBox("T_Tutorial7Title", Translate("T_Tutorial7Content"));

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);

            gameScene.DisplayMessageBox("T_Tutorial8Title", Translate("T_Tutorial8Content"));
            gameScene.AddHighlight(55, 11, 113, 30);

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);
            gameScene.ClearHighlights();

            gameScene.DisplayMessageBox("T_Tutorial9Title", Translate("T_Tutorial9Content"));
            gameScene.AddHighlight(60, Screen.ScreenHeight - 62, 120, 120);

            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);
            gameScene.ClearHighlights();

            gameScene.DisplayMessageBox("T_Tutorial10Title", Translate("T_Tutorial10Content"));
            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);

            gameScene.DisplayMessageBox("T_Tutorial11Title", Translate("T_Tutorial11Content"));
            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);

            gameScene.DisplayMessageBox("T_Tutorial12Title", Translate("T_Tutorial12Content"));
            yield return new WaitUntil(() => !gameScene.MessageBoxVisible);

            player.DisableShooting = false;
            player.DisableWeaponSwitching = false;
            player.LockMovement = false;

            gameScene.World.PauseWaves = false;
        }
    }
}
