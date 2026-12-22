using System.Runtime.InteropServices;

using Aprillz.MewUI;
using Aprillz.MewUI.Controls;
using Aprillz.MewUI.Input;

namespace MewUI.WindowAutomationTest;

[TestClass]
public sealed class ImeModeTests
{
    [TestMethod]
    [OSCondition(OperatingSystems.Windows)]
    public async Task WindowMode_DisablesCompositionAcrossNonTextFocusAndRestoresTheContext()
    {
        Assert.IsTrue(RealAppSession.IsAvailable);
        await RealAppSession.RunAsync(() =>
        {
            var button = new Button { Content = new TextBlock { Text = "Play" } };
            var slider = new Slider();
            var content = new StackPanel().Children(button, slider);
            var window = new Window
            {
                WindowSize = WindowSize.Fixed(320, 160),
                ShowActivated = false,
                ShowInTaskbar = false,
                Content = content,
            };
            try
            {
                window.Show();
                nint original = ReadContext(window.Handle);
                Assert.AreNotEqual((nint)0, original, "the window must start with an IME context");

                window.SetImeMode(ImeMode.Disabled);
                Assert.AreEqual((nint)0, ReadContext(window.Handle));
                Assert.IsTrue(window.FocusManager.SetFocus(button));
                Assert.AreEqual((nint)0, ReadContext(window.Handle), "a button must not re-enable IME");
                Assert.IsTrue(window.FocusManager.SetFocus(slider));
                Assert.AreEqual((nint)0, ReadContext(window.Handle), "a slider must not re-enable IME");

                // Repeated disabling must preserve the saved context for later text entry.
                window.SetImeMode(ImeMode.Disabled);
                window.SetImeMode(ImeMode.Auto);
                Assert.AreEqual(original, ReadContext(window.Handle));
                window.SetImeMode(ImeMode.Disabled);
                Assert.AreEqual((nint)0, ReadContext(window.Handle));
                window.SetImeMode(ImeMode.Auto);
                Assert.AreEqual(original, ReadContext(window.Handle));
            }
            finally
            {
                window.Close();
            }
            return Task.CompletedTask;
        });
    }

    [TestMethod]
    public async Task WindowMode_BeforeSurfaceCreationRejectsTheRequest()
    {
        await RealAppSession.RunAsync(() =>
        {
            var window = new Window();
            Assert.ThrowsExactly<InvalidOperationException>(() => window.SetImeMode(ImeMode.Disabled));
            Assert.AreEqual((nint)0, window.Handle);
            return Task.CompletedTask;
        });
    }

    private static nint ReadContext(nint hwnd)
    {
        nint context = ImmGetContext(hwnd);
        if (context != 0)
        {
            _ = ImmReleaseContext(hwnd, context);
        }
        return context;
    }

    [DllImport("imm32.dll")]
    private static extern nint ImmGetContext(nint hwnd);

    [DllImport("imm32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ImmReleaseContext(nint hwnd, nint context);
}
