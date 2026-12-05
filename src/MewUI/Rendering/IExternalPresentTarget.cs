namespace Aprillz.MewUI.Rendering;

/// <summary>
/// A graphics context that paints into a DXGI swap-chain back buffer can hand that buffer to an
/// external renderer (a video pipeline, a 3D scene) so it paints straight into the presented surface
/// instead of into an offscreen texture this context would then have to sample.
/// </summary>
/// <remarks>
/// Order matters. Call <see cref="FlushDrawnContent"/> first so everything this context already drew
/// is submitted to the GPU, then write into the texture, then keep drawing on this context: its later
/// commands are queued behind the external work on the same device, so overlays stay on top.
/// <para>
/// The texture belongs to the swap chain and stays valid only until the next present. The reference
/// returned by <see cref="TryGetPresentTexture"/> is owned by the caller and must be released.
/// </para>
/// </remarks>
public interface IExternalPresentTarget
{
    /// <summary>
    /// Gets the D3D11 texture behind the current back buffer, or returns false when this context is not
    /// drawing the window's own swap-chain back buffer (an offscreen or partial pass, or a target that
    /// does not present through DXGI).
    /// </summary>
    bool TryGetPresentTexture(out nint texture);

    /// <summary>Submits the drawing commands this context has queued so far.</summary>
    void FlushDrawnContent();
}
