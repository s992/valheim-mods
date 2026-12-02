using System;
using UnityEngine;
using ValheimMods.Shared;

namespace EverythingsANail
{
    // Draws a tool's icon with a small hammer in the corner, so a hammer acting as a pickaxe
    // reads as "your hammer, as a pickaxe" in the inventory and hotbar
    internal static class IconBadge
    {
        private const int Size = 128;
        private const float BadgeScale = 0.5f;

        public static Sprite Compose(Sprite icon, Sprite badge)
        {
            if (!icon || !badge) return icon;
            RenderTexture previous = RenderTexture.active;
            RenderTexture target = RenderTexture.GetTemporary(Size, Size, 0, RenderTextureFormat.ARGB32);
            try
            {
                RenderTexture.active = target;
                // Setting the target doesn't always reset the viewport, and a screen-sized one stretches the drawing
                GL.Viewport(new Rect(0, 0, Size, Size));
                GL.Clear(true, true, Color.clear);
                GL.PushMatrix();
                // Pixel coordinates with the origin at the top left, like GUI rects
                GL.LoadPixelMatrix(0, Size, Size, 0);
                Draw(icon, new Rect(0, 0, Size, Size));
                float badgeSize = Size * BadgeScale;
                Draw(badge, new Rect(Size - badgeSize, Size - badgeSize, badgeSize, badgeSize));
                GL.PopMatrix();

                var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { name = icon.name + "_nail" };
                texture.ReadPixels(new Rect(0, 0, Size, Size), 0, 0);
                texture.Apply();
                // A full-rect mesh: a tight one is trimmed to the opaque pixels, which UI images can stretch to fill
                Sprite sprite = Sprite.Create(texture, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
                sprite.name = texture.name;
                return sprite;
            }
            catch (Exception e)
            {
                ModInfo.Log.LogWarning($"Couldn't draw the hammer badge on {icon.name}, using the plain icon: {e.Message}");
                return icon;
            }
            finally
            {
                RenderTexture.active = previous;
                RenderTexture.ReleaseTemporary(target);
            }
        }

        // Draws the whole sprite (its full rect, transparent margins included) into dest, keeping its proportions.
        // Works from the sprite's mesh: its vertices say where in the sprite's rect each part is, its UVs where
        // that part is on the texture. So atlas packing and meshes trimmed to the opaque pixels (tight meshes, the
        // default for Sprite.Create, which other mods use for their icons) don't stretch it. Assumes the sprite
        // isn't rotated in its atlas, which Unity only does when asked to.
        private static void Draw(Sprite sprite, Rect dest)
        {
            Rect rect = sprite.rect;
            if (rect.width <= 0f || rect.height <= 0f) return;
            Rect fitted = Fit(rect.size, dest);

            Vector2[] vertices = sprite.vertices;
            Vector2[] uv = sprite.uv;
            if (vertices.Length == 0 || vertices.Length != uv.Length) return;
            (Vector2 vertexMin, Vector2 vertexMax) = Bounds(vertices);
            (Vector2 uvMin, Vector2 uvMax) = Bounds(uv);

            // Vertices are in units from the pivot; in pixels from the rect's bottom left they're v * ppu + pivot
            float ppu = sprite.pixelsPerUnit;
            Vector2 pivot = sprite.pivot;
            float left = (vertexMin.x * ppu + pivot.x) / rect.width;
            float right = (vertexMax.x * ppu + pivot.x) / rect.width;
            float bottom = (vertexMin.y * ppu + pivot.y) / rect.height;
            float top = (vertexMax.y * ppu + pivot.y) / rect.height;
            // dest has its origin at the top left
            var screen = new Rect(
                fitted.x + left * fitted.width,
                fitted.y + (1f - top) * fitted.height,
                (right - left) * fitted.width,
                (top - bottom) * fitted.height);
            Graphics.DrawTexture(screen, sprite.texture, new Rect(uvMin, uvMax - uvMin), 0, 0, 0, 0);
        }

        /// <summary>The largest rect of the given proportions that fits in dest, centred.</summary>
        public static Rect Fit(Vector2 size, Rect dest)
        {
            float scale = Mathf.Min(dest.width / size.x, dest.height / size.y);
            float width = size.x * scale;
            float height = size.y * scale;
            return new Rect(dest.x + (dest.width - width) / 2f, dest.y + (dest.height - height) / 2f, width, height);
        }

        private static (Vector2 Min, Vector2 Max) Bounds(Vector2[] points)
        {
            Vector2 min = points[0];
            Vector2 max = points[0];
            foreach (Vector2 point in points)
            {
                min = Vector2.Min(min, point);
                max = Vector2.Max(max, point);
            }
            return (min, max);
        }
    }
}
