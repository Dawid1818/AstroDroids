using Gum.Converters;
using Gum.DataTypes;
using Gum.Managers;
using Gum.Wireframe;
using Microsoft.Xna.Framework;
using MonoGame.Extended;
using RenderingLibrary.Graphics;

namespace AstroDroids.Components.Custom
{
    partial class TutorialHighlight
    {
        float initialWidth;
        float initialHeight;
        float targetWidth;
        float targetHeight;
        float speed = 50f;

        public TutorialHighlight(float x, float y, float width, float height)
        {
            X = x;
            Y = y;
            Width = width * 1.5f;
            Height = height * 1.5f;

            initialWidth = Width;
            initialHeight = Height;
            targetWidth = width;
            targetHeight = height;
        }

        partial void CustomInitialize()
        {
            
        }

        public void Update(GameTime gameTime)
        {
            if(targetWidth < Width)
            {
                Width -= gameTime.GetElapsedSeconds() * speed;
                if (Width < targetWidth) Width = targetWidth;
            }
            else
            {
                Width = targetWidth;
            }

            if (targetHeight < Height)
            {
                Height -= gameTime.GetElapsedSeconds() * speed;
                if (Height < targetHeight) Height = targetHeight;
            }
            else
            {
                Height = targetHeight;
            }

            float widthProgress = 1.0f - MathHelper.Clamp((Width - targetWidth) / (initialWidth - targetWidth), 0f, 1f);

            PanelBG.Alpha = (int)(widthProgress * 255);
        }
    }
}
