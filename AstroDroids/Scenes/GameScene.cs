using AstroDroids.Components.Custom;
using AstroDroids.Coroutines;
using AstroDroids.Drawables;
using AstroDroids.Entities.Friendly;
using AstroDroids.Gameplay;
using AstroDroids.Graphics;
using AstroDroids.Input;
using AstroDroids.Interfaces;
using AstroDroids.Managers;
using AstroDroids.Screens;
using Gum.Forms;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGame.Extended;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace AstroDroids.Scenes
{
    public class GameScene : Scene, IPageHost
    {
        public bool MessageBoxVisible { get { return ui.MessageBox.Visible; } }

        GameScreenGum ui;
        HintedScreenGum hinted;
        IMenuPage menuPage;

        CoroutineManager coroutineManager = new CoroutineManager();

        bool debugPaused = false;

        bool paused = false;

        Vector2 starfieldOffset = Vector2.Zero;

        bool transitioning = false;

        bool gameLost = false;
        bool levelFinished = false;

        InputMethod inputMethod;

        bool skipStartSequence = false;

        List<TutorialHighlight> highlights = new List<TutorialHighlight>();

        public GameScene()
        {

        }

        public void DisplayMessageBox(string title, string content)
        {
            ui.MessageBoxTitle.Text = title;
            ui.MessageBoxContent.SetTextNoTranslate(content);
            ui.MessageBox.Visible = true;

            ui.MessageBoxOkBtn.IsFocused = true;
        }

        public void AddHighlight(float x, float y, float width, float height)
        {
            TutorialHighlight highlight = new TutorialHighlight(x, y, width, height);

            highlights.Add(highlight);
            ui.HighlightOverlay.AddChild(highlight);
        }

        public void ClearHighlights()
        {
            ui.HighlightOverlay.Children.Clear();
            highlights.Clear();
        }

        public void HideMessageBox()
        {
            ui.MessageBox.Visible = false;
            InteractiveGue.CurrentInputReceiver = null;
        }

        public void DisplayBossWarning()
        {
            ui.BossWarning.Visible = true;
            ui.Visual.PlayAnimation(ui.Show);
        }

        public void HideBossWarning()
        {
            ui.Visual.PlayAnimation(ui.Hide);
        }

        public void DisableBossWarning()
        {
            ui.BossWarning.Visible = false;
        }

        public void SkipStartSequence()
        {
            skipStartSequence = true;
        }

        public override void Set()
        {
            inputMethod = InputSystem.GetLastInputMethod();

            Screen.GumUI.Root.Children.Clear();

            ui = new GameScreenGum();
            ui.Initialize(this);
            ui.AddToRoot();

            hinted = new HintedScreenGum();
            hinted.AddToRoot();
            hinted.HideLogoInstant();
            hinted.IsVisible = false;

            if (World == null)
                World = new GameWorld();

            if (GameStateManager.MissionInitialized())
            {
                if (GameStateManager.GetMissionType() != MissionType.Editor)
                {
                    List<string> levels = GameStateManager.GetLevels();
                    LevelManager.LoadLevel(levels[GameStateManager.GetLevelIndex()]);
                }

                GameStateManager.SetLastPowerupWave(-1);
                GameStateManager.SetTimeSinceLastPowerup(20f);
            }
            else
            {
                GameStateManager.NewState(new GameMission() { Type = MissionType.Editor });
            }

            World.Initialize();

            if (LevelManager.CurrentLevel != null)
            {
                if (LevelManager.CurrentLevel.BackgroundId == 0)
                {
                    World.Starfield = new SimulationStarfield();
                }
                else
                {
                    List<Texture2D> starfields = TextureManager.GetStarfields();
                    World.Starfield = new ImageStarfield(starfields[LevelManager.CurrentLevel.BackgroundId - 1]);
                }
            }
            else
            {
                List<Texture2D> starfields = TextureManager.GetStarfields();
                World.Starfield = new ImageStarfield(starfields[0]);
            }

            //World.AddPlayer(new Player(0, new Vector2(World.Bounds.Width / 2 - 16, World.Bounds.Bottom - 64)));

            LevelManager.StartLevel();

            SoundManager.PlayMusic(GameDatabase.GetMusic(LevelManager.CurrentLevel.MusicId));

            Screen.ResetCamera();

            if (!skipStartSequence)
                coroutineManager.StartCoroutine(levelStartSequence());
            else
            {
                Player player = new Player(0, new Vector2(World.Bounds.Width / 2 - 16, World.Bounds.Bottom - 64));
                if (GameStateManager.GetMissionType() == MissionType.Tutorial)
                {
                    player.LockMovement = true;
                    player.DisableShooting = true;
                    player.DisableWeaponSwitching = true;
                    World.PauseWaves = true;
                }
                World.AddPlayer(player);
                World.StartWaves();
            }
        }

        public override void Update(GameTime gameTime)
        {
            if (GameStateManager.GetLives() <= 0 && !gameLost)
            {
                gameLost = true;
                coroutineManager.StartCoroutine(gameOverSequence());
            }

            if (InputSystem.GetKeyDown(Keys.P))
            {
                debugPaused = !debugPaused;
            }

            if ((InputSystem.GetKeyDown(Keys.Escape) || InputSystem.GetButtonDown(Buttons.Start)) && !transitioning && !gameLost && !levelFinished && !hinted.IsVisible && !ui.MessageBox.Visible)
            {
                SetPauseState(!paused);
            }

            if (!debugPaused)
            {
                coroutineManager.Update(gameTime);

                if (!paused && !ui.MessageBox.Visible)
                {
                    InputSystem.SetMouseLock(true);

                    World.Update(gameTime);

                    float sincePowerup = GameStateManager.GetTimeSinceLastPowerup();

                    if (sincePowerup >= 30f)
                    {
                        GameStateManager.IncreasePowerupChance(gameTime.GetElapsedSeconds() * 0.5f);
                    }
                    else
                    {
                        GameStateManager.IncreasePowerupChance(gameTime.GetElapsedSeconds() * 0.1f);
                    }
                    GameStateManager.IncreaseTimeSinceLastPowerup(gameTime.GetElapsedSeconds());

                    if (World.camEntity.PathManager == null || !World.camEntity.PathManager.Active)
                    {
                        starfieldOffset.Y += (float)gameTime.ElapsedGameTime.TotalSeconds * 50f;
                    }
                    else
                    {
                        starfieldOffset -= World.camEntity.PathManager.Direction * 2f;
                    }
                }
                else
                {
                    InputSystem.SetMouseLock(false);
                }

                if(!paused)
                {
                    foreach (var item in highlights)
                    {
                        item.Update(gameTime);
                    }
                }

                if (menuPage != null)
                {
                    if (!transitioning && (InputSystem.IsActionDown(GameAction.NextWeapon) || InputSystem.GetRMBDown() || InputSystem.GetButtonDown(Buttons.B)))
                    {
                        menuPage.BackPressed();
                    }

                    //we are checking for menuPage a second time because HideHinted can set it to null
                    if ((!transitioning || menuPage.UpdateWhenTransitioning) && menuPage != null)
                        menuPage.Update(gameTime);
                }

                InputMethod newInputMethod = InputSystem.GetLastInputMethod();

                if (inputMethod != newInputMethod)
                {
                    inputMethod = newInputMethod;
                    hinted.InputMethodChanged(inputMethod);
                }
            }
            else
            {
                InputSystem.SetMouseLock(false);
            }

            int score = GameStateManager.GetScore();
            string scoreString = score.ToString();

            ui.ScoreLabel.Text = scoreString;
            ui.ScoreExtraLifeLabel.Text = scoreString;

            int previousThreshold = GameStateManager.PreviousExtraLivesThreshold;
            int nextThreshold = GameStateManager.NextExtraLivesThreshold;

            float progress = (float)(score - previousThreshold) / (nextThreshold - previousThreshold);

            ui.ScoreExtraLifeContainer.Height = progress * 13f;
            ui.ScoreExtraLifeContainer.Y = 21f - progress * 13f;

            ui.LivesLabel.Text = GameStateManager.GetLives().ToString();
            ui.PowerLabel.Text = $"{GameStateManager.GetFirepower()}/5";
            ui.WeaponPanelIcon.Texture = GameStateManager.GetWeaponIcon();

            if (World.BossEntity != null)
            {
                ui.BossPanel.Visible = true;
                ui.BossHPBar.BarPercent = (float)World.BossEntity.GetHealth() / World.BossEntity.GetStartingHealth() * 100f;
            }
            else
            {
                ui.BossPanel.Visible = false;
            }

            byte bottomAlpha = 255;
            byte scoreAlpha = 255;
            byte bossAlpha = 255;


            foreach (var item in World.GetPlayers())
            {
                float dist = Vector2.Distance(item.Transform.Position, World.Bounds.BottomLeft);

                float alpha = MathHelper.Clamp((dist - 100f) / 100f, 0f, 1f);

                byte bottomAlphac = (byte)(alpha * 255f);

                if (bottomAlphac < bottomAlpha)
                    bottomAlpha = bottomAlphac;


                dist = Vector2.Distance(item.Transform.Position, World.Bounds.TopLeft);

                alpha = MathHelper.Clamp((dist - 100f) / 100f, 0f, 1f);

                byte scoreAlphac = (byte)(alpha * 255f);

                if (scoreAlphac < scoreAlpha)
                    scoreAlpha = scoreAlphac;


                dist = Vector2.Distance(item.Transform.Position, new Vector2(World.Bounds.Center.X, World.Bounds.Top));

                alpha = MathHelper.Clamp((dist - 100f) / 100f, 0f, 1f);

                byte bossAlphac = (byte)(alpha * 255f);

                if (bossAlphac < bossAlpha)
                    bossAlpha = bossAlphac;

            }

            ui.WeaponPanelBG.Alpha = bottomAlpha;
            ui.WeaponPanelIcon.Alpha = bottomAlpha;

            ui.BottomPanelBG.Alpha = bottomAlpha;
            ui.ShipIcon.Alpha = bottomAlpha;
            ui.PowerIcon.Alpha = bottomAlpha;

            (ui.PowerLabel.Visual as TextRuntime).Alpha = bottomAlpha;
            (ui.LivesLabel.Visual as TextRuntime).Alpha = bottomAlpha;


            ui.ScorePanelBG.Alpha = scoreAlpha;
            (ui.ScoreLabel.Visual as TextRuntime).Alpha = scoreAlpha;
            (ui.ScoreExtraLifeLabel.Visual as TextRuntime).Alpha = scoreAlpha;


            ui.BossPanelBG.Alpha = bossAlpha;
            ui.BossHPBar.FindVisual<NineSliceRuntime>("Background").Alpha = bossAlpha;
            ui.BossHPBar.FindVisual<NineSliceRuntime>("BarContainer").Alpha = bossAlpha;
            ui.BossHPBar.FindVisual<NineSliceRuntime>("Bar").Alpha = bossAlpha;

            if (InputSystem.GetKeyDown(Keys.F5))
            {
                GameStateManager.Firepower += 1;
                if (GameStateManager.GetFirepower() > 5)
                {
                    GameStateManager.Firepower = 1;
                }
            }

            if (InputSystem.GetKeyDown(Keys.F6))
            {
                GameStateManager.Lives += 1;
                if (GameStateManager.Lives > 99)
                {
                    GameStateManager.Lives = 99;
                }
            }

            if (InputSystem.GetKeyDown(Keys.F7))
            {
                foreach (var item in World.Enemies.ToList())
                {
                    if (item.CanBeDamaged)
                        item.Damage(20000, false);
                }
            }

            if (InputSystem.GetKeyDown(Keys.F8))
            {
                FinishLevel();
            }

            if (ui.BossWarning.Visible)
            {
                ui.BossWarningBottomLines.FindVisual<SpriteRuntime>("LinesSprite").TextureLeft += 1;
                ui.BossWarningTopLines.FindVisual<SpriteRuntime>("LinesSprite").TextureLeft += 1;
            }
        }

        public void Highscore(bool highscore)
        {
            InputSystem.SetMouseLock(false);
            coroutineManager.StartCoroutine(TransitionToSceneCoroutine(new MainMenuScene(GameStateManager.GetMissionProgress(), highscore)));
        }

        public void SaveAndQuit()
        {
            InputSystem.SetMouseLock(false);

            if (LevelManager.Playtesting)
            {
                LevelManager.QuitPlaytest();
            }
            else
            {
                coroutineManager.StartCoroutine(TransitionToSceneCoroutine(new MainMenuScene()));
            }
        }

        public void SetPauseState(bool paused)
        {
            this.paused = paused;
            ui.PauseMenu.Visible = paused;

            if (paused)
            {
                ui.ResumeBtn.IsFocused = true;
            }
            else
            {
                InteractiveGue.CurrentInputReceiver = null;
            }
        }

        public override void Draw(GameTime gameTime)
        {
            Matrix projection = Matrix.CreateOrthographicOffCenter(0, Screen.ScreenWidth, Screen.ScreenHeight, 0, 0, 1);
            Matrix uv_transform = Screen.GetUVTransform(TextureManager.GetStarfield(), starfieldOffset, 1f, Screen.Viewport);

            Screen.Infinite.Parameters["view_projection"].SetValue(projection);
            Screen.Infinite.Parameters["uv_transform"].SetValue(Matrix.Invert(uv_transform));

            World.Draw(gameTime);
        }

        IEnumerator levelStartSequence()
        {
            MissionType type = GameStateManager.GetMissionType();

            if (TransitionManager.State != TransitionState.Idle)
                yield return new WaitUntil(() => TransitionManager.State == TransitionState.Idle);

            Player player = new Player(0, new Vector2(World.Bounds.Width / 2 - 16, World.Bounds.Bottom - 64));
            if (GameStateManager.GetMissionType() == MissionType.Tutorial)
            {
                player.LockMovement = true;
                player.DisableShooting = true;
                player.DisableWeaponSwitching = true;
                World.PauseWaves = true;
            }
            World.AddPlayer(player);

            ui.MissionStatusContainer.Visible = true;
            switch (type)
            {
                case MissionType.Tutorial:
                    ui.MissionStatusLabel.Text = "T_Tutorial";
                    break;
                case MissionType.Story:
                    ui.MissionStatusLabel.Text = $"T_Level{GameStateManager.GetLevelIndex() + 1}";
                    break;
                case MissionType.BossRush:
                    ui.MissionStatusLabel.Text = "T_BossRush";
                    break;
                default:
                case MissionType.Editor:
                    ui.MissionStatusLabel.SetTextNoTranslate("Playtesting");
                    break;
            }
            ui.Visual.PlayAnimation(ui.ShowMissionStatus);

            yield return new WaitUntil(() => ui.Visual.AnimationController.IsStopped);

            yield return new WaitForSeconds(2f);

            ui.Visual.PlayAnimation(ui.HideMissionStatus);
            yield return new WaitUntil(() => ui.Visual.AnimationController.IsStopped);

            ui.MissionStatusContainer.Visible = false;

            yield return new WaitForSeconds(2f);

            World.StartWaves();
        }
        
        IEnumerator gameOverSequence()
        {
            ui.MissionStatusContainer.Visible = true;
            ui.MissionStatusLabel.Text = "T_GameOver";
            ui.Visual.PlayAnimation(ui.ShowMissionStatus);

            yield return new WaitUntil(() => ui.Visual.AnimationController.IsStopped);

            yield return new WaitForSeconds(2f);

            if (!LevelManager.Playtesting && GameStateManager.GetMissionType() == MissionType.Story)
            {
                //check if player's score made it into top 10
                if (SaveManager.curSave.Scores.Count == 0 || SaveManager.curSave.Scores.Last().Score < GameStateManager.GetScore() || SaveManager.curSave.Scores.Count < 10)
                {
                    Highscore(true);
                }
                else
                {
                    Highscore(false);
                }
                GameStateManager.ClearState();
            }
            else
            {
                SaveAndQuit();
            }
        }

        IEnumerator missionFinishedSequence()
        {
            bool nextLevel = false;
            SoundManager.PlayMusic("Sci-fi Puzzle Clear (Jingle)", false);
            ui.MissionStatusContainer.Visible = true;

            if (!LevelManager.Playtesting && GameStateManager.GetLevels().Count - 1 > GameStateManager.GetLevelIndex())
            {
                nextLevel = true;
                GameStateManager.IncreaseLevelIndex();
                ui.MissionStatusLabel.Text = "T_LevelComplete";
            }
            else
            {
                ui.MissionStatusLabel.Text = "T_MissionComplete";
            }
            ui.Visual.PlayAnimation(ui.ShowMissionStatus);

            yield return new WaitUntil(() => ui.Visual.AnimationController.IsStopped && SoundManager.CurrentMusic == "Sci-fi Puzzle Clear (Jingle)" && SoundManager.IsMusicStopped);

            yield return new WaitForSeconds(2f);

            var missionType = GameStateManager.GetMissionType();
            
            if (!nextLevel)
            {
                if (!LevelManager.Playtesting)
                {
                    if (missionType == MissionType.Story)
                    {
                        GameStateManager.SetVictory(true);
                        SaveManager.curSave.FinishedStory = true;
                        if (SaveManager.curSave.Scores.Count == 0 || SaveManager.curSave.Scores.Last().Score < GameStateManager.GetScore() || SaveManager.curSave.Scores.Count < 10)
                        {
                            Highscore(true);
                        }
                        else
                        {
                            Highscore(false);
                        }
                        GameStateManager.ClearState();
                    }
                    else if (missionType == MissionType.BossRush)
                    {
                        GameStateManager.SetVictory(true);
                        Highscore(false);
                    }
                    else
                    {
                        SaveAndQuit();
                    }
                }
                else
                {
                    SaveAndQuit();
                }
            }
            else
            {
                if (missionType == MissionType.Story)
                {
                    SaveManager.curSave.ReachedLevel = System.Math.Max(SaveManager.curSave.ReachedLevel, GameStateManager.GetLevelIndex());
                    GameStateManager.SaveState();
                }
                coroutineManager.StartCoroutine(TransitionToSceneCoroutine(new GameScene()));
            }
        }

        IEnumerator TransitionToSceneCoroutine(Scene scene)
        {
            transitioning = true;
            InputSystem.ClearUIKeys();
            InputSystem.DisableUIMouse();
            InteractiveGue.CurrentInputReceiver = null;

            TransitionManager.SetState(TransitionState.In);

            yield return new WaitUntil(() => TransitionManager.State == TransitionState.Out || TransitionManager.State == TransitionState.Idle);

            Screen.GumUI.Root.Children.Clear();

            SceneManager.SetScene(scene);

            transitioning = false;
            InputSystem.AddUIKeys();
            InputSystem.EnableUIMouse();
        }

        public void FinishLevel()
        {
            if (levelFinished || gameLost)
                return;

            levelFinished = true;
            coroutineManager.StartCoroutine(missionFinishedSequence());
        }

        public override void DrawDebug(GameTime gameTime)
        {
            if (debugPaused)
            {
                Screen.spriteBatch.Begin();
                Screen.DrawText("Paused", new Vector2(120, 10), Color.White, 12f);
                Screen.spriteBatch.End();
            }

            if (World != null)
                World.DrawDebug();
        }


        IEnumerator PageTransition(FrameworkElement page, bool hideLogo)
        {
            transitioning = true;
            InputSystem.ClearUIKeys();
            InputSystem.DisableUIMouse();
            InteractiveGue.CurrentInputReceiver = null;

            if (this.menuPage != null)
            {
                this.menuPage.TransitionOut();
                //(this.menuPage as FrameworkElement).Visual.AnimationController.OnCompleted += () => { transitioning = false; };
                yield return new WaitUntil(this.menuPage.TransitionFinished);
            }

            if (this.menuPage != null)
            {
                this.menuPage.Uninitialize();
            }
            this.menuPage = null;
            hinted.HostPane.Children.Clear();
            hinted.ClearHints();

            hinted.HostPane.AddChild(page);

            if (page is IMenuPage menuPage)
            {
                menuPage.Initialize(this, hinted);
                this.menuPage = menuPage;

                menuPage.TransitionIn();
                yield return new WaitUntil(this.menuPage.TransitionFinished);
            }

            transitioning = false;
            InputSystem.AddUIKeys();
            InputSystem.EnableUIMouse();

            yield return null;
        }

        public void SetPage(FrameworkElement page, bool hideLogo)
        {
            ui.PauseMenu.Visible = false;
            hinted.IsVisible = true;
            coroutineManager.StartCoroutine(PageTransition(page, hideLogo));
        }

        public void HideHinted()
        {
            hinted.IsVisible = false;
            hinted.HostPane.Children.Clear();
            hinted.ClearHints();
            menuPage = null;

            ui.ResumeBtn.IsFocused = true;
            ui.PauseMenu.Visible = true;
        }

        public void TransitionClose()
        {

        }

        public void TransitionToScene(Scene scene)
        {
            coroutineManager.StartCoroutine(TransitionToSceneCoroutine(scene));
        }

        internal void SetLevelHelpText(string text)
        {
            ui.LevelHelpLabel.SetTextNoTranslate(text);
        }

        internal void ShowLevel3Help()
        {
            ui.Level3Help.Visible = true;
        }

        internal void HideLevel3Help()
        {
            ui.Level3Help.Visible = false;
        }
    }
}
