namespace test_game.Graphics;

#nullable enable

public static class RenderUtil
{
    public static void UpdateEffectMatrices(BasicEffect effect, Camera? camera = null)
    {
        if (camera is null)
        {
            var vp = effect.GraphicsDevice.Viewport;
            effect.View = Matrix.Identity;
            effect.Projection = Matrix.CreateOrthographicOffCenter(0f, vp.Width, 0f, vp.Height, 0f, 1f);
            return;
        }

        effect.View = camera.GetView();
        effect.Projection = camera.GetProjection();
    }
}