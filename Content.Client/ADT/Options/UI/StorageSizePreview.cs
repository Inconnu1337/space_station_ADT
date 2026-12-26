using System.Numerics;
using Robust.Client.Graphics;
using Robust.Client.UserInterface;

namespace Content.Client.ADT.Options.UI;

public sealed class StorageSizePreview : Control
{
    private const float PreviewWidth = 220f;
    private const float CellSize = 32f;
    private const float PlayerRadius = 3f;

    private static readonly Vector2 HotbarSize = new(640f, 70f);
    private static readonly Vector2i FullStorageSize = new(20, 10);

    private static readonly Color ScreenColor = Color.FromHex("#101014");
    private static readonly Color HotbarColor = Color.FromHex("#3a3a46");
    private static readonly Color FullStorageColor = Color.FromHex("#ffffff").WithAlpha(0.08f);
    private static readonly Color SidebarColor = Color.FromHex("#4a4a4a");
    private static readonly Color CellColor = Color.FromHex("#8a8a8a");
    private static readonly Color PlayerColor = Color.FromHex("#5fd35f");

    public Vector2i WindowSize;

    protected override Vector2 MeasureOverride(Vector2 availableSize)
    {
        var screen = UserInterfaceManager.WindowRoot.Size;
        if (screen.X <= 0f || screen.Y <= 0f)
            return Vector2.Zero;

        return new Vector2(PreviewWidth, PreviewWidth * screen.Y / screen.X);
    }

    protected override void Draw(DrawingHandleScreen handle)
    {
        base.Draw(handle);

        var screen = UserInterfaceManager.WindowRoot.Size;
        if (screen.X <= 0f || screen.Y <= 0f)
            return;

        var scale = PixelWidth / screen.X;
        var size = new Vector2(PixelWidth, PixelHeight);
        handle.DrawRect(UIBox2.FromDimensions(Vector2.Zero, size), ScreenColor);

        var hotbar = HotbarSize * scale;
        var bottom = size.Y - hotbar.Y;
        handle.DrawRect(UIBox2.FromDimensions(new Vector2((size.X - hotbar.X) / 2f, bottom), hotbar), HotbarColor);

        var cell = CellSize * scale;
        handle.DrawRect(GetStorageBox(FullStorageSize, cell, size.X, bottom), FullStorageColor);
        DrawWindow(handle, GetStorageBox(WindowSize, cell, size.X, bottom), cell);

        handle.DrawCircle(size / 2f, PlayerRadius * UIScale, PlayerColor);
    }

    private void DrawWindow(DrawingHandleScreen handle, UIBox2 box, float cell)
    {
        handle.DrawRect(box, SidebarColor);

        for (var x = 0; x < WindowSize.X; x++)
        {
            for (var y = 0; y < WindowSize.Y; y++)
            {
                var position = new Vector2(box.Left + (x + 1) * cell, box.Top + y * cell);
                handle.DrawRect(UIBox2.FromDimensions(position, new Vector2(cell - 1f, cell - 1f)), CellColor);
            }
        }
    }

    private static UIBox2 GetStorageBox(Vector2i cells, float cell, float width, float bottom)
    {
        var size = new Vector2((cells.X + 1) * cell, cells.Y * cell);
        return UIBox2.FromDimensions(new Vector2((width - size.X) / 2f, bottom - size.Y), size);
    }
}
